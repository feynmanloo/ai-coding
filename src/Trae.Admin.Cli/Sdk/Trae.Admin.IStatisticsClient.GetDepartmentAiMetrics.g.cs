#nullable enable

namespace Trae.Admin
{
    public partial interface IStatisticsClient
    {
        /// <summary>
        /// 获取部门的 AI 使用数据<br/>
        /// 获取指定时间范围内，指定部门（1 至 100 个）的 AI 使用数据汇总与逐日数据。适用于按部门查看 AI 使用情况、分析用量趋势及生成运营报表。<br/>
        /// **注意事项**<br/>
        /// - 统计数据按用量发生时的部门归属聚合。成员变更部门后，变更前的数据仍归属原部门；同一天内变更部门时，当日数据归入新部门。<br/>
        /// - 时间跨度最长为 180 天。<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释。<br/>
        /// - 文档示例中的比率字段为 0.68 这类小数，而字段说明为百分比（%），取值尺度以实际返回为准。<br/>
        /// 所需权限：`statistics:read`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。部门相关：30100 部门不存在；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetDepartmentAiMetricsResponse> GetDepartmentAiMetricsAsync(

            global::Trae.Admin.GetDepartmentAiMetricsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取部门的 AI 使用数据<br/>
        /// 获取指定时间范围内，指定部门（1 至 100 个）的 AI 使用数据汇总与逐日数据。适用于按部门查看 AI 使用情况、分析用量趋势及生成运营报表。<br/>
        /// **注意事项**<br/>
        /// - 统计数据按用量发生时的部门归属聚合。成员变更部门后，变更前的数据仍归属原部门；同一天内变更部门时，当日数据归入新部门。<br/>
        /// - 时间跨度最长为 180 天。<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释。<br/>
        /// - 文档示例中的比率字段为 0.68 这类小数，而字段说明为百分比（%），取值尺度以实际返回为准。<br/>
        /// 所需权限：`statistics:read`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。部门相关：30100 部门不存在；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.GetDepartmentAiMetricsResponse>> GetDepartmentAiMetricsAsResponseAsync(

            global::Trae.Admin.GetDepartmentAiMetricsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取部门的 AI 使用数据<br/>
        /// 获取指定时间范围内，指定部门（1 至 100 个）的 AI 使用数据汇总与逐日数据。适用于按部门查看 AI 使用情况、分析用量趋势及生成运营报表。<br/>
        /// **注意事项**<br/>
        /// - 统计数据按用量发生时的部门归属聚合。成员变更部门后，变更前的数据仍归属原部门；同一天内变更部门时，当日数据归入新部门。<br/>
        /// - 时间跨度最长为 180 天。<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释。<br/>
        /// - 文档示例中的比率字段为 0.68 这类小数，而字段说明为百分比（%），取值尺度以实际返回为准。<br/>
        /// 所需权限：`statistics:read`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。部门相关：30100 部门不存在；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="startDate">
        /// 开始日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-01
        /// </param>
        /// <param name="endDate">
        /// 结束日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-15
        /// </param>
        /// <param name="timezone">
        /// 时区，需使用 IANA 时区名称（如 `Asia/Shanghai`）。<br/>
        /// Default Value: Asia/Shanghai<br/>
        /// Example: Asia/Shanghai
        /// </param>
        /// <param name="departmentIds">
        /// 目标部门的 ID 列表，1 至 100 个。部门 ID 可通过「获取单个父部门下的子部门」或「按关键字搜索部门」接口获取。<br/>
        /// Example: [20001]
        /// </param>
        /// <param name="includeSubtree">
        /// 是否包含目标部门所有后代部门的数据：`true` / `null` / 省略 表示包含所有后代部门；`false` 仅包含目标部门。<br/>
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetDepartmentAiMetricsResponse> GetDepartmentAiMetricsAsync(
            string startDate,
            string endDate,
            global::System.Collections.Generic.IList<string> departmentIds,
            string? timezone = default,
            bool? includeSubtree = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}