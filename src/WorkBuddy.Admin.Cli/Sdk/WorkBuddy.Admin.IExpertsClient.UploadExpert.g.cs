#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IExpertsClient
    {
        /// <summary>
        /// 上传自建专家（multipart）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 创建自建专家，multipart/form-data。可选上传专家包 zip（不传则按草稿创建）。<br/>
        /// 服务端单步代收 zip 并强校验（md5/sha256/size）。<br/>
        /// publishStatus=published 时 name / displayName / categoryId / package 必填。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UploadExpertResponse2>> UploadExpertAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.UploadExpertRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 上传自建专家（multipart）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 创建自建专家，multipart/form-data。可选上传专家包 zip（不传则按草稿创建）。<br/>
        /// 服务端单步代收 zip 并强校验（md5/sha256/size）。<br/>
        /// publishStatus=published 时 name / displayName / categoryId / package 必填。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UploadExpertResponse2>>> UploadExpertAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.UploadExpertRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 上传自建专家（multipart）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 创建自建专家，multipart/form-data。可选上传专家包 zip（不传则按草稿创建）。<br/>
        /// 服务端单步代收 zip 并强校验（md5/sha256/size）。<br/>
        /// publishStatus=published 时 name / displayName / categoryId / package 必填。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="package">
        /// 专家包 zip（可选；publishStatus=published 时必填）
        /// </param>
        /// <param name="packagename">
        /// 专家包 zip（可选；publishStatus=published 时必填）
        /// </param>
        /// <param name="name">
        /// slug，max=64<br/>
        /// Example: java-architect
        /// </param>
        /// <param name="displayName">
        /// 企业内唯一展示名，max=30<br/>
        /// Example: Java 架构师
        /// </param>
        /// <param name="displayNameEn">
        /// max=60
        /// </param>
        /// <param name="professionZh">
        /// 中文职业<br/>
        /// Example: 架构师
        /// </param>
        /// <param name="professionEn">
        /// 英文职业<br/>
        /// Example: Architect
        /// </param>
        /// <param name="agentName">
        /// Example: java-arch-agent
        /// </param>
        /// <param name="descriptionZh">
        /// max=500
        /// </param>
        /// <param name="descriptionEn">
        /// max=1000
        /// </param>
        /// <param name="icon">
        /// Example: letter:auto
        /// </param>
        /// <param name="version">
        /// Example: 1.0.0
        /// </param>
        /// <param name="publishStatus">
        /// 缺省 published<br/>
        /// Example: draft
        /// </param>
        /// <param name="categoryId">
        /// draft 可空；published 必填<br/>
        /// Example: 10
        /// </param>
        /// <param name="expectedMd5"></param>
        /// <param name="expectedSha256"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UploadExpertResponse2>> UploadExpertAsync(
            string enterpriseId,
            string name,
            string displayName,
            byte[]? package = default,
            string? packagename = default,
            string? displayNameEn = default,
            string? professionZh = default,
            string? professionEn = default,
            string? agentName = default,
            string? descriptionZh = default,
            string? descriptionEn = default,
            string? icon = default,
            string? version = default,
            global::WorkBuddy.Admin.UploadExpertRequestPublishStatus? publishStatus = default,
            long? categoryId = default,
            string? expectedMd5 = default,
            string? expectedSha256 = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}