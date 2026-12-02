#nullable enable

namespace Qoder.Admin
{
    public partial interface IBillingGroupsClient
    {
        /// <summary>
        /// 创建计费组<br/>
        /// 创建计费组。适用版本：Enterprise。<br/>
        /// - `name` 会去除首尾空格，且不能为空；有效计费组的名称必须唯一（重名返回 `409 AlreadyExists`）。<br/>
        /// - 无论大小写，`Unassigned` 均为保留名称。<br/>
        /// - 新计费组默认 `limitAmount: -1`（不限额）。<br/>
        /// - 创建计费组、设置上限和分配成员是互不具备事务性的独立请求；编排流程时请持久化返回的计费组 ID，并从失败步骤继续。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BillingGroup> CreateBillingGroupAsync(
            string organizationId,

            global::Qoder.Admin.CreateBillingGroupRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建计费组<br/>
        /// 创建计费组。适用版本：Enterprise。<br/>
        /// - `name` 会去除首尾空格，且不能为空；有效计费组的名称必须唯一（重名返回 `409 AlreadyExists`）。<br/>
        /// - 无论大小写，`Unassigned` 均为保留名称。<br/>
        /// - 新计费组默认 `limitAmount: -1`（不限额）。<br/>
        /// - 创建计费组、设置上限和分配成员是互不具备事务性的独立请求；编排流程时请持久化返回的计费组 ID，并从失败步骤继续。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.BillingGroup>> CreateBillingGroupAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.CreateBillingGroupRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建计费组<br/>
        /// 创建计费组。适用版本：Enterprise。<br/>
        /// - `name` 会去除首尾空格，且不能为空；有效计费组的名称必须唯一（重名返回 `409 AlreadyExists`）。<br/>
        /// - 无论大小写，`Unassigned` 均为保留名称。<br/>
        /// - 新计费组默认 `limitAmount: -1`（不限额）。<br/>
        /// - 创建计费组、设置上限和分配成员是互不具备事务性的独立请求；编排流程时请持久化返回的计费组 ID，并从失败步骤继续。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="name">
        /// 计费组名称；去除首尾空格后不能为空，有效计费组中唯一；`Unassigned`（不区分大小写）为保留名称。
        /// </param>
        /// <param name="description">
        /// 计费组描述。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BillingGroup> CreateBillingGroupAsync(
            string organizationId,
            string name,
            string? description = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}