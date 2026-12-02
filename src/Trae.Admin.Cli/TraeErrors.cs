using AdminCli.Core;
using AdminCli.Core.Errors;

namespace Trae.Admin.Cli;

/// <summary>
/// Trae 业务错误码 → 退出码的统一映射（供信封检查与异常映射共用）。
/// 信封约定：HTTP 200 也可能 `code != 0`，必须逐响应检查；除 429 外文档未约定错误时的 HTTP 状态。
/// </summary>
internal static class TraeErrors
{
    /// <summary>鉴权/授权类错误码：1001 鉴权失败或 App Key 不存在；1002 访问令牌无效或已过期；30017 权限不足或套餐不支持。</summary>
    private static bool IsAuthCode(int code) => code is 1001 or 1002 or 30017;

    public static int ExitCodeFor(int code) =>
        IsAuthCode(code) ? ExitCodes.Auth : ExitCodes.ApiError;

    /// <summary>把信封中的业务错误转为 <see cref="ApiErrorException"/>（保留厂商 request_id）。</summary>
    public static ApiErrorException ToApiError(int code, string? message, string? requestId)
    {
        var hint = code is 1002
            ? $"（code=1002 访问令牌无效或已过期）message: {message}"
            : message ?? $"code={code}";
        return new ApiErrorException(ExitCodeFor(code), hint)
        {
            Code = code.ToString(),
            RequestId = requestId,
        };
    }
}
