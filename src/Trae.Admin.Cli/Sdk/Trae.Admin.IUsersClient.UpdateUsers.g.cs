#nullable enable

namespace Trae.Admin
{
    public partial interface IUsersClient
    {
        /// <summary>
        /// 更新成员信息<br/>
        /// 批量更新成员的名称、角色或直属部门。适用于成员资料维护、角色调整等场景。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多更新 20 个成员的信息。每项需至少提供一个定位参数（`user_id`/`email`）和一个待更新参数（`user_name`/`role`/`department_ids`）。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均更新成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 同一成员在同一个请求中被重复传入时，第一项会被处理，后续项会失败。<br/>
        /// - 已移除或已注销的成员不能通过本接口更新。<br/>
        /// - 超级管理员的角色不能通过本接口修改，其名称和直属部门仍可更新。<br/>
        /// - 邮箱不属于当前企业时按未找到处理，接口不会返回该邮箱所属的其他企业信息。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30007` 用户不存在；`30056` 成员由外部身份源管理；`30100` 部门不存在；<br/>
        /// `30114` 同时传入的 `user_id` 与 `email` 不属于同一成员，或 `email` 已发生变化。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.UpdateUsersResponse> UpdateUsersAsync(

            global::Trae.Admin.UpdateUsersRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新成员信息<br/>
        /// 批量更新成员的名称、角色或直属部门。适用于成员资料维护、角色调整等场景。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多更新 20 个成员的信息。每项需至少提供一个定位参数（`user_id`/`email`）和一个待更新参数（`user_name`/`role`/`department_ids`）。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均更新成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 同一成员在同一个请求中被重复传入时，第一项会被处理，后续项会失败。<br/>
        /// - 已移除或已注销的成员不能通过本接口更新。<br/>
        /// - 超级管理员的角色不能通过本接口修改，其名称和直属部门仍可更新。<br/>
        /// - 邮箱不属于当前企业时按未找到处理，接口不会返回该邮箱所属的其他企业信息。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30007` 用户不存在；`30056` 成员由外部身份源管理；`30100` 部门不存在；<br/>
        /// `30114` 同时传入的 `user_id` 与 `email` 不属于同一成员，或 `email` 已发生变化。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.UpdateUsersResponse>> UpdateUsersAsResponseAsync(

            global::Trae.Admin.UpdateUsersRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新成员信息<br/>
        /// 批量更新成员的名称、角色或直属部门。适用于成员资料维护、角色调整等场景。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多更新 20 个成员的信息。每项需至少提供一个定位参数（`user_id`/`email`）和一个待更新参数（`user_name`/`role`/`department_ids`）。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均更新成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 同一成员在同一个请求中被重复传入时，第一项会被处理，后续项会失败。<br/>
        /// - 已移除或已注销的成员不能通过本接口更新。<br/>
        /// - 超级管理员的角色不能通过本接口修改，其名称和直属部门仍可更新。<br/>
        /// - 邮箱不属于当前企业时按未找到处理，接口不会返回该邮箱所属的其他企业信息。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30007` 用户不存在；`30056` 成员由外部身份源管理；`30100` 部门不存在；<br/>
        /// `30114` 同时传入的 `user_id` 与 `email` 不属于同一成员，或 `email` 已发生变化。
        /// </summary>
        /// <param name="users">
        /// 待更新成员的列表，1 至 20 个。每项需至少提供一个定位参数和一个待更新参数。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.UpdateUsersResponse> UpdateUsersAsync(
            global::System.Collections.Generic.IList<global::Trae.Admin.UpdateUsersItem> users,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}