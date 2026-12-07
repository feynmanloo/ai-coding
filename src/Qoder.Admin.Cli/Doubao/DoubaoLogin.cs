using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Qoder.Admin.Cli.Doubao;

internal sealed class DoubaoLogin(HttpClient http, Func<Uri, CancellationToken, Task<bool>> openBrowser,
    Action<string> showPrompt, TimeProvider? clock = null, string? callback = null)
{
    internal const string ClientId = "12dea9c2de6ba0c0d5a7";
    private const string Issuer = "https://id.mworkspace.cn";
    private const string TokenEndpoint = Issuer + "/api/login/oauth/access_token";
    private const string ResourceEndpoint = "https://sample.mworkspace.cn/api/v1/cli/credentials?purpose=qoder";
    private const string DeviceGrant = "urn:ietf:params:oauth:grant-type:device_code";
    private const string Scope = "openid";
    private readonly TimeProvider time = clock ?? TimeProvider.System;

    internal async Task<string?> AuthenticateAsync(bool device, CancellationToken ct)
    {
        if (!device && await TryBrowserAsync(ct) is { } browser)
        {
            return browser.Token;
        }
        return await PollDeviceAsync(ct);
    }

    // Null means a local browser could not be started; an actual denial never falls back.
    private async Task<TokenResponse?> TryBrowserAsync(CancellationToken ct)
    {
        var state = RandomUrlToken();
        var verifier = RandomUrlToken();
        var challenge = Base64Url(SHA256.HashData(Encoding.ASCII.GetBytes(verifier)));
        using var listener = new HttpListener();
        var redirect = callback ?? TemporaryCallback();
        var redirectUri = new Uri(redirect);
        listener.Prefixes.Add(redirectUri.GetLeftPart(UriPartial.Authority) + "/");
        try { listener.Start(); }
        catch (HttpListenerException) { return null; }
        var authorize = BuildUri(Issuer + "/login/oauth/authorize", new Dictionary<string, string>
        {
            ["response_type"] = "code", ["client_id"] = ClientId, ["redirect_uri"] = redirect,
            ["scope"] = Scope, ["state"] = state, ["code_challenge"] = challenge, ["code_challenge_method"] = "S256",
        });
        if (!await openBrowser(authorize, ct))
        {
            return null;
        }
        showPrompt("请在系统浏览器完成 Casdoor 登录。");

        while (true)
        {
            var context = await listener.GetContextAsync().WaitAsync(ct);
            using var response = context.Response;
            var request = context.Request;
            if (request.HttpMethod != "GET" || request.Url?.AbsolutePath != redirectUri.AbsolutePath)
            {
                response.StatusCode = 404;
                continue;
            }
            if (request.QueryString.GetValues("state") is not [var candidate] || !SameState(state, candidate))
            {
                response.StatusCode = 400;
                continue;
            }
            var code = request.QueryString.GetValues("code") is [var single] && single.Length is > 0 and <= 4096
                && request.QueryString.GetValues("error") is null ? single : null;
            response.Headers["Cache-Control"] = "no-store";
            response.Headers["Referrer-Policy"] = "no-referrer";
            response.ContentType = "text/plain; charset=utf-8";
            response.Close(Encoding.UTF8.GetBytes(code is null ? "登录未授权，可关闭此窗口。" : "已收到登录回调，可关闭此窗口并返回原应用。"), false);
            listener.Stop();
            if (code is null) return new(null, "access_denied");
            return await ExchangeAsync(new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code", ["client_id"] = ClientId, ["redirect_uri"] = redirect,
                ["code"] = code, ["code_verifier"] = verifier,
            }, ct);
        }
    }

    private async Task<string?> PollDeviceAsync(CancellationToken ct)
    {
        // Casdoor's user code is short-lived. At most two transactions, still bounded by the caller's deadline.
        for (var attempt = 0; attempt < 2; attempt++)
        {
            // Casdoor's device endpoint takes OAuth form fields, not a JSON body.
            using var body = new FormUrlEncodedContent(new Dictionary<string, string> { ["client_id"] = ClientId, ["scope"] = Scope });
            using var response = await http.PostAsync(Issuer + "/api/device-auth", body, ct);
            if (!response.IsSuccessStatusCode) return null;
            var txn = await response.Content.ReadFromJsonAsync(DoubaoJsonContext.Default.DeviceResponse, ct);
            if (txn is not { Code.Length: > 0 and <= 4096, UserCode.Length: > 0 and <= 32, Expires: > 0 and <= 600 }
                || !txn.UserCode.All(c => char.IsAsciiLetterOrDigit(c) || c == '-')
                || !Uri.TryCreate(txn.Verification, UriKind.Absolute, out var verification)
                || verification.GetLeftPart(UriPartial.Authority) != Issuer || verification.UserInfo.Length != 0
                || verification.AbsolutePath != $"/login/oauth/device/{txn.UserCode}")
            {
                return null;
            }
            // The verification page path and user code suffice; do not print Casdoor's cancel token.
            showPrompt($"请在浏览器打开 {verification.GetLeftPart(UriPartial.Path)}，验证码：{txn.UserCode}");
            var started = time.GetTimestamp();
            var interval = TimeSpan.FromSeconds(txn.Interval <= 0 ? 5 : Math.Min(txn.Interval, 600));
            var lifetime = TimeSpan.FromSeconds(txn.Expires);
            while (time.GetElapsedTime(started) + interval < lifetime)
            {
                await Task.Delay(interval, time, ct);
                var token = await ExchangeAsync(new Dictionary<string, string>
                {
                    ["grant_type"] = DeviceGrant, ["client_id"] = ClientId, ["device_code"] = txn.Code,
                }, ct);
                if (token.Token is not null) return token.Token;
                if (token.Error == "slow_down") interval += TimeSpan.FromSeconds(5);
                else if (token.Error == "expired_token") break;
                else if (token.Error != "authorization_pending") return null;
            }
            var remaining = lifetime - time.GetElapsedTime(started);
            if (remaining > TimeSpan.Zero) await Task.Delay(remaining, time, ct);
        }
        return null;
    }

    private async Task<TokenResponse> ExchangeAsync(Dictionary<string, string> fields, CancellationToken ct)
    {
        using var body = new FormUrlEncodedContent(fields);
        using var response = await http.PostAsync(TokenEndpoint, body, ct);
        var token = await response.Content.ReadFromJsonAsync(DoubaoJsonContext.Default.TokenResponse, ct);
        if (!response.IsSuccessStatusCode || token?.Error is not null || !ValidToken(token?.Token))
        {
            return new(null, token?.Error);
        }
        return token!;
    }

    internal async Task<(QoderCredentials? Credentials, string? Error)> FetchCredentialsAsync(string token, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, ResourceEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var response = await http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            // Never forward the optional upstream body or raw diagnostics to the Host.
            return (null, response.StatusCode switch
            {
                HttpStatusCode.Forbidden => "RESOURCE_FORBIDDEN", HttpStatusCode.Unauthorized => "RESOURCE_UNAUTHORIZED",
                HttpStatusCode.TooManyRequests => "RESOURCE_RATE_LIMITED", _ => "RESOURCE_UNAVAILABLE",
            });
        }
        var resources = await response.Content.ReadFromJsonAsync(DoubaoJsonContext.Default.ResourceResponse, ct);
        var keys = resources?.Keys?.Where(k => k?.Name == "primary").ToArray();
        if (keys is not [{ Key: var key, OrgId: var orgId }] || !DoubaoApp.ValidKey(key))
            return (null, "RESOURCE_INVALID");
        return QoderCredentials.Create(key, orgId) is { } credentials
            ? (credentials, null) : (null, "RESOURCE_ORG_ID_INVALID");
    }

    internal static bool ValidToken(string? value) => value is { Length: > 0 and <= 32768 }
        && value.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.');

    internal static async Task<bool> OpenDefaultBrowserAsync(Uri uri, CancellationToken ct)
    {
        try
        {
            if (OperatingSystem.IsWindows())
            {
                using var browser = Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
                return true;
            }
            var command = OperatingSystem.IsMacOS() ? "/usr/bin/open" : "/usr/bin/xdg-open";
            if (!File.Exists(command) || (OperatingSystem.IsLinux() &&
                Environment.GetEnvironmentVariable("DISPLAY") is null && Environment.GetEnvironmentVariable("WAYLAND_DISPLAY") is null))
            {
                return false;
            }
            var start = new ProcessStartInfo(command) { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
            start.ArgumentList.Add(uri.AbsoluteUri);
            using var process = Process.Start(start);
            if (process is null) return false;
            await process.WaitForExitAsync(ct);
            return process.ExitCode == 0;
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            return false;
        }
    }

    private static string TemporaryCallback()
    {
        var reservation = new TcpListener(IPAddress.Loopback, 0);
        reservation.Start();
        try { return $"http://127.0.0.1:{((IPEndPoint)reservation.LocalEndpoint).Port}/callback"; }
        finally { reservation.Stop(); }
    }

    private static string RandomUrlToken() => Base64Url(RandomNumberGenerator.GetBytes(32));
    private static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    private static bool SameState(string expected, string value) => value.Length == expected.Length
        && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(value));
    private static Uri BuildUri(string endpoint, Dictionary<string, string> values) =>
        new(endpoint + "?" + string.Join('&', values.Select(pair => $"{pair.Key}={Uri.EscapeDataString(pair.Value)}")));
}

internal sealed record DeviceResponse([property: JsonPropertyName("device_code")] string? Code,
    [property: JsonPropertyName("user_code")] string? UserCode, [property: JsonPropertyName("verification_uri")] string? Verification,
    [property: JsonPropertyName("expires_in")] int Expires, int Interval);
internal sealed record TokenResponse([property: JsonPropertyName("access_token")] string? Token, string? Error);
internal sealed record ResourceKey(string? Name, string? Key, [property: JsonPropertyName("org_id")] string? OrgId);
internal sealed record ResourceResponse(ResourceKey?[]? Keys);
internal sealed record LoginResult(bool Authenticated, CredentialSummary? Resource);
internal sealed record LoginStatus([property: JsonPropertyName("logged_in")] bool LoggedIn);
internal sealed record CredentialSummary(string Source, string Prefix, string Fingerprint);
