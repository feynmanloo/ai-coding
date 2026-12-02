#nullable enable

namespace Qoder.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 查询服务账号资源包<br/>
        /// 查询组织内服务账号专属的 `big_model_credits` 资源包，额度单位固定为 `credits`。<br/>
        /// - 须使用目标组织的 Organization API Key，且组织已开通服务账号能力；不能使用个人凭证或服务账号凭证调用。<br/>
        /// - 固定按到期时间、创建时间、资源包 ID 升序排列。不支持指定排序字段、时间范围或单个服务账号过滤条件。默认查询全部状态；无符合条件时返回 HTTP 200 和空数组。成功响应带 `Cache-Control: no-store`。<br/>
        /// - `targetId` 为空的包，其累计用量由共享该包的服务账号共同产生，不能当成某一个账号的独立消费。服务账号资源包没有 `source`、`activatedAt` 字段。<br/>
        /// - `usedValue` 为生命周期内累计消费，可能超过 `limitValue`；`remainingValue` 是账面未消费额度，不保证当前可消费（已过期、已暂停或已退款的包不能继续使用；生效中的包还受绑定主体、适用条件和预算等限制）。<br/>
        /// - 分页规则同「查询组织共享资源包」。<br/>
        /// - 错误：400 无效的 `status` 或 `nextToken`；401 认证失败；403 访问其他组织、使用非组织身份，或组织未开通服务账号能力（可能返回 `OrganizationPlanCapabilityForbidden`）；500 服务内部错误；503 服务暂时不可用。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="status"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListServiceAccountResourcePackagesResponse> ListServiceAccountResourcePackagesAsync(
            string organizationId,
            global::Qoder.Admin.ListServiceAccountResourcePackagesStatus? status = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询服务账号资源包<br/>
        /// 查询组织内服务账号专属的 `big_model_credits` 资源包，额度单位固定为 `credits`。<br/>
        /// - 须使用目标组织的 Organization API Key，且组织已开通服务账号能力；不能使用个人凭证或服务账号凭证调用。<br/>
        /// - 固定按到期时间、创建时间、资源包 ID 升序排列。不支持指定排序字段、时间范围或单个服务账号过滤条件。默认查询全部状态；无符合条件时返回 HTTP 200 和空数组。成功响应带 `Cache-Control: no-store`。<br/>
        /// - `targetId` 为空的包，其累计用量由共享该包的服务账号共同产生，不能当成某一个账号的独立消费。服务账号资源包没有 `source`、`activatedAt` 字段。<br/>
        /// - `usedValue` 为生命周期内累计消费，可能超过 `limitValue`；`remainingValue` 是账面未消费额度，不保证当前可消费（已过期、已暂停或已退款的包不能继续使用；生效中的包还受绑定主体、适用条件和预算等限制）。<br/>
        /// - 分页规则同「查询组织共享资源包」。<br/>
        /// - 错误：400 无效的 `status` 或 `nextToken`；401 认证失败；403 访问其他组织、使用非组织身份，或组织未开通服务账号能力（可能返回 `OrganizationPlanCapabilityForbidden`）；500 服务内部错误；503 服务暂时不可用。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="status"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListServiceAccountResourcePackagesResponse>> ListServiceAccountResourcePackagesAsResponseAsync(
            string organizationId,
            global::Qoder.Admin.ListServiceAccountResourcePackagesStatus? status = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}