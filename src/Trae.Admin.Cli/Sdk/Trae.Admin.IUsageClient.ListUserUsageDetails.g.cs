#nullable enable

namespace Trae.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 按成员查询用量明细<br/>
        /// 按成员返回模型调用的用量明细（分页），每条明细附带用量发生时成员的直属部门。<br/>
        /// 所需权限：`statistics:read`。<br/>
        /// **注意事项**<br/>
        /// - 时间范围为 Unix 秒时间戳，时间跨度最长为 180 天。<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统分别对 ID 和邮箱去重；去重后两个数组元素总数不得超过 100。<br/>
        ///   同一成员同时通过 ID 和邮箱传入时按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - 部门归属在聚合与分页前计算。成员在统计周期内发生部门变更时，变更前后的用量会拆分为不同明细项。<br/>
        /// - 分页参数 `page`/`page_size` 位于请求体中。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.ListUserUsageDetailsResponse> ListUserUsageDetailsAsync(

            global::Trae.Admin.ListUserUsageDetailsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 按成员查询用量明细<br/>
        /// 按成员返回模型调用的用量明细（分页），每条明细附带用量发生时成员的直属部门。<br/>
        /// 所需权限：`statistics:read`。<br/>
        /// **注意事项**<br/>
        /// - 时间范围为 Unix 秒时间戳，时间跨度最长为 180 天。<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统分别对 ID 和邮箱去重；去重后两个数组元素总数不得超过 100。<br/>
        ///   同一成员同时通过 ID 和邮箱传入时按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - 部门归属在聚合与分页前计算。成员在统计周期内发生部门变更时，变更前后的用量会拆分为不同明细项。<br/>
        /// - 分页参数 `page`/`page_size` 位于请求体中。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.ListUserUsageDetailsResponse>> ListUserUsageDetailsAsResponseAsync(

            global::Trae.Admin.ListUserUsageDetailsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 按成员查询用量明细<br/>
        /// 按成员返回模型调用的用量明细（分页），每条明细附带用量发生时成员的直属部门。<br/>
        /// 所需权限：`statistics:read`。<br/>
        /// **注意事项**<br/>
        /// - 时间范围为 Unix 秒时间戳，时间跨度最长为 180 天。<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统分别对 ID 和邮箱去重；去重后两个数组元素总数不得超过 100。<br/>
        ///   同一成员同时通过 ID 和邮箱传入时按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - 部门归属在聚合与分页前计算。成员在统计周期内发生部门变更时，变更前后的用量会拆分为不同明细项。<br/>
        /// - 分页参数 `page`/`page_size` 位于请求体中。
        /// </summary>
        /// <param name="startTime">
        /// 查询开始时间，Unix 秒时间戳。
        /// </param>
        /// <param name="endTime">
        /// 查询结束时间，Unix 秒时间戳。
        /// </param>
        /// <param name="userIds">
        /// 条件必填。目标成员的 ID 列表，与 `emails` 至少传入一个。
        /// </param>
        /// <param name="emails">
        /// 条件必填。目标成员的邮箱列表，与 `user_ids` 至少传入一个。
        /// </param>
        /// <param name="page">
        /// 需返回的页码，从 1 开始。<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页返回的数量。取值范围 [1, 500]。<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.ListUserUsageDetailsResponse> ListUserUsageDetailsAsync(
            long startTime,
            long endTime,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? emails = default,
            int? page = default,
            int? pageSize = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}