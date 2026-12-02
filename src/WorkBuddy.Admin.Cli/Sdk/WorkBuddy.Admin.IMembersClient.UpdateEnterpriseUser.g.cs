#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 修改企业用户信息<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// &gt; ⚠️ **席位/权限已开始或已完成迁至 OneID 的企业，本接口返回 HTTP 403（业务码 10108），请改用 OneID 修改成员资料。**<br/>
        /// &gt; 无法确认升级状态时返回 HTTP 503（业务码 10109）。<br/>
        /// &gt;<br/>
        /// &gt; 参考文档：https://identity.tencent.com/docs/openapi/api-guide/overview/
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="userId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.UpdateEnterpriseUserResponse> UpdateEnterpriseUserAsync(
            string enterpriseId,
            string userId,

            global::WorkBuddy.Admin.UpdateEnterpriseUserRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 修改企业用户信息<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// &gt; ⚠️ **席位/权限已开始或已完成迁至 OneID 的企业，本接口返回 HTTP 403（业务码 10108），请改用 OneID 修改成员资料。**<br/>
        /// &gt; 无法确认升级状态时返回 HTTP 503（业务码 10109）。<br/>
        /// &gt;<br/>
        /// &gt; 参考文档：https://identity.tencent.com/docs/openapi/api-guide/overview/
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="userId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.UpdateEnterpriseUserResponse>> UpdateEnterpriseUserAsResponseAsync(
            string enterpriseId,
            string userId,

            global::WorkBuddy.Admin.UpdateEnterpriseUserRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 修改企业用户信息<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// &gt; ⚠️ **席位/权限已开始或已完成迁至 OneID 的企业，本接口返回 HTTP 403（业务码 10108），请改用 OneID 修改成员资料。**<br/>
        /// &gt; 无法确认升级状态时返回 HTTP 503（业务码 10109）。<br/>
        /// &gt;<br/>
        /// &gt; 参考文档：https://identity.tencent.com/docs/openapi/api-guide/overview/
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="userId">
        /// Example: 1234567890
        /// </param>
        /// <param name="userEnterpriseName">
        /// 企业内用户名称<br/>
        /// Example: 张三
        /// </param>
        /// <param name="phone">
        /// 手机号，必须+86开头<br/>
        /// Example: +86138001380xxx
        /// </param>
        /// <param name="email">
        /// 邮箱<br/>
        /// Example: &lt;EMAIL&gt;
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.UpdateEnterpriseUserResponse> UpdateEnterpriseUserAsync(
            string enterpriseId,
            string userId,
            string? userEnterpriseName = default,
            string? phone = default,
            string? email = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}