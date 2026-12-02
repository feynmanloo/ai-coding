using AdminCli.Core;
using AdminCli.Core.Errors;

namespace WorkBuddy.Admin.Cli;

/// <summary>
/// Helpers for unwrapping WorkBuddy's <c>{code, msg, requestId, data}</c> envelope.
/// Two response shapes exist:
/// <list type="bullet">
///   <item>Modern <c>/openapi/*</c> endpoints: AutoSDK models as <c>AllOf&lt;CommonResponse, TResponse2&gt;</c>
///     where <c>TResponse2.Data</c> is the payload.</item>
///   <item>Legacy <c>/users/*</c> endpoints: the response DTO directly exposes
///     <c>Code</c> / <c>Msg</c> / <c>RequestId</c> / <c>Data</c>.</item>
/// </list>
/// In both cases <c>code == 0</c> means success; any other code is a business error even when HTTP
/// status is 200.
/// </summary>
internal static class WorkBuddyEnvelope
{
    /// <summary>
    /// Validates the envelope code and returns the payload (which may be <c>null</c> for write
    /// operations that return no body). Throws <see cref="ApiErrorException"/> (exit 6) on business
    /// errors, pulling <c>msg</c> and <c>requestId</c> into the structured error.
    /// </summary>
    /// <remarks>
    /// AutoSDK's AllOf converter silently swallows parse failures (both variants come back null),
    /// so a 200 body that violates the envelope shape surfaces here as <paramref name="code"/> == null.
    /// Per the spec <c>code</c> is always present; treating it as spec drift keeps the CLI fail-closed.
    /// </remarks>
    public static TData? Unwrap<TData>(int? code, string? msg, string? requestId, TData? data)
    {
        if (code is null)
        {
            throw new ApiErrorException(ExitCodes.ApiError, "响应与规范不一致，无法解析：响应缺少 code 字段")
            {
                HttpStatus = 200,
            };
        }

        if (code is { } c && c != 0)
        {
            throw new ApiErrorException(ExitCodes.ApiError, msg ?? $"业务错误 code={c}")
            {
                HttpStatus = 200,
                Code = c.ToString(),
                RequestId = requestId,
            };
        }

        return data;
    }
}
