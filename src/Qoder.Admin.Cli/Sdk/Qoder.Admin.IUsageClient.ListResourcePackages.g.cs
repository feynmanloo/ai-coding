#nullable enable

namespace Qoder.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 查询组织共享资源包<br/>
        /// 查询组织共享资源包的总额度、累计已用量、剩余额度和有效期，适用于额度看板、账单核对与余额提醒。<br/>
        /// - 须使用目标组织的 Organization API Key，API Key 所属组织必须与路径中的 `organization_id` 一致；不能使用个人凭证或服务账号凭证调用。<br/>
        /// - 返回资源包明细，不包含个人资源包，也不包含跨资源包汇总字段。默认查询全部状态（包含已过期、已用完和已暂停的记录），已删除的资源包不返回；无符合条件的资源包时返回 HTTP 200 和空数组。成功响应带 `Cache-Control: no-store`。<br/>
        /// - 相同排序值按资源包 ID 确定顺序，方向与 `order` 一致。<br/>
        /// - 额度字段为 JSON number，可包含小数，不应直接取整。`usedValue` 为资源包生命周期内的累计消费（不按订阅周期重置），可能超过 `limitValue`，不要截断。`remainingValue` 是账面未消费额度，不保证当前可消费；判断有效性时应同时检查 `status` 和 `expiresAt`（状态更新可能存在延迟）。<br/>
        /// - 分页：首次不传 `nextToken`；响应有非空 `nextToken` 时原样传入下一次请求；翻页期间保持筛选、排序参数和 `maxResults` 不变；游标为不透明字符串，需 URL 编码；翻页不提供跨请求快照。<br/>
        /// - 错误：400 无效的 `status`、`nextToken` 或 `orderBy`（游标失效时重新开始查询）；401 认证失败；403 访问其他组织或使用非组织身份；500 服务内部错误；503 服务暂时不可用（退避重试）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="status"></param>
        /// <param name="orderBy">
        /// Default Value: expiresAt
        /// </param>
        /// <param name="order">
        /// Default Value: asc
        /// </param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListResourcePackagesResponse> ListResourcePackagesAsync(
            string organizationId,
            global::Qoder.Admin.ListResourcePackagesStatus? status = default,
            global::Qoder.Admin.ListResourcePackagesOrderBy? orderBy = default,
            global::Qoder.Admin.ListResourcePackagesOrder? order = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询组织共享资源包<br/>
        /// 查询组织共享资源包的总额度、累计已用量、剩余额度和有效期，适用于额度看板、账单核对与余额提醒。<br/>
        /// - 须使用目标组织的 Organization API Key，API Key 所属组织必须与路径中的 `organization_id` 一致；不能使用个人凭证或服务账号凭证调用。<br/>
        /// - 返回资源包明细，不包含个人资源包，也不包含跨资源包汇总字段。默认查询全部状态（包含已过期、已用完和已暂停的记录），已删除的资源包不返回；无符合条件的资源包时返回 HTTP 200 和空数组。成功响应带 `Cache-Control: no-store`。<br/>
        /// - 相同排序值按资源包 ID 确定顺序，方向与 `order` 一致。<br/>
        /// - 额度字段为 JSON number，可包含小数，不应直接取整。`usedValue` 为资源包生命周期内的累计消费（不按订阅周期重置），可能超过 `limitValue`，不要截断。`remainingValue` 是账面未消费额度，不保证当前可消费；判断有效性时应同时检查 `status` 和 `expiresAt`（状态更新可能存在延迟）。<br/>
        /// - 分页：首次不传 `nextToken`；响应有非空 `nextToken` 时原样传入下一次请求；翻页期间保持筛选、排序参数和 `maxResults` 不变；游标为不透明字符串，需 URL 编码；翻页不提供跨请求快照。<br/>
        /// - 错误：400 无效的 `status`、`nextToken` 或 `orderBy`（游标失效时重新开始查询）；401 认证失败；403 访问其他组织或使用非组织身份；500 服务内部错误；503 服务暂时不可用（退避重试）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="status"></param>
        /// <param name="orderBy">
        /// Default Value: expiresAt
        /// </param>
        /// <param name="order">
        /// Default Value: asc
        /// </param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListResourcePackagesResponse>> ListResourcePackagesAsResponseAsync(
            string organizationId,
            global::Qoder.Admin.ListResourcePackagesStatus? status = default,
            global::Qoder.Admin.ListResourcePackagesOrderBy? orderBy = default,
            global::Qoder.Admin.ListResourcePackagesOrder? order = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}