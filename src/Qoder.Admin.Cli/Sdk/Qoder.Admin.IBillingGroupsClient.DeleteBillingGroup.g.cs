#nullable enable

namespace Qoder.Admin
{
    public partial interface IBillingGroupsClient
    {
        /// <summary>
        /// 删除计费组<br/>
        /// 删除计费组。适用版本：Enterprise。<br/>
        /// - 系统内置 `Unassigned` 不可删除（返回 `400 BadRequest`）。<br/>
        /// - 删除后当前成员会移至 `Unassigned`；历史用量仍保留对应 `billingGroupId`，并解析已删除计费组最后保存的名称，可通过获取计费组用量接口查询。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="billingGroupId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.EmptyObject> DeleteBillingGroupAsync(
            string organizationId,
            string billingGroupId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 删除计费组<br/>
        /// 删除计费组。适用版本：Enterprise。<br/>
        /// - 系统内置 `Unassigned` 不可删除（返回 `400 BadRequest`）。<br/>
        /// - 删除后当前成员会移至 `Unassigned`；历史用量仍保留对应 `billingGroupId`，并解析已删除计费组最后保存的名称，可通过获取计费组用量接口查询。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="billingGroupId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.EmptyObject>> DeleteBillingGroupAsResponseAsync(
            string organizationId,
            string billingGroupId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}