#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 更新成员名称<br/>
        /// 更新组织成员的当前显示名称。<br/>
        /// 业务限制：<br/>
        /// - 仅支持修改该组织中未移除的成员；已停用成员仍可修改名称。<br/>
        /// - 名称允许重复。提交与当前名称相同的值仍返回 `200 OK`。<br/>
        /// - 仅修改关联账号的显示名称，不修改头像、邮箱、登录方式、角色或席位。<br/>
        /// - 启用名称内容审核时，明确违反内容策略的名称会被拒绝。<br/>
        /// 错误码：<br/>
        /// - 400 `BadRequest`：请求体格式错误、包含未知字段、请求体超过 16 KiB、ID 无效、名称不符合要求或名称内容违反策略<br/>
        /// - 401 `Unauthorized`：凭证缺失、无效、已撤销或已过期<br/>
        /// - 403 `Forbidden`：路径组织与 API Key 所属组织不一致，或凭证类型不支持<br/>
        /// - 404 `NotFound`：成员不存在、已移除或不属于该组织<br/>
        /// - 500 `InternalError`：服务内部错误
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.UpdateMemberProfileResponse> UpdateMemberProfileAsync(
            string organizationId,
            string memberId,

            global::Qoder.Admin.UpdateMemberProfileRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新成员名称<br/>
        /// 更新组织成员的当前显示名称。<br/>
        /// 业务限制：<br/>
        /// - 仅支持修改该组织中未移除的成员；已停用成员仍可修改名称。<br/>
        /// - 名称允许重复。提交与当前名称相同的值仍返回 `200 OK`。<br/>
        /// - 仅修改关联账号的显示名称，不修改头像、邮箱、登录方式、角色或席位。<br/>
        /// - 启用名称内容审核时，明确违反内容策略的名称会被拒绝。<br/>
        /// 错误码：<br/>
        /// - 400 `BadRequest`：请求体格式错误、包含未知字段、请求体超过 16 KiB、ID 无效、名称不符合要求或名称内容违反策略<br/>
        /// - 401 `Unauthorized`：凭证缺失、无效、已撤销或已过期<br/>
        /// - 403 `Forbidden`：路径组织与 API Key 所属组织不一致，或凭证类型不支持<br/>
        /// - 404 `NotFound`：成员不存在、已移除或不属于该组织<br/>
        /// - 500 `InternalError`：服务内部错误
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.UpdateMemberProfileResponse>> UpdateMemberProfileAsResponseAsync(
            string organizationId,
            string memberId,

            global::Qoder.Admin.UpdateMemberProfileRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新成员名称<br/>
        /// 更新组织成员的当前显示名称。<br/>
        /// 业务限制：<br/>
        /// - 仅支持修改该组织中未移除的成员；已停用成员仍可修改名称。<br/>
        /// - 名称允许重复。提交与当前名称相同的值仍返回 `200 OK`。<br/>
        /// - 仅修改关联账号的显示名称，不修改头像、邮箱、登录方式、角色或席位。<br/>
        /// - 启用名称内容审核时，明确违反内容策略的名称会被拒绝。<br/>
        /// 错误码：<br/>
        /// - 400 `BadRequest`：请求体格式错误、包含未知字段、请求体超过 16 KiB、ID 无效、名称不符合要求或名称内容违反策略<br/>
        /// - 401 `Unauthorized`：凭证缺失、无效、已撤销或已过期<br/>
        /// - 403 `Forbidden`：路径组织与 API Key 所属组织不一致，或凭证类型不支持<br/>
        /// - 404 `NotFound`：成员不存在、已移除或不属于该组织<br/>
        /// - 500 `InternalError`：服务内部错误
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberId"></param>
        /// <param name="name">
        /// 新显示名称，最多 100 个字符。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.UpdateMemberProfileResponse> UpdateMemberProfileAsync(
            string organizationId,
            string memberId,
            string name,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}