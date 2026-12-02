#nullable enable

namespace Qoder.Admin
{
    public partial interface IPublicClient
    {
        /// <summary>
        /// 查询域名及出口 IP<br/>
        /// 查询 Qoder 在当前环境生效的访问域名和公网出口 IP，用于配置防火墙或 IP／域名白名单。本接口为公开信息，**无需认证**，不需要 API Key 或组织 ID。本接口替代已弃用的 `GET /v1/public/egress-ips`。<br/>
        /// - 不接受路径参数、查询参数（包括分页参数）或请求体；传入时返回 `400 BadRequest`。<br/>
        /// - 出口 IP：同一环境可能使用多个出口 IP，请放行 `egressIps` 中返回的全部地址。<br/>
        /// - 访问域名：按 `domains[].pattern` 配置域名白名单，支持精确域名和 `*.` 通配域名。`details` 仅补充具体域名及用途，可能省略，不应视为完整域名列表。<br/>
        /// - 精确域名和通配域名会去除首尾空白并转换为小写，`purpose` 会去除首尾空白。`domains` 及 `details` 按平台配置顺序返回。<br/>
        /// - 响应带 `Cache-Control: no-store`，请勿长期缓存结果。<br/>
        /// - 网络元信息配置尚未加载或暂不可用时返回 `503 InternalError`（不会返回空出口 IP 列表），应视为查询失败。错误体中 `requestId` 与响应头 `X-Request-ID` 一致。
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.PublicMeta> GetPublicMetaAsync(
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询域名及出口 IP<br/>
        /// 查询 Qoder 在当前环境生效的访问域名和公网出口 IP，用于配置防火墙或 IP／域名白名单。本接口为公开信息，**无需认证**，不需要 API Key 或组织 ID。本接口替代已弃用的 `GET /v1/public/egress-ips`。<br/>
        /// - 不接受路径参数、查询参数（包括分页参数）或请求体；传入时返回 `400 BadRequest`。<br/>
        /// - 出口 IP：同一环境可能使用多个出口 IP，请放行 `egressIps` 中返回的全部地址。<br/>
        /// - 访问域名：按 `domains[].pattern` 配置域名白名单，支持精确域名和 `*.` 通配域名。`details` 仅补充具体域名及用途，可能省略，不应视为完整域名列表。<br/>
        /// - 精确域名和通配域名会去除首尾空白并转换为小写，`purpose` 会去除首尾空白。`domains` 及 `details` 按平台配置顺序返回。<br/>
        /// - 响应带 `Cache-Control: no-store`，请勿长期缓存结果。<br/>
        /// - 网络元信息配置尚未加载或暂不可用时返回 `503 InternalError`（不会返回空出口 IP 列表），应视为查询失败。错误体中 `requestId` 与响应头 `X-Request-ID` 一致。
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.PublicMeta>> GetPublicMetaAsResponseAsync(
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}