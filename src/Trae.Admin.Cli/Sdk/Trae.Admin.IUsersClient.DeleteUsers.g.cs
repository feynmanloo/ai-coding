#nullable enable

namespace Trae.Admin
{
    public partial interface IUsersClient
    {
        /// <summary>
        /// 删除成员<br/>
        /// 将指定成员从企业中删除。请求参数通过 JSON 请求体传递（DELETE 携带请求体）。<br/>
        /// 所需权限：`users:delete`。<br/>
        /// 注意事项：<br/>
        /// - `user_ids` 与 `emails` 只需提供其中一个，各最多 100 个。`user_ids` 优先级高于 `emails`，同时传入时 `emails` 会被忽略。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均删除成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30007` 用户不存在；`30014` 超级管理员不可移除；`30056` 成员由外部身份源管理。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.DeleteUsersResponse> DeleteUsersAsync(

            global::Trae.Admin.DeleteUsersRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 删除成员<br/>
        /// 将指定成员从企业中删除。请求参数通过 JSON 请求体传递（DELETE 携带请求体）。<br/>
        /// 所需权限：`users:delete`。<br/>
        /// 注意事项：<br/>
        /// - `user_ids` 与 `emails` 只需提供其中一个，各最多 100 个。`user_ids` 优先级高于 `emails`，同时传入时 `emails` 会被忽略。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均删除成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30007` 用户不存在；`30014` 超级管理员不可移除；`30056` 成员由外部身份源管理。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.DeleteUsersResponse>> DeleteUsersAsResponseAsync(

            global::Trae.Admin.DeleteUsersRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 删除成员<br/>
        /// 将指定成员从企业中删除。请求参数通过 JSON 请求体传递（DELETE 携带请求体）。<br/>
        /// 所需权限：`users:delete`。<br/>
        /// 注意事项：<br/>
        /// - `user_ids` 与 `emails` 只需提供其中一个，各最多 100 个。`user_ids` 优先级高于 `emails`，同时传入时 `emails` 会被忽略。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均删除成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30007` 用户不存在；`30014` 超级管理员不可移除；`30056` 成员由外部身份源管理。
        /// </summary>
        /// <param name="userIds">
        /// 条件必填（与 `emails` 二选一）。待删除成员的 ID，最多 100 个。
        /// </param>
        /// <param name="emails">
        /// 条件必填（与 `user_ids` 二选一）。待删除成员的邮箱，最多 100 个。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.DeleteUsersResponse> DeleteUsersAsync(
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? emails = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}