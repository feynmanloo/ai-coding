#nullable enable

namespace Trae.Admin
{
    public partial interface IStatisticsClient
    {
        /// <summary>
        /// 获取活跃成员数<br/>
        /// 获取指定时间范围内，企业在各客户端（TRAE、TRAE Plugin、TRAE CLI、TraeWork 桌面版/网页版的 Code 与 Work 模式）的活跃成员数。可通过 `department_id` 限定到某个部门。<br/>
        /// **注意事项**<br/>
        /// - 时间跨度最长为 180 天。<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释。<br/>
        /// 所需权限：`statistics:read`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="timezone">
        /// Default Value: Asia/Shanghai
        /// </param>
        /// <param name="departmentId"></param>
        /// <param name="includeSubtree">
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetActiveUserCountResponse> GetActiveUserCountAsync(
            string startDate,
            string endDate,
            string? timezone = default,
            string? departmentId = default,
            bool? includeSubtree = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取活跃成员数<br/>
        /// 获取指定时间范围内，企业在各客户端（TRAE、TRAE Plugin、TRAE CLI、TraeWork 桌面版/网页版的 Code 与 Work 模式）的活跃成员数。可通过 `department_id` 限定到某个部门。<br/>
        /// **注意事项**<br/>
        /// - 时间跨度最长为 180 天。<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释。<br/>
        /// 所需权限：`statistics:read`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="timezone">
        /// Default Value: Asia/Shanghai
        /// </param>
        /// <param name="departmentId"></param>
        /// <param name="includeSubtree">
        /// Default Value: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.GetActiveUserCountResponse>> GetActiveUserCountAsResponseAsync(
            string startDate,
            string endDate,
            string? timezone = default,
            string? departmentId = default,
            bool? includeSubtree = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}