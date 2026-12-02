#nullable enable

namespace Qoder.Admin
{
    public partial interface IBillingGroupsClient
    {
        /// <summary>
        /// 设置计费组上限<br/>
        /// 设置每个统计期间应用于该计费组的共享 Credits 上限。适用版本：Enterprise。<br/>
        /// - `limitAmount` 必填，以防止因省略字段而意外将计费组冻结。新值会立即作用于后续 Credits 消耗。<br/>
        /// - 取值：`-1` 不限额；`0` 冻结计费组；大于 `0` 为该统计期间的 Credits 上限。<br/>
        /// - 该上限是软性拦截阈值：记录用量达到上限后，会阻止后续从组织共享 Credits 资源池中消耗。进行中或并发的消耗以及延迟记账可能使 `currentUsed` 超过 `limitAmount`，因此不要将其视为绝对硬上限。<br/>
        /// - 将上限降低到当前用量或以下，会阻止后续消耗。<br/>
        /// - 系统内置 `Unassigned` 不支持设置上限（返回 `400 BadRequest`）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="billingGroupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BillingGroup> SetBillingGroupLimitAsync(
            string organizationId,
            string billingGroupId,

            global::Qoder.Admin.SetBillingGroupLimitRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 设置计费组上限<br/>
        /// 设置每个统计期间应用于该计费组的共享 Credits 上限。适用版本：Enterprise。<br/>
        /// - `limitAmount` 必填，以防止因省略字段而意外将计费组冻结。新值会立即作用于后续 Credits 消耗。<br/>
        /// - 取值：`-1` 不限额；`0` 冻结计费组；大于 `0` 为该统计期间的 Credits 上限。<br/>
        /// - 该上限是软性拦截阈值：记录用量达到上限后，会阻止后续从组织共享 Credits 资源池中消耗。进行中或并发的消耗以及延迟记账可能使 `currentUsed` 超过 `limitAmount`，因此不要将其视为绝对硬上限。<br/>
        /// - 将上限降低到当前用量或以下，会阻止后续消耗。<br/>
        /// - 系统内置 `Unassigned` 不支持设置上限（返回 `400 BadRequest`）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="billingGroupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.BillingGroup>> SetBillingGroupLimitAsResponseAsync(
            string organizationId,
            string billingGroupId,

            global::Qoder.Admin.SetBillingGroupLimitRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 设置计费组上限<br/>
        /// 设置每个统计期间应用于该计费组的共享 Credits 上限。适用版本：Enterprise。<br/>
        /// - `limitAmount` 必填，以防止因省略字段而意外将计费组冻结。新值会立即作用于后续 Credits 消耗。<br/>
        /// - 取值：`-1` 不限额；`0` 冻结计费组；大于 `0` 为该统计期间的 Credits 上限。<br/>
        /// - 该上限是软性拦截阈值：记录用量达到上限后，会阻止后续从组织共享 Credits 资源池中消耗。进行中或并发的消耗以及延迟记账可能使 `currentUsed` 超过 `limitAmount`，因此不要将其视为绝对硬上限。<br/>
        /// - 将上限降低到当前用量或以下，会阻止后续消耗。<br/>
        /// - 系统内置 `Unassigned` 不支持设置上限（返回 `400 BadRequest`）。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="billingGroupId"></param>
        /// <param name="limitAmount">
        /// 统计期间共享 Credits 上限：`-1` 不限额；`0` 冻结计费组；大于 `0` 为该统计期间的 Credits 上限。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BillingGroup> SetBillingGroupLimitAsync(
            string organizationId,
            string billingGroupId,
            double limitAmount,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}