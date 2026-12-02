#nullable enable

namespace Trae.Admin
{
    public partial interface IUsersClient
    {
        /// <summary>
        /// 批量获取成员信息<br/>
        /// 批量获取企业成员的信息。可通过成员 ID、邮箱，或两者组合精确查询成员。适用于批量读取、缓存同步及成员存在性检查。<br/>
        /// 所需权限：`users:read`。<br/>
        /// 注意事项：<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统会分别对成员 ID 和邮箱去重；去重后两个数组的元素总数不得超过 100。<br/>
        ///   同一成员同时通过 ID 和邮箱传入时，仍按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - `items` 按固定顺序返回：先按 `user_ids` 首次出现顺序返回命中成员，再按 `emails` 首次出现顺序返回命中成员。<br/>
        /// - 不属于当前企业的成员 ID 或邮箱按未找到处理，不会返回其所属的其他企业中的信息。<br/>
        /// - 已注销的成员按未找到处理；曾被移除的成员会正常返回，状态为 `removed`。<br/>
        /// 说明：原文响应参数表将 `not_found_user_ids`/`not_found_emails` 列在 `items[]` 下，但响应示例中二者位于 `data` 层级；本规范按示例建模于 `data` 层级。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.BatchGetUsersResponse> BatchGetUsersAsync(

            global::Trae.Admin.BatchGetUsersRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量获取成员信息<br/>
        /// 批量获取企业成员的信息。可通过成员 ID、邮箱，或两者组合精确查询成员。适用于批量读取、缓存同步及成员存在性检查。<br/>
        /// 所需权限：`users:read`。<br/>
        /// 注意事项：<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统会分别对成员 ID 和邮箱去重；去重后两个数组的元素总数不得超过 100。<br/>
        ///   同一成员同时通过 ID 和邮箱传入时，仍按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - `items` 按固定顺序返回：先按 `user_ids` 首次出现顺序返回命中成员，再按 `emails` 首次出现顺序返回命中成员。<br/>
        /// - 不属于当前企业的成员 ID 或邮箱按未找到处理，不会返回其所属的其他企业中的信息。<br/>
        /// - 已注销的成员按未找到处理；曾被移除的成员会正常返回，状态为 `removed`。<br/>
        /// 说明：原文响应参数表将 `not_found_user_ids`/`not_found_emails` 列在 `items[]` 下，但响应示例中二者位于 `data` 层级；本规范按示例建模于 `data` 层级。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.BatchGetUsersResponse>> BatchGetUsersAsResponseAsync(

            global::Trae.Admin.BatchGetUsersRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量获取成员信息<br/>
        /// 批量获取企业成员的信息。可通过成员 ID、邮箱，或两者组合精确查询成员。适用于批量读取、缓存同步及成员存在性检查。<br/>
        /// 所需权限：`users:read`。<br/>
        /// 注意事项：<br/>
        /// - `user_ids` 与 `emails` 至少传入一个。系统会分别对成员 ID 和邮箱去重；去重后两个数组的元素总数不得超过 100。<br/>
        ///   同一成员同时通过 ID 和邮箱传入时，仍按两个元素计数，但响应中该成员只返回一次。<br/>
        /// - `items` 按固定顺序返回：先按 `user_ids` 首次出现顺序返回命中成员，再按 `emails` 首次出现顺序返回命中成员。<br/>
        /// - 不属于当前企业的成员 ID 或邮箱按未找到处理，不会返回其所属的其他企业中的信息。<br/>
        /// - 已注销的成员按未找到处理；曾被移除的成员会正常返回，状态为 `removed`。<br/>
        /// 说明：原文响应参数表将 `not_found_user_ids`/`not_found_emails` 列在 `items[]` 下，但响应示例中二者位于 `data` 层级；本规范按示例建模于 `data` 层级。
        /// </summary>
        /// <param name="userIds">
        /// 条件必填（与 `emails` 至少传一个）。目标成员的 ID 列表。原文允许每项为十进制字符串或无小数整数，<br/>
        /// 建议使用字符串以避免大整数精度损失（本规范按字符串建模）。字符串 ID 在查询前会去除首尾空白。
        /// </param>
        /// <param name="emails">
        /// 条件必填（与 `user_ids` 至少传一个）。目标成员的邮箱列表。查询前去除首尾空白，并按不区分大小写的方式查询。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.BatchGetUsersResponse> BatchGetUsersAsync(
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? emails = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}