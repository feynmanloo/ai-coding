using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Trae.Admin.Cli;

/// <summary>
/// DelegatingHandler implementing Trae token lifecycle on every business request: attach the cached
/// Bearer token, and on HTTP 401 or <c>code 1002</c> (expired token, delivered as HTTP 200) refresh the
/// token once and replay the request. Request bodies are JSON, so cloning them for the replay is cheap.
/// </summary>
internal sealed class TraeAuthHandler(TraeContext context) : DelegatingHandler(new HttpClientHandler())
{
    private const int TokenExpiredCode = 1002;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        await AuthorizeAsync(request, cancellationToken).ConfigureAwait(false);
        var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
        if (!await IsTokenRejectedAsync(response, cancellationToken).ConfigureAwait(false))
        {
            return response;
        }

        // Token expired or revoked: drop the cache, fetch a fresh one, replay once.
        response.Dispose();
        context.InvalidateToken();
        request = await CloneAsync(request).ConfigureAwait(false);
        await AuthorizeAsync(request, cancellationToken).ConfigureAwait(false);
        return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }

    private async Task AuthorizeAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer", await context.GetTokenAsync(cancellationToken).ConfigureAwait(false));

    /// <summary>
    /// True when the response indicates the token was rejected: plain 401, or a 2xx body whose envelope
    /// code is 1002 (Trae business errors can arrive as HTTP 200). Reading the body here consumes it, so
    /// it is always restored (byte-for-byte, with content headers) before returning.
    /// </summary>
    private static async Task<bool> IsTokenRejectedAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return true;
        }
        if (!response.IsSuccessStatusCode)
        {
            return false; // Non-2xx becomes a generated ApiException and is mapped by TraeExceptionMapper.
        }
        if (response.Content.Headers.ContentType?.MediaType is not ("application/json" or "text/json"))
        {
            return false;
        }

        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
        var replacement = new ByteArrayContent(bytes);
        foreach (var header in response.Content.Headers)
        {
            replacement.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }
        response.Content = replacement;

        try
        {
            using var document = JsonDocument.Parse(bytes);
            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("code", out var code)
                && code.ValueKind == JsonValueKind.Number
                && code.GetInt32() == TokenExpiredCode;
        }
        catch (JsonException)
        {
            return false; // Body is not the documented envelope; let normal deserialization surface it.
        }
    }

    /// <summary>Rebuilds a sendable copy of an already-sent request (its content stream has been consumed).</summary>
    private static async Task<HttpRequestMessage> CloneAsync(HttpRequestMessage request)
    {
        var clone = new HttpRequestMessage(request.Method, request.RequestUri)
        {
            Version = request.Version,
            VersionPolicy = request.VersionPolicy,
        };
        foreach (var header in request.Headers)
        {
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }
        if (request.Content is { } content)
        {
            var bytes = await content.ReadAsByteArrayAsync().ConfigureAwait(false);
            var clonedContent = new ByteArrayContent(bytes);
            foreach (var header in content.Headers)
            {
                clonedContent.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
            clone.Content = clonedContent;
        }
        return clone;
    }
}
