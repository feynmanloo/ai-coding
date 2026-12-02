using AdminCli.Core;
using AdminCli.Core.Errors;
using AdminCli.Cli;

namespace AdminCli.Cli;

internal static partial class ProductExceptionMapper
{
    private const int MaxBodyLength = 2000;

    /// <summary>Maps the generated SDK's ApiException (non-2xx) to an <see cref="ApiErrorException"/>.</summary>
    public static partial CliException? TryMap(Exception exception)
    {
        if (exception is not Trae.Admin.ApiException api)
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

        // Trae may report auth failures (1001/1002/30017) and business errors over 4xx/5xx; the
        // documented error codes decide the exit code, with HTTP status as the fallback.
        if (api is Trae.Admin.ApiException<Trae.Admin.TraeErrorResponse> { ResponseObject: { } error })
        {
            var message = error.Message;
            var exitCode = Trae.Admin.Cli.TraeErrors.ExitCodeFor(error.Code);
            if (status is 401 or 403 && error.Code is 0)
            {
                // Gateway-level 401/403 with a zero code: auth failed, trust the status.
                exitCode = ExitCodes.Auth;
                message = string.IsNullOrWhiteSpace(message) ? api.Message : message;
            }
            return new ApiErrorException(exitCode, message, api)
            {
                HttpStatus = status,
                Code = error.Code == 0 ? null : error.Code.ToString(),
                RequestId = error.RequestId,
            };
        }

        // Body did not match the documented envelope (e.g. gateway HTML): surface it truncated.
        var body = api.ResponseBody;
        var fallbackMessage = string.IsNullOrWhiteSpace(body)
            ? api.Message
            : body.Length > MaxBodyLength ? body[..MaxBodyLength] + "…" : body;
        return new ApiErrorException(ApiErrorException.ExitCodeForStatus(status), fallbackMessage, api) { HttpStatus = status };
    }
}
