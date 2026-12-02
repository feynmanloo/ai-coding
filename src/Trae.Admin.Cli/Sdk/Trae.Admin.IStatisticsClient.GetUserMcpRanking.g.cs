#nullable enable

namespace Trae.Admin
{
    public partial interface IStatisticsClient
    {
        /// <summary>
        /// 获取成员的 MCP 使用排行<br/>
        /// 获取指定时间范围内，指定成员的 MCP 使用排行，按成员维度返回。<br/>
        /// **注意事项**<br/>
        /// - 时间跨度最长为 180 天。<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释。<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统分别对成员 ID 和邮箱去重；去重后两个数组的元素总数不得超过 100。同一成员同时通过 ID 和邮箱传入时仍按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - 注意：该接口响应中的 `user_id` 为字符串，而「获取成员的 AI 使用数据」接口中 `user_id` 为 int64。<br/>
        /// 所需权限：`statistics:read`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。成员相关：30007 用户不存在。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetUserMcpRankingResponse> GetUserMcpRankingAsync(

            global::Trae.Admin.GetUserMcpRankingRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取成员的 MCP 使用排行<br/>
        /// 获取指定时间范围内，指定成员的 MCP 使用排行，按成员维度返回。<br/>
        /// **注意事项**<br/>
        /// - 时间跨度最长为 180 天。<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释。<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统分别对成员 ID 和邮箱去重；去重后两个数组的元素总数不得超过 100。同一成员同时通过 ID 和邮箱传入时仍按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - 注意：该接口响应中的 `user_id` 为字符串，而「获取成员的 AI 使用数据」接口中 `user_id` 为 int64。<br/>
        /// 所需权限：`statistics:read`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。成员相关：30007 用户不存在。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.GetUserMcpRankingResponse>> GetUserMcpRankingAsResponseAsync(

            global::Trae.Admin.GetUserMcpRankingRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取成员的 MCP 使用排行<br/>
        /// 获取指定时间范围内，指定成员的 MCP 使用排行，按成员维度返回。<br/>
        /// **注意事项**<br/>
        /// - 时间跨度最长为 180 天。<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释。<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统分别对成员 ID 和邮箱去重；去重后两个数组的元素总数不得超过 100。同一成员同时通过 ID 和邮箱传入时仍按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - 注意：该接口响应中的 `user_id` 为字符串，而「获取成员的 AI 使用数据」接口中 `user_id` 为 int64。<br/>
        /// 所需权限：`statistics:read`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。成员相关：30007 用户不存在。
        /// </summary>
        /// <param name="startDate">
        /// 开始日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-01
        /// </param>
        /// <param name="endDate">
        /// 结束日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-02
        /// </param>
        /// <param name="timezone">
        /// 时区，需使用 IANA 时区名称（如 `Asia/Shanghai`）。<br/>
        /// Default Value: Asia/Shanghai<br/>
        /// Example: Asia/Shanghai
        /// </param>
        /// <param name="userIds">
        /// 成员的 ID 列表。条件必填：与 `emails` 至少传一个；去重后 `user_ids` 与 `emails` 元素总数不超过 100。成员 ID 可通过「获取成员列表」接口获取。<br/>
        /// Example: [123456]
        /// </param>
        /// <param name="emails">
        /// 成员的邮箱列表。条件必填：与 `user_ids` 至少传一个；去重后 `user_ids` 与 `emails` 元素总数不超过 100。成员邮箱可通过「获取成员列表」接口获取。<br/>
        /// Example: [alice@example.com]
        /// </param>
        /// <param name="topN">
        /// 返回使用量排行前 `top_n` 的 MCP。取值范围：[1, 100]。<br/>
        /// Default Value: 20
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetUserMcpRankingResponse> GetUserMcpRankingAsync(
            string startDate,
            string endDate,
            string? timezone = default,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? emails = default,
            int? topN = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}