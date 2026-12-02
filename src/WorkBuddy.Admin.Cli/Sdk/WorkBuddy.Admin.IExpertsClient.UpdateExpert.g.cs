#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IExpertsClient
    {
        /// <summary>
        /// 更新自建专家（multipart，可选新包）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 仅自建（custom）；patch 语义。带 package 文件则替换包。publishStatus 改为 published 时按发布必填集 finalize。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="expertRef">
        /// Example: ex-123
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateExpertResponse2>> UpdateExpertAsync(
            string enterpriseId,
            string expertRef,

            global::WorkBuddy.Admin.UpdateExpertRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新自建专家（multipart，可选新包）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 仅自建（custom）；patch 语义。带 package 文件则替换包。publishStatus 改为 published 时按发布必填集 finalize。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="expertRef">
        /// Example: ex-123
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateExpertResponse2>>> UpdateExpertAsResponseAsync(
            string enterpriseId,
            string expertRef,

            global::WorkBuddy.Admin.UpdateExpertRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新自建专家（multipart，可选新包）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 仅自建（custom）；patch 语义。带 package 文件则替换包。publishStatus 改为 published 时按发布必填集 finalize。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="expertRef">
        /// Example: ex-123
        /// </param>
        /// <param name="package">
        /// 新专家包 zip（可选）
        /// </param>
        /// <param name="packagename">
        /// 新专家包 zip（可选）
        /// </param>
        /// <param name="name"></param>
        /// <param name="displayName"></param>
        /// <param name="displayNameEn"></param>
        /// <param name="professionZh"></param>
        /// <param name="professionEn"></param>
        /// <param name="agentName"></param>
        /// <param name="descriptionZh"></param>
        /// <param name="descriptionEn"></param>
        /// <param name="icon"></param>
        /// <param name="version"></param>
        /// <param name="publishStatus"></param>
        /// <param name="status">
        /// 禁用时须同时传 disabledReason
        /// </param>
        /// <param name="disabledReason"></param>
        /// <param name="categoryId"></param>
        /// <param name="expectedMd5"></param>
        /// <param name="expectedSha256"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateExpertResponse2>> UpdateExpertAsync(
            string enterpriseId,
            string expertRef,
            byte[]? package = default,
            string? packagename = default,
            string? name = default,
            string? displayName = default,
            string? displayNameEn = default,
            string? professionZh = default,
            string? professionEn = default,
            string? agentName = default,
            string? descriptionZh = default,
            string? descriptionEn = default,
            string? icon = default,
            string? version = default,
            global::WorkBuddy.Admin.UpdateExpertRequestPublishStatus? publishStatus = default,
            global::WorkBuddy.Admin.UpdateExpertRequestStatus? status = default,
            string? disabledReason = default,
            long? categoryId = default,
            string? expectedMd5 = default,
            string? expectedSha256 = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}