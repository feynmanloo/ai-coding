#nullable enable

namespace Qoder.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 列出可选账期<br/>
        /// 返回该组织已有的服务账号用量账期，按结束时间、开始时间倒序排列，最新账期在前。没有可选账期时返回 `200 OK` 和 `{"periods":[]}`。<br/>
        /// - 请使用目标组织的 Organization API Key；组织必须已开通服务账号能力（否则 403）。<br/>
        /// - `periodStart`、`periodEnd` 使用 UTC RFC 3339 字符串，保留原有小数秒（最多 9 位）。请原样回传账期列表中的两个边界（例如传给 `GET /v1/organizations/{organization_id}/service-accounts` 的 `periodStart`/`periodEnd`），不要截断小数秒或自行计算月份。账期为包含开始时间、不包含结束时间的区间。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListServiceAccountUsagePeriodsResponse> ListServiceAccountUsagePeriodsAsync(
            string organizationId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出可选账期<br/>
        /// 返回该组织已有的服务账号用量账期，按结束时间、开始时间倒序排列，最新账期在前。没有可选账期时返回 `200 OK` 和 `{"periods":[]}`。<br/>
        /// - 请使用目标组织的 Organization API Key；组织必须已开通服务账号能力（否则 403）。<br/>
        /// - `periodStart`、`periodEnd` 使用 UTC RFC 3339 字符串，保留原有小数秒（最多 9 位）。请原样回传账期列表中的两个边界（例如传给 `GET /v1/organizations/{organization_id}/service-accounts` 的 `periodStart`/`periodEnd`），不要截断小数秒或自行计算月份。账期为包含开始时间、不包含结束时间的区间。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListServiceAccountUsagePeriodsResponse>> ListServiceAccountUsagePeriodsAsResponseAsync(
            string organizationId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}