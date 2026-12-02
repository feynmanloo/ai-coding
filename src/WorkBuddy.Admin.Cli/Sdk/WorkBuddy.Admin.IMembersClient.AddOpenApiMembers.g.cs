#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 批量添加企业成员<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | 不支持（通过 IdP / SSO 同步管理） | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// &gt; ⚠️ **席位/权限已开始或已完成迁至 OneID 的企业，本接口返回 HTTP 403（业务码 10108），请改用 OneID 进行成员管理。**<br/>
        /// &gt; 无法确认升级状态时返回 HTTP 503（业务码 10109）。<br/>
        /// &gt;<br/>
        /// &gt; 参考文档：https://identity.tencent.com/docs/openapi/api-guide/overview/<br/>
        /// 批量添加企业成员。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.AddOpenApiMembersResponse2>> AddOpenApiMembersAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.AddOpenApiMembersRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量添加企业成员<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | 不支持（通过 IdP / SSO 同步管理） | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// &gt; ⚠️ **席位/权限已开始或已完成迁至 OneID 的企业，本接口返回 HTTP 403（业务码 10108），请改用 OneID 进行成员管理。**<br/>
        /// &gt; 无法确认升级状态时返回 HTTP 503（业务码 10109）。<br/>
        /// &gt;<br/>
        /// &gt; 参考文档：https://identity.tencent.com/docs/openapi/api-guide/overview/<br/>
        /// 批量添加企业成员。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.AddOpenApiMembersResponse2>>> AddOpenApiMembersAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.AddOpenApiMembersRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量添加企业成员<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | 不支持（通过 IdP / SSO 同步管理） | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// &gt; ⚠️ **席位/权限已开始或已完成迁至 OneID 的企业，本接口返回 HTTP 403（业务码 10108），请改用 OneID 进行成员管理。**<br/>
        /// &gt; 无法确认升级状态时返回 HTTP 503（业务码 10109）。<br/>
        /// &gt;<br/>
        /// &gt; 参考文档：https://identity.tencent.com/docs/openapi/api-guide/overview/<br/>
        /// 批量添加企业成员。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="members"></param>
        /// <param name="grantLicense">
        /// Default Value: false<br/>
        /// Example: true
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.AddOpenApiMembersResponse2>> AddOpenApiMembersAsync(
            string enterpriseId,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.AddOpenApiMembersRequestMember> members,
            bool? grantLicense = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}