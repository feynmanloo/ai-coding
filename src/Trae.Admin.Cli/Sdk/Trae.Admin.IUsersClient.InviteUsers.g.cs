#nullable enable

namespace Trae.Admin
{
    public partial interface IUsersClient
    {
        /// <summary>
        /// 邀请成员<br/>
        /// 向一个或多个邮箱发送邀请邮件，受邀成员可以通过邮件加入企业并激活账号或席位。<br/>
        /// 若不希望发送邀请邮件，使用「添加成员」接口（`POST /openapi/v1/users/add`）。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多邀请 20 个成员。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均邀请成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 若邮箱已属于本企业当前成员，或属于其他企业的活跃成员，该项失败。<br/>
        /// - 若成员当前状态不允许再次发送邀请（例如状态为「邀请发送中」），该项失败（`30111`）。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30001` 邮箱已存在；`30003` 可用席位不足；`30056` 成员由外部身份源管理；`30069` 全端账号配额不足；<br/>
        /// `30070` Work 专属账号配额不足；`30100` 部门不存在；`30111` 成员当前状态不允许发送邀请。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.InviteUsersResponse> InviteUsersAsync(

            global::Trae.Admin.InviteUsersRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 邀请成员<br/>
        /// 向一个或多个邮箱发送邀请邮件，受邀成员可以通过邮件加入企业并激活账号或席位。<br/>
        /// 若不希望发送邀请邮件，使用「添加成员」接口（`POST /openapi/v1/users/add`）。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多邀请 20 个成员。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均邀请成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 若邮箱已属于本企业当前成员，或属于其他企业的活跃成员，该项失败。<br/>
        /// - 若成员当前状态不允许再次发送邀请（例如状态为「邀请发送中」），该项失败（`30111`）。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30001` 邮箱已存在；`30003` 可用席位不足；`30056` 成员由外部身份源管理；`30069` 全端账号配额不足；<br/>
        /// `30070` Work 专属账号配额不足；`30100` 部门不存在；`30111` 成员当前状态不允许发送邀请。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.InviteUsersResponse>> InviteUsersAsResponseAsync(

            global::Trae.Admin.InviteUsersRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 邀请成员<br/>
        /// 向一个或多个邮箱发送邀请邮件，受邀成员可以通过邮件加入企业并激活账号或席位。<br/>
        /// 若不希望发送邀请邮件，使用「添加成员」接口（`POST /openapi/v1/users/add`）。<br/>
        /// 所需权限：`users:write`。<br/>
        /// 注意事项：<br/>
        /// - 单次请求最多邀请 20 个成员。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，不代表每个成员均邀请成功，需根据 `data.failed_items` 判断逐项结果。<br/>
        /// - 若邮箱已属于本企业当前成员，或属于其他企业的活跃成员，该项失败。<br/>
        /// - 若成员当前状态不允许再次发送邀请（例如状态为「邀请发送中」），该项失败（`30111`）。<br/>
        /// - 企业成员由外部身份源（包括火山引擎云身份中心）统一管理时不支持本接口（`30056`）。<br/>
        /// 相关错误码：`30001` 邮箱已存在；`30003` 可用席位不足；`30056` 成员由外部身份源管理；`30069` 全端账号配额不足；<br/>
        /// `30070` Work 专属账号配额不足；`30100` 部门不存在；`30111` 成员当前状态不允许发送邀请。
        /// </summary>
        /// <param name="users">
        /// 待邀请成员列表，1 至 20 个。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.InviteUsersResponse> InviteUsersAsync(
            global::System.Collections.Generic.IList<global::Trae.Admin.InviteUsersItem> users,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}