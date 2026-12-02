#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface ISkillsClient
    {
        /// <summary>
        /// 查询技能列表（内置 + 自建）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 按 source 返回企业技能列表。source 为必填（builtin / custom）；"全部"由调用方分两次请求。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="source">
        /// Example: custom
        /// </param>
        /// <param name="keyword"></param>
        /// <param name="categoryId"></param>
        /// <param name="publishStatus"></param>
        /// <param name="pageNum">
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// Example: 20
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListSkillsResponse2>> ListSkillsAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.ListSkillsSource source,
            string? keyword = default,
            long? categoryId = default,
            global::WorkBuddy.Admin.ListSkillsPublishStatus? publishStatus = default,
            int? pageNum = default,
            int? pageSize = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询技能列表（内置 + 自建）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 按 source 返回企业技能列表。source 为必填（builtin / custom）；"全部"由调用方分两次请求。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="source">
        /// Example: custom
        /// </param>
        /// <param name="keyword"></param>
        /// <param name="categoryId"></param>
        /// <param name="publishStatus"></param>
        /// <param name="pageNum">
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// Example: 20
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListSkillsResponse2>>> ListSkillsAsResponseAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.ListSkillsSource source,
            string? keyword = default,
            long? categoryId = default,
            global::WorkBuddy.Admin.ListSkillsPublishStatus? publishStatus = default,
            int? pageNum = default,
            int? pageSize = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}