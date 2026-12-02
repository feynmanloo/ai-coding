#nullable enable

namespace Trae.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 查询成员的个人用量限额<br/>
        /// 查询指定成员当前的用量限额，包括 TRAE 内置模型和企业内置模型的成员个人限额配置；<br/>
        /// 同时返回企业当前的用量计算模式（`trae_model_quota_type`）、是否启用共享额度池（`pooling_enabled`）与额度配置粒度（`quota_granularity`），<br/>
        /// 可作为调用 `setUserUsageQuota` 前的前置查询。<br/>
        /// 所需权限：`quota:read`。<br/>
        /// **注意事项**<br/>
        /// - `emails` 与 `user_ids` 至少传入一个，可同时传入；系统解析后对重复成员去重，去重后单次最多 50 个成员。<br/>
        /// - 未查询到或不属于当前企业的成员标识会出现在 `not_found_users` 中。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.QueryUserUsageQuotaResponse> QueryUserUsageQuotaAsync(

            global::Trae.Admin.QueryUserUsageQuotaRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询成员的个人用量限额<br/>
        /// 查询指定成员当前的用量限额，包括 TRAE 内置模型和企业内置模型的成员个人限额配置；<br/>
        /// 同时返回企业当前的用量计算模式（`trae_model_quota_type`）、是否启用共享额度池（`pooling_enabled`）与额度配置粒度（`quota_granularity`），<br/>
        /// 可作为调用 `setUserUsageQuota` 前的前置查询。<br/>
        /// 所需权限：`quota:read`。<br/>
        /// **注意事项**<br/>
        /// - `emails` 与 `user_ids` 至少传入一个，可同时传入；系统解析后对重复成员去重，去重后单次最多 50 个成员。<br/>
        /// - 未查询到或不属于当前企业的成员标识会出现在 `not_found_users` 中。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.QueryUserUsageQuotaResponse>> QueryUserUsageQuotaAsResponseAsync(

            global::Trae.Admin.QueryUserUsageQuotaRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询成员的个人用量限额<br/>
        /// 查询指定成员当前的用量限额，包括 TRAE 内置模型和企业内置模型的成员个人限额配置；<br/>
        /// 同时返回企业当前的用量计算模式（`trae_model_quota_type`）、是否启用共享额度池（`pooling_enabled`）与额度配置粒度（`quota_granularity`），<br/>
        /// 可作为调用 `setUserUsageQuota` 前的前置查询。<br/>
        /// 所需权限：`quota:read`。<br/>
        /// **注意事项**<br/>
        /// - `emails` 与 `user_ids` 至少传入一个，可同时传入；系统解析后对重复成员去重，去重后单次最多 50 个成员。<br/>
        /// - 未查询到或不属于当前企业的成员标识会出现在 `not_found_users` 中。
        /// </summary>
        /// <param name="emails">
        /// 条件必填。目标成员的邮箱列表，与 `user_ids` 至少传入一个。
        /// </param>
        /// <param name="userIds">
        /// 条件必填。目标成员的 ID 列表，与 `emails` 至少传入一个。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.QueryUserUsageQuotaResponse> QueryUserUsageQuotaAsync(
            global::System.Collections.Generic.IList<string>? emails = default,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}