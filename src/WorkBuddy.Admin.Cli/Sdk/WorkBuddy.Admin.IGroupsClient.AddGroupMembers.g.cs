#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IGroupsClient
    {
        /// <summary>
        /// 批量添加用户组成员/部门<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 批量添加用户组成员或部门。<br/>
        /// &gt; ⚠️ **席位/权限已开始或已完成迁至 OneID 的企业，本接口返回 HTTP 403（业务码 10108），请改用 OneID 管理用户组。**<br/>
        /// &gt; 无法确认升级状态时返回 HTTP 503（业务码 10109）。<br/>
        /// &gt; 参考：https://identity.tencent.com/docs/openapi/api-guide/overview/
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="groupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.AddGroupMembersResponse2>> AddGroupMembersAsync(
            string enterpriseId,
            string groupId,

            global::WorkBuddy.Admin.AddGroupMembersRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量添加用户组成员/部门<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 批量添加用户组成员或部门。<br/>
        /// &gt; ⚠️ **席位/权限已开始或已完成迁至 OneID 的企业，本接口返回 HTTP 403（业务码 10108），请改用 OneID 管理用户组。**<br/>
        /// &gt; 无法确认升级状态时返回 HTTP 503（业务码 10109）。<br/>
        /// &gt; 参考：https://identity.tencent.com/docs/openapi/api-guide/overview/
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="groupId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.AddGroupMembersResponse2>>> AddGroupMembersAsResponseAsync(
            string enterpriseId,
            string groupId,

            global::WorkBuddy.Admin.AddGroupMembersRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量添加用户组成员/部门<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 批量添加用户组成员或部门。<br/>
        /// &gt; ⚠️ **席位/权限已开始或已完成迁至 OneID 的企业，本接口返回 HTTP 403（业务码 10108），请改用 OneID 管理用户组。**<br/>
        /// &gt; 无法确认升级状态时返回 HTTP 503（业务码 10109）。<br/>
        /// &gt; 参考：https://identity.tencent.com/docs/openapi/api-guide/overview/
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="groupId"></param>
        /// <param name="userIds">
        /// Example: [8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c, 7b2e0d1a-8b4c-3d09-8e6a-0d0e1c2b3a4d]
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="orgNodeIds">
        /// Example: [org-001, org-002]
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.AddGroupMembersResponse2>> AddGroupMembersAsync(
            string enterpriseId,
            string groupId,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? oneidAliasIds = default,
            global::System.Collections.Generic.IList<string>? orgNodeIds = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}