#nullable enable

namespace Trae.Admin
{
    public partial interface IUsersClient
    {
        /// <summary>
        /// 添加成员<br/>
        /// 添加一个或多个企业成员。可仅将成员信息添加至企业并保持未激活状态（`added`），也可在添加的同时直接激活（`active`）。<br/>
        /// 本接口**不会**发送邀请邮件；如需邮件邀请，使用「邀请成员」接口（`POST /openapi/v1/users/invite`）。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多添加 100 个成员。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均添加成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 邮箱在同一企业内唯一。若邮箱已属于本企业当前成员（包括 `active`、`added`、`pending` 等状态），或属于其他企业的活跃成员，该项失败（如 `30001` 邮箱已存在）。<br/>
        /// - 曾被移除（`removed`）的成员可通过本接口重新加入：系统复用原 `user_id`，按 `activate_member` 恢复为 `added` 或 `active`，并更新名称、角色和直属部门。<br/>
        /// - 邮箱对应的成员账号已注销时不会自动恢复，该项返回「用户不存在」（`30007`）。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30001` 邮箱已存在；`30003` 可用席位不足；`30007` 用户不存在；`30019` 密码格式不合法；<br/>
        /// `30056` 成员由外部身份源管理；`30069` 全端账号配额不足；`30070` Work 专属账号配额不足；`30100` 部门不存在。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AddUsersResponse> AddUsersAsync(

            global::Trae.Admin.AddUsersRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 添加成员<br/>
        /// 添加一个或多个企业成员。可仅将成员信息添加至企业并保持未激活状态（`added`），也可在添加的同时直接激活（`active`）。<br/>
        /// 本接口**不会**发送邀请邮件；如需邮件邀请，使用「邀请成员」接口（`POST /openapi/v1/users/invite`）。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多添加 100 个成员。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均添加成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 邮箱在同一企业内唯一。若邮箱已属于本企业当前成员（包括 `active`、`added`、`pending` 等状态），或属于其他企业的活跃成员，该项失败（如 `30001` 邮箱已存在）。<br/>
        /// - 曾被移除（`removed`）的成员可通过本接口重新加入：系统复用原 `user_id`，按 `activate_member` 恢复为 `added` 或 `active`，并更新名称、角色和直属部门。<br/>
        /// - 邮箱对应的成员账号已注销时不会自动恢复，该项返回「用户不存在」（`30007`）。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30001` 邮箱已存在；`30003` 可用席位不足；`30007` 用户不存在；`30019` 密码格式不合法；<br/>
        /// `30056` 成员由外部身份源管理；`30069` 全端账号配额不足；`30070` Work 专属账号配额不足；`30100` 部门不存在。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.AddUsersResponse>> AddUsersAsResponseAsync(

            global::Trae.Admin.AddUsersRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 添加成员<br/>
        /// 添加一个或多个企业成员。可仅将成员信息添加至企业并保持未激活状态（`added`），也可在添加的同时直接激活（`active`）。<br/>
        /// 本接口**不会**发送邀请邮件；如需邮件邀请，使用「邀请成员」接口（`POST /openapi/v1/users/invite`）。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多添加 100 个成员。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均添加成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 邮箱在同一企业内唯一。若邮箱已属于本企业当前成员（包括 `active`、`added`、`pending` 等状态），或属于其他企业的活跃成员，该项失败（如 `30001` 邮箱已存在）。<br/>
        /// - 曾被移除（`removed`）的成员可通过本接口重新加入：系统复用原 `user_id`，按 `activate_member` 恢复为 `added` 或 `active`，并更新名称、角色和直属部门。<br/>
        /// - 邮箱对应的成员账号已注销时不会自动恢复，该项返回「用户不存在」（`30007`）。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30001` 邮箱已存在；`30003` 可用席位不足；`30007` 用户不存在；`30019` 密码格式不合法；<br/>
        /// `30056` 成员由外部身份源管理；`30069` 全端账号配额不足；`30070` Work 专属账号配额不足；`30100` 部门不存在。
        /// </summary>
        /// <param name="users">
        /// 待添加成员，1 至 100 个。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AddUsersResponse> AddUsersAsync(
            global::System.Collections.Generic.IList<global::Trae.Admin.AddUsersItem> users,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}