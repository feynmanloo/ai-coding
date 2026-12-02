#nullable enable

namespace Trae.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 设置成员的个人用量限额<br/>
        /// 为指定成员设置个人用量限额，包括 TRAE 内置模型和企业内置模型的限额配置。<br/>
        /// 所需权限：`quota:write`。<br/>
        /// **生效规则**<br/>
        /// - 个人用量限额优先于企业人均用量限额生效；企业整体用量限额或共享额度池总额仍会约束成员的实际可用额度。<br/>
        /// - 部分更新：仅更新请求中显式传入的额度参数。未传入的限额参数/模型保留当前配置；模型数组中的模型若已有个人限额则更新，否则追加。<br/>
        /// - 显式传入 `0` 表示该维度"不限制"（不再受企业人均限额约束，但仍受企业整体限额或共享额度池总额约束）；正整数表示具体限额。<br/>
        /// - 不支持通过本接口清除个人限额配置；恢复企业默认配置需在控制台"用量管理"中使用"恢复默认配额"。<br/>
        /// **前置条件**：先确认企业当前的限额配置粒度 `quota_granularity`（推荐调用"查询成员的个人用量限额"接口 `queryUserUsageQuota`），它决定哪些参数生效：<br/>
        /// `all` 时使用 `total_excess_quota`；`per_model` 时使用 `trae_model_excess_quota`。<br/>
        /// **注意事项**<br/>
        /// - `emails` 与 `user_ids` 至少传入一个，可同时传入；系统解析后对重复成员去重，去重后单次最多 50 个成员。<br/>
        /// - `total_excess_quota` 与 `trae_model_excess_quota` 互斥，单次请求只能传入其中一个。<br/>
        /// - 至少需传入 `basic_quota`、`total_excess_quota`、`trae_model_excess_quota`、`custom_model_excess_quota` 之一。<br/>
        /// - 限额数值须为 `0` 或正整数；模型数组中 `name` 不得重复。<br/>
        /// - 建议：当 `trae_model_quota_type` 为 `token` 时，正数限额按 10000 Token 精度向下取整，建议传入 10000 的整数倍。<br/>
        /// **响应**：全部成功时 `code` 为 0、`data` 为 null。部分成员成功时返回 `code` 60110（partial success），<br/>
        /// `data` 中包含 `succeeded_users`、`failed_users`、`error_detail`；应先查询 `failed_users` 的当前限额状态再重试失败成员。<br/>
        /// **相关错误码**：30045 限额数值不合法（须为非负整数且未超过系统上限）；60100 `trae_model_quota_type` 与企业当前计算模式不匹配；<br/>
        /// 60101 企业未开启共享额度池却传入了 `basic_quota`；60102 额度配置粒度冲突（`all` 应传 `total_excess_quota`，`per_model` 应传 `trae_model_excess_quota`）；<br/>
        /// 60103 模型展示名不存在；60110 部分成功。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.SetUserUsageQuotaResponse> SetUserUsageQuotaAsync(

            global::Trae.Admin.SetUserUsageQuotaRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 设置成员的个人用量限额<br/>
        /// 为指定成员设置个人用量限额，包括 TRAE 内置模型和企业内置模型的限额配置。<br/>
        /// 所需权限：`quota:write`。<br/>
        /// **生效规则**<br/>
        /// - 个人用量限额优先于企业人均用量限额生效；企业整体用量限额或共享额度池总额仍会约束成员的实际可用额度。<br/>
        /// - 部分更新：仅更新请求中显式传入的额度参数。未传入的限额参数/模型保留当前配置；模型数组中的模型若已有个人限额则更新，否则追加。<br/>
        /// - 显式传入 `0` 表示该维度"不限制"（不再受企业人均限额约束，但仍受企业整体限额或共享额度池总额约束）；正整数表示具体限额。<br/>
        /// - 不支持通过本接口清除个人限额配置；恢复企业默认配置需在控制台"用量管理"中使用"恢复默认配额"。<br/>
        /// **前置条件**：先确认企业当前的限额配置粒度 `quota_granularity`（推荐调用"查询成员的个人用量限额"接口 `queryUserUsageQuota`），它决定哪些参数生效：<br/>
        /// `all` 时使用 `total_excess_quota`；`per_model` 时使用 `trae_model_excess_quota`。<br/>
        /// **注意事项**<br/>
        /// - `emails` 与 `user_ids` 至少传入一个，可同时传入；系统解析后对重复成员去重，去重后单次最多 50 个成员。<br/>
        /// - `total_excess_quota` 与 `trae_model_excess_quota` 互斥，单次请求只能传入其中一个。<br/>
        /// - 至少需传入 `basic_quota`、`total_excess_quota`、`trae_model_excess_quota`、`custom_model_excess_quota` 之一。<br/>
        /// - 限额数值须为 `0` 或正整数；模型数组中 `name` 不得重复。<br/>
        /// - 建议：当 `trae_model_quota_type` 为 `token` 时，正数限额按 10000 Token 精度向下取整，建议传入 10000 的整数倍。<br/>
        /// **响应**：全部成功时 `code` 为 0、`data` 为 null。部分成员成功时返回 `code` 60110（partial success），<br/>
        /// `data` 中包含 `succeeded_users`、`failed_users`、`error_detail`；应先查询 `failed_users` 的当前限额状态再重试失败成员。<br/>
        /// **相关错误码**：30045 限额数值不合法（须为非负整数且未超过系统上限）；60100 `trae_model_quota_type` 与企业当前计算模式不匹配；<br/>
        /// 60101 企业未开启共享额度池却传入了 `basic_quota`；60102 额度配置粒度冲突（`all` 应传 `total_excess_quota`，`per_model` 应传 `trae_model_excess_quota`）；<br/>
        /// 60103 模型展示名不存在；60110 部分成功。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.SetUserUsageQuotaResponse>> SetUserUsageQuotaAsResponseAsync(

            global::Trae.Admin.SetUserUsageQuotaRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 设置成员的个人用量限额<br/>
        /// 为指定成员设置个人用量限额，包括 TRAE 内置模型和企业内置模型的限额配置。<br/>
        /// 所需权限：`quota:write`。<br/>
        /// **生效规则**<br/>
        /// - 个人用量限额优先于企业人均用量限额生效；企业整体用量限额或共享额度池总额仍会约束成员的实际可用额度。<br/>
        /// - 部分更新：仅更新请求中显式传入的额度参数。未传入的限额参数/模型保留当前配置；模型数组中的模型若已有个人限额则更新，否则追加。<br/>
        /// - 显式传入 `0` 表示该维度"不限制"（不再受企业人均限额约束，但仍受企业整体限额或共享额度池总额约束）；正整数表示具体限额。<br/>
        /// - 不支持通过本接口清除个人限额配置；恢复企业默认配置需在控制台"用量管理"中使用"恢复默认配额"。<br/>
        /// **前置条件**：先确认企业当前的限额配置粒度 `quota_granularity`（推荐调用"查询成员的个人用量限额"接口 `queryUserUsageQuota`），它决定哪些参数生效：<br/>
        /// `all` 时使用 `total_excess_quota`；`per_model` 时使用 `trae_model_excess_quota`。<br/>
        /// **注意事项**<br/>
        /// - `emails` 与 `user_ids` 至少传入一个，可同时传入；系统解析后对重复成员去重，去重后单次最多 50 个成员。<br/>
        /// - `total_excess_quota` 与 `trae_model_excess_quota` 互斥，单次请求只能传入其中一个。<br/>
        /// - 至少需传入 `basic_quota`、`total_excess_quota`、`trae_model_excess_quota`、`custom_model_excess_quota` 之一。<br/>
        /// - 限额数值须为 `0` 或正整数；模型数组中 `name` 不得重复。<br/>
        /// - 建议：当 `trae_model_quota_type` 为 `token` 时，正数限额按 10000 Token 精度向下取整，建议传入 10000 的整数倍。<br/>
        /// **响应**：全部成功时 `code` 为 0、`data` 为 null。部分成员成功时返回 `code` 60110（partial success），<br/>
        /// `data` 中包含 `succeeded_users`、`failed_users`、`error_detail`；应先查询 `failed_users` 的当前限额状态再重试失败成员。<br/>
        /// **相关错误码**：30045 限额数值不合法（须为非负整数且未超过系统上限）；60100 `trae_model_quota_type` 与企业当前计算模式不匹配；<br/>
        /// 60101 企业未开启共享额度池却传入了 `basic_quota`；60102 额度配置粒度冲突（`all` 应传 `total_excess_quota`，`per_model` 应传 `trae_model_excess_quota`）；<br/>
        /// 60103 模型展示名不存在；60110 部分成功。
        /// </summary>
        /// <param name="emails">
        /// 条件必填。目标成员的邮箱列表，与 `user_ids` 至少传入一个。可通过"获取成员列表"接口获取。
        /// </param>
        /// <param name="userIds">
        /// 条件必填。目标成员的 ID 列表，与 `emails` 至少传入一个。可通过"获取成员列表"接口获取。
        /// </param>
        /// <param name="traeModelQuotaType">
        /// 企业当前对 TRAE 内置模型采用的用量计算模式：<br/>
        /// - `token`：按 Token 计，仅对旧企业版套餐有效。<br/>
        /// - `price`：按金额计（单位：元），仅对新企业版套餐有效。
        /// </param>
        /// <param name="basicQuota">
        /// 成员可用的基础会话额度。取值范围 [0, 企业整体限额]，`0` 表示不设置限额。<br/>
        /// 该额度来自共享额度池，仅对旗舰版套餐和 TRAE 内置模型生效；企业未开启共享额度池时传入将返回 60101。
        /// </param>
        /// <param name="totalExcessQuota">
        /// 成员使用 TRAE 内置模型时可用的全部模型总超额会话额度。取值范围 [0, 9999999998]，`0` 表示不设置限额。<br/>
        /// 仅当 `quota_granularity` 为 `all` 时有效；与 `trae_model_excess_quota` 互斥。
        /// </param>
        /// <param name="traeModelExcessQuota">
        /// 成员使用 TRAE 内置模型时，指定单个模型可用的超额会话额度。仅当 `quota_granularity` 为 `per_model` 时有效；<br/>
        /// 与 `total_excess_quota` 互斥；模型名不得重复。
        /// </param>
        /// <param name="customModelExcessQuota">
        /// 成员使用企业内置模型时可用的额度，生效与否不受 `quota_granularity` 限制；模型名不得重复。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.SetUserUsageQuotaResponse> SetUserUsageQuotaAsync(
            global::Trae.Admin.QuotaTraeModelQuotaType traeModelQuotaType,
            global::System.Collections.Generic.IList<string>? emails = default,
            global::System.Collections.Generic.IList<string>? userIds = default,
            long? basicQuota = default,
            long? totalExcessQuota = default,
            global::System.Collections.Generic.IList<global::Trae.Admin.QuotaTraeModelExcessQuota>? traeModelExcessQuota = default,
            global::System.Collections.Generic.IList<global::Trae.Admin.QuotaCustomModelExcessQuota>? customModelExcessQuota = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}