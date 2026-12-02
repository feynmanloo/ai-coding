using System.Text.Json;
using AdminCli.Core;
using AdminCli.Core.Errors;

namespace AdminCli.Cli;

internal static partial class ProductExceptionMapper
{
    private const int MaxBodyLength = 2000;

    /// <summary>
    /// Maps the generated SDK's <see cref="WorkBuddy.Admin.ApiException"/> (non-2xx) to a
    /// <see cref="CliException"/>. WorkBuddy's non-2xx bodies take three shapes:
    /// <list type="bullet">
    ///   <item><c>{error, error_description}</c> — token problems (exit 4).</item>
    ///   <item>HTML from the gateway when Authorization is missing (exit 4).</item>
    ///   <item>Anything else — exit 6 with the body truncated.</item>
    /// </list>
    /// Business errors with HTTP 200 and <c>code != 0</c> are handled at the command layer via
    /// <see cref="WorkBuddy.Admin.Cli.WorkBuddyEnvelope"/>.
    /// </summary>
    public static partial CliException? TryMap(Exception exception)
    {
        if (exception is not WorkBuddy.Admin.ApiException api)
        {
            return null;
        }

        var status = (int)api.StatusCode;
        if (status is >= 200 and < 300)
        {
            // Successful status but the body could not be deserialized: the API drifted from our spec.
            var reason = api.InnerException?.Message ?? api.Message;
            return new ApiErrorException(ExitCodes.ApiError, $"响应与规范不一致，无法解析：{reason}", api) { HttpStatus = status };
        }

        // Try to parse the OAuth-style {error, error_description} body.
        var body = api.ResponseBody ?? string.Empty;
        if (body.TrimStart().StartsWith('{'))
        {
            try
            {
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                if (root.TryGetProperty("error", out var errorEl) && root.TryGetProperty("error_description", out var descEl))
                {
                    var message = $"{errorEl.GetString() ?? "error"}: {descEl.GetString() ?? ""}";
                    return new ApiErrorException(ExitCodes.Auth, message, api)
                    {
                        HttpStatus = status,
                        Code = errorEl.GetString(),
                    };
                }
            }
            catch (JsonException)
            {
                // Fall through to body-as-text handling.
            }
        }

        var exitCode = ApiErrorException.ExitCodeForStatus(status);
        var text = string.IsNullOrWhiteSpace(body)
            ? api.Message
            : body.Length > MaxBodyLength ? body[..MaxBodyLength] + "…" : body;
        return new ApiErrorException(exitCode, text, api) { HttpStatus = status };
    }
}
