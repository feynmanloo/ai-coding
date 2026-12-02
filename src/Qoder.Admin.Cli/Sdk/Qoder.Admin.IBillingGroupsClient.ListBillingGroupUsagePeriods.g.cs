#nullable enable

namespace Qoder.Admin
{
    public partial interface IBillingGroupsClient
    {
        /// <summary>
        /// 列出用量统计期间<br/>
        /// 按从新到旧顺序返回组织当前可用的全部统计期间。适用版本：Enterprise。<br/>
        /// - 即使当前套餐月尚无用量，也会包含该期间。<br/>
        /// - 该接口不分页，但不承诺无限期保留历史期间。<br/>
        /// - 统计期间是左闭右开区间：包含 `periodStart`，不包含 `periodEnd`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListBillingGroupUsagePeriodsResponse> ListBillingGroupUsagePeriodsAsync(
            string organizationId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出用量统计期间<br/>
        /// 按从新到旧顺序返回组织当前可用的全部统计期间。适用版本：Enterprise。<br/>
        /// - 即使当前套餐月尚无用量，也会包含该期间。<br/>
        /// - 该接口不分页，但不承诺无限期保留历史期间。<br/>
        /// - 统计期间是左闭右开区间：包含 `periodStart`，不包含 `periodEnd`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListBillingGroupUsagePeriodsResponse>> ListBillingGroupUsagePeriodsAsResponseAsync(
            string organizationId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}