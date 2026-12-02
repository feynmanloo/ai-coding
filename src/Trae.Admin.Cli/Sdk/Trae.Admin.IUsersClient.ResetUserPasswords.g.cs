#nullable enable

namespace Trae.Admin
{
    public partial interface IUsersClient
    {
        /// <summary>
        /// 重置成员的账号密码<br/>
        /// 批量重置企业成员的账号密码。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多重置 100 个成员的账号密码。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员的密码均重置成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 仅支持重置由 TRAE 企业账号体系管理的成员密码。超级管理员、非当前企业的成员、已注销成员、外部身份源（包括火山引擎云身份中心）托管的成员不会被修改。<br/>
        /// - 同一成员在同一个请求中被重复传入时，第一项会被处理，后续项会失败。<br/>
        /// - 密码重置成功后，相关成员已有的登录 Session 和 Refresh Token 将被清理，成员需使用新密码重新登录。<br/>
        /// 相关错误码：`30007` 用户不存在；`30019` 密码格式不合法；`30056` 成员由外部身份源管理；<br/>
        /// `30114` 同时传入的 `user_id` 与 `email` 不属于同一成员。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.ResetUserPasswordsResponse> ResetUserPasswordsAsync(

            global::Trae.Admin.ResetUserPasswordsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 重置成员的账号密码<br/>
        /// 批量重置企业成员的账号密码。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多重置 100 个成员的账号密码。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员的密码均重置成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 仅支持重置由 TRAE 企业账号体系管理的成员密码。超级管理员、非当前企业的成员、已注销成员、外部身份源（包括火山引擎云身份中心）托管的成员不会被修改。<br/>
        /// - 同一成员在同一个请求中被重复传入时，第一项会被处理，后续项会失败。<br/>
        /// - 密码重置成功后，相关成员已有的登录 Session 和 Refresh Token 将被清理，成员需使用新密码重新登录。<br/>
        /// 相关错误码：`30007` 用户不存在；`30019` 密码格式不合法；`30056` 成员由外部身份源管理；<br/>
        /// `30114` 同时传入的 `user_id` 与 `email` 不属于同一成员。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.ResetUserPasswordsResponse>> ResetUserPasswordsAsResponseAsync(

            global::Trae.Admin.ResetUserPasswordsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 重置成员的账号密码<br/>
        /// 批量重置企业成员的账号密码。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多重置 100 个成员的账号密码。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员的密码均重置成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 仅支持重置由 TRAE 企业账号体系管理的成员密码。超级管理员、非当前企业的成员、已注销成员、外部身份源（包括火山引擎云身份中心）托管的成员不会被修改。<br/>
        /// - 同一成员在同一个请求中被重复传入时，第一项会被处理，后续项会失败。<br/>
        /// - 密码重置成功后，相关成员已有的登录 Session 和 Refresh Token 将被清理，成员需使用新密码重新登录。<br/>
        /// 相关错误码：`30007` 用户不存在；`30019` 密码格式不合法；`30056` 成员由外部身份源管理；<br/>
        /// `30114` 同时传入的 `user_id` 与 `email` 不属于同一成员。
        /// </summary>
        /// <param name="users">
        /// 待重置账号密码的成员列表，1 至 100 个。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.ResetUserPasswordsResponse> ResetUserPasswordsAsync(
            global::System.Collections.Generic.IList<global::Trae.Admin.ResetUserPasswordsItem> users,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}