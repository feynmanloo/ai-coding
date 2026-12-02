#nullable enable

namespace Trae.Admin
{
    public partial interface IStatisticsClient
    {
        /// <summary>
        /// 获取企业的 MCP 使用排行<br/>
        /// 获取指定时间范围内，企业整体的 MCP 使用排行（按调用次数返回前 `top_n` 个 MCP）。<br/>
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
        /// <param name="topN">
        /// Default Value: 20
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetEnterpriseMcpRankingResponse> GetEnterpriseMcpRankingAsync(
            string startDate,
            string endDate,
            string? timezone = default,
            int? topN = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取企业的 MCP 使用排行<br/>
        /// 获取指定时间范围内，企业整体的 MCP 使用排行（按调用次数返回前 `top_n` 个 MCP）。<br/>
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
        /// <param name="topN">
        /// Default Value: 20
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.GetEnterpriseMcpRankingResponse>> GetEnterpriseMcpRankingAsResponseAsync(
            string startDate,
            string endDate,
            string? timezone = default,
            int? topN = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}