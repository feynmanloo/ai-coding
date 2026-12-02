using Trae.Admin;

namespace Trae.Admin.Cli;

/// <summary>
/// Trae 业务错误检查：**HTTP 200 也可能携带 <c>code != 0</c>**（鉴权失败、参数错误、业务拒绝等），
/// 生成客户端只在非 2xx 时抛 <c>ApiException</c>，因此每个响应都必须经过这里，然后才能使用 <c>Data</c>。
/// </summary>
internal static class TraeEnvelope
{
    /// <summary>校验信封 <c>code == 0</c>，否则按错误码映射为退出码 4（鉴权/授权）或 6（业务错误）。</summary>
    public static void Check(ITraeEnvelope envelope)
    {
        if (envelope.Code is 0)
        {
            return;
        }
        var code = envelope.Code ?? -1; // fail-closed: a missing code means the API drifted from the spec.
        throw TraeErrors.ToApiError(code, envelope.Message, envelope.RequestId);
    }
}
