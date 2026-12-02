#nullable enable

namespace Trae.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 查询部门在各个模型中的用量<br/>
        /// 查询指定时间范围内，指定部门在各个模型中的 Token 用量和扣费金额（按模型汇总），适用于核算部门成本、分析模型使用结构等场景。<br/>
        /// 所需权限：`statistics:read`。<br/>
        /// **注意事项**<br/>
        /// - 时间范围为 Unix 秒时间戳，时间跨度最长为 180 天。<br/>
        /// - `department_ids` 为 1 到 100 个部门 ID。<br/>
        /// - `include_subtree` 为 `true`、`null` 或省略时包含目标部门所有后代部门的数据；`false` 仅包含目标部门。<br/>
        /// - 成员在查询期内调整过部门时，其用量按发生时的部门归属拆分统计。<br/>
        /// - `amount` 仅统计 TRAE 内置模型（`model_source` 为 `Trae`）的用量金额。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetDepartmentModelUsageResponse> GetDepartmentModelUsageAsync(

            global::Trae.Admin.GetDepartmentModelUsageRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询部门在各个模型中的用量<br/>
        /// 查询指定时间范围内，指定部门在各个模型中的 Token 用量和扣费金额（按模型汇总），适用于核算部门成本、分析模型使用结构等场景。<br/>
        /// 所需权限：`statistics:read`。<br/>
        /// **注意事项**<br/>
        /// - 时间范围为 Unix 秒时间戳，时间跨度最长为 180 天。<br/>
        /// - `department_ids` 为 1 到 100 个部门 ID。<br/>
        /// - `include_subtree` 为 `true`、`null` 或省略时包含目标部门所有后代部门的数据；`false` 仅包含目标部门。<br/>
        /// - 成员在查询期内调整过部门时，其用量按发生时的部门归属拆分统计。<br/>
        /// - `amount` 仅统计 TRAE 内置模型（`model_source` 为 `Trae`）的用量金额。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.GetDepartmentModelUsageResponse>> GetDepartmentModelUsageAsResponseAsync(

            global::Trae.Admin.GetDepartmentModelUsageRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询部门在各个模型中的用量<br/>
        /// 查询指定时间范围内，指定部门在各个模型中的 Token 用量和扣费金额（按模型汇总），适用于核算部门成本、分析模型使用结构等场景。<br/>
        /// 所需权限：`statistics:read`。<br/>
        /// **注意事项**<br/>
        /// - 时间范围为 Unix 秒时间戳，时间跨度最长为 180 天。<br/>
        /// - `department_ids` 为 1 到 100 个部门 ID。<br/>
        /// - `include_subtree` 为 `true`、`null` 或省略时包含目标部门所有后代部门的数据；`false` 仅包含目标部门。<br/>
        /// - 成员在查询期内调整过部门时，其用量按发生时的部门归属拆分统计。<br/>
        /// - `amount` 仅统计 TRAE 内置模型（`model_source` 为 `Trae`）的用量金额。
        /// </summary>
        /// <param name="startTime">
        /// 开始时间，Unix 秒级时间戳。时间跨度最长 180 天。
        /// </param>
        /// <param name="endTime">
        /// 结束时间，Unix 秒级时间戳。
        /// </param>
        /// <param name="departmentIds">
        /// 目标部门的 ID 列表，1 到 100 个。可通过"获取单个父部门的子部门"或"按关键词搜索部门"接口获取。
        /// </param>
        /// <param name="includeSubtree">
        /// 是否包含目标部门所有后代部门的数据。`true` / `null` / 省略：包含；`false`：仅目标部门。<br/>
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetDepartmentModelUsageResponse> GetDepartmentModelUsageAsync(
            long startTime,
            long endTime,
            global::System.Collections.Generic.IList<string> departmentIds,
            bool? includeSubtree = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}