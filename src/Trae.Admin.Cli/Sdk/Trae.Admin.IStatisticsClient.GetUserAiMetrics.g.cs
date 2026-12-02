#nullable enable

namespace Trae.Admin
{
    public partial interface IStatisticsClient
    {
        /// <summary>
        /// 获取成员的 AI 使用数据<br/>
        /// 获取指定时间范围内，指定成员的 AI 使用数据汇总与逐日趋势，按成员维度返回。<br/>
        /// **注意事项**<br/>
        /// - 时间跨度最长为 180 天。<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释。<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统分别对成员 ID 和邮箱去重；去重后两个数组的元素总数不得超过 100。同一成员同时通过 ID 和邮箱传入时仍按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - `use_git_ai` 控制代码贡献数据（`ai_commit_lines`、`non_ai_commit_lines`、`total_commit_lines`）的统计口径；查询范围内同时包含两种口径的数据时聚合后再计算。<br/>
        /// 所需权限：`statistics:read`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。成员相关：30007 用户不存在。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetUserAiMetricsResponse> GetUserAiMetricsAsync(

            global::Trae.Admin.GetUserAiMetricsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取成员的 AI 使用数据<br/>
        /// 获取指定时间范围内，指定成员的 AI 使用数据汇总与逐日趋势，按成员维度返回。<br/>
        /// **注意事项**<br/>
        /// - 时间跨度最长为 180 天。<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释。<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统分别对成员 ID 和邮箱去重；去重后两个数组的元素总数不得超过 100。同一成员同时通过 ID 和邮箱传入时仍按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - `use_git_ai` 控制代码贡献数据（`ai_commit_lines`、`non_ai_commit_lines`、`total_commit_lines`）的统计口径；查询范围内同时包含两种口径的数据时聚合后再计算。<br/>
        /// 所需权限：`statistics:read`。常见错误码：4001 请求参数无效（如日期格式错误或时间跨度超限）；30017 权限不足或套餐不支持；2003 数据服务异常。成员相关：30007 用户不存在。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.GetUserAiMetricsResponse>> GetUserAiMetricsAsResponseAsync(

            global::Trae.Admin.GetUserAiMetricsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取成员的 AI 使用数据<br/>
        /// 获取指定时间范围内，指定成员的 AI 使用数据汇总与逐日趋势，按成员维度返回。<br/>
        /// **注意事项**<br/>
        /// - 时间跨度最长为 180 天。<br/>
        /// - 日期按 `timezone`（默认 `Asia/Shanghai`）解释。<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统分别对成员 ID 和邮箱去重；去重后两个数组的元素总数不得超过 100。同一成员同时通过 ID 和邮箱传入时仍按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - `use_git_ai` 控制代码贡献数据（`ai_commit_lines`、`non_ai_commit_lines`、`total_commit_lines`）的统计口径；查询范围内同时包含两种口径的数据时聚合后再计算。<br/>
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
        /// 目标成员的 ID 列表。条件必填：与 `emails` 至少传一个；去重后 `user_ids` 与 `emails` 元素总数不超过 100。成员 ID 可通过「获取成员列表」接口获取。<br/>
        /// Example: [123456]
        /// </param>
        /// <param name="emails">
        /// 目标成员的邮箱列表。条件必填：与 `user_ids` 至少传一个；去重后 `user_ids` 与 `emails` 元素总数不超过 100。成员邮箱可通过「获取成员列表」接口获取。<br/>
        /// Example: [alice@example.com]
        /// </param>
        /// <param name="useGitAi">
        /// 是否按 Git AI 统计口径返回代码贡献数据：`true` 按 Git AI 统计口径；`false` 按原有统计口径。<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetUserAiMetricsResponse> GetUserAiMetricsAsync(
            string startDate,
            string endDate,
            string? timezone = default,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? emails = default,
            bool? useGitAi = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}