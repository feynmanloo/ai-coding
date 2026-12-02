#nullable enable

namespace Trae.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 查询成员在各个模型中的用量<br/>
        /// 查询指定时间范围内，指定成员在各个模型中的 Token 用量和扣费金额（按模型汇总）。<br/>
        /// 所需权限：`statistics:read`。<br/>
        /// **注意事项**<br/>
        /// - 时间范围为 Unix 秒时间戳，时间跨度最长为 180 天。<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统分别对 ID 和邮箱去重；去重后两个数组元素总数不得超过 100。<br/>
        ///   同一成员同时通过 ID 和邮箱传入时按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - `amount` 仅统计 TRAE 内置模型的金额；企业自定义模型的金额字段皆返回 `0.000000`。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetUserModelUsageResponse> GetUserModelUsageAsync(

            global::Trae.Admin.GetUserModelUsageRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询成员在各个模型中的用量<br/>
        /// 查询指定时间范围内，指定成员在各个模型中的 Token 用量和扣费金额（按模型汇总）。<br/>
        /// 所需权限：`statistics:read`。<br/>
        /// **注意事项**<br/>
        /// - 时间范围为 Unix 秒时间戳，时间跨度最长为 180 天。<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统分别对 ID 和邮箱去重；去重后两个数组元素总数不得超过 100。<br/>
        ///   同一成员同时通过 ID 和邮箱传入时按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - `amount` 仅统计 TRAE 内置模型的金额；企业自定义模型的金额字段皆返回 `0.000000`。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.GetUserModelUsageResponse>> GetUserModelUsageAsResponseAsync(

            global::Trae.Admin.GetUserModelUsageRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询成员在各个模型中的用量<br/>
        /// 查询指定时间范围内，指定成员在各个模型中的 Token 用量和扣费金额（按模型汇总）。<br/>
        /// 所需权限：`statistics:read`。<br/>
        /// **注意事项**<br/>
        /// - 时间范围为 Unix 秒时间戳，时间跨度最长为 180 天。<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统分别对 ID 和邮箱去重；去重后两个数组元素总数不得超过 100。<br/>
        ///   同一成员同时通过 ID 和邮箱传入时按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - `amount` 仅统计 TRAE 内置模型的金额；企业自定义模型的金额字段皆返回 `0.000000`。
        /// </summary>
        /// <param name="startTime">
        /// 查询开始时间，Unix 秒时间戳。
        /// </param>
        /// <param name="endTime">
        /// 查询结束时间，Unix 秒时间戳。
        /// </param>
        /// <param name="userIds">
        /// 条件必填。目标成员的 ID 列表，与 `emails` 至少传一个。文档类型为"string[] 或 int[]"，此处按字符串建模。
        /// </param>
        /// <param name="emails">
        /// 条件必填。目标成员的邮箱列表，与 `user_ids` 至少传一个。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetUserModelUsageResponse> GetUserModelUsageAsync(
            long startTime,
            long endTime,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? emails = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}