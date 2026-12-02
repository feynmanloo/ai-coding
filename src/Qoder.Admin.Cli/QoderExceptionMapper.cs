using AdminCli.Core;
using AdminCli.Core.Errors;

namespace AdminCli.Cli;

internal static partial class ProductExceptionMapper
{
    private const int MaxBodyLength = 2000;

    /// <summary>Maps the generated SDK's ApiException (non-2xx) to an <see cref="ApiErrorException"/>.</summary>
    public static partial CliException? TryMap(Exception exception)
    {
        if (exception is not Qoder.Admin.ApiException api)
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

        var exitCode = ApiErrorException.ExitCodeForStatus(status);
        if (api is Qoder.Admin.ApiException<Qoder.Admin.Error> { ResponseObject: { } error })
        {
            return new ApiErrorException(exitCode, error.Message, api)
            {
                HttpStatus = status,
                Code = error.Code,
                RequestId = error.RequestId,
                Details = error.Details?.ToList(),
            };
        }

        // Body did not match the documented Error shape (e.g. gateway HTML): surface it truncated.
        var body = api.ResponseBody;
        var message = string.IsNullOrWhiteSpace(body)
            ? api.Message
            : body.Length > MaxBodyLength ? body[..MaxBodyLength] + "…" : body;
        return new ApiErrorException(exitCode, message, api) { HttpStatus = status };
    }
}
