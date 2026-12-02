#nullable enable

namespace Qoder.Admin
{
    public partial interface IBillingGroupsClient
    {
        /// <summary>
        /// 更新计费组<br/>
        /// 更新计费组名称或描述。适用版本：Enterprise。<br/>
        /// - 未传字段保持不变；传入空的 `description` 可清空描述。<br/>
        /// - 系统内置 `Unassigned` 不可更新（返回 `400 BadRequest`）。<br/>
        /// - 新名称与已有有效计费组重名时返回 `409 AlreadyExists`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="billingGroupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BillingGroup> UpdateBillingGroupAsync(
            string organizationId,
            string billingGroupId,

            global::Qoder.Admin.UpdateBillingGroupRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新计费组<br/>
        /// 更新计费组名称或描述。适用版本：Enterprise。<br/>
        /// - 未传字段保持不变；传入空的 `description` 可清空描述。<br/>
        /// - 系统内置 `Unassigned` 不可更新（返回 `400 BadRequest`）。<br/>
        /// - 新名称与已有有效计费组重名时返回 `409 AlreadyExists`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="billingGroupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.BillingGroup>> UpdateBillingGroupAsResponseAsync(
            string organizationId,
            string billingGroupId,

            global::Qoder.Admin.UpdateBillingGroupRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新计费组<br/>
        /// 更新计费组名称或描述。适用版本：Enterprise。<br/>
        /// - 未传字段保持不变；传入空的 `description` 可清空描述。<br/>
        /// - 系统内置 `Unassigned` 不可更新（返回 `400 BadRequest`）。<br/>
        /// - 新名称与已有有效计费组重名时返回 `409 AlreadyExists`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="billingGroupId"></param>
        /// <param name="name">
        /// 新名称；去除首尾空格后不能为空。
        /// </param>
        /// <param name="description">
        /// 新描述；空字符串表示清空。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BillingGroup> UpdateBillingGroupAsync(
            string organizationId,
            string billingGroupId,
            string? name = default,
            string? description = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}