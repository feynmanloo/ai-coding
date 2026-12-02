#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface ISkillsClient
    {
        /// <summary>
        /// 上传自建技能（multipart）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 创建自建技能，multipart/form-data。可选上传技能包 zip（不传则按草稿创建）。<br/>
        /// 服务端单步代收 zip：边读边算 md5/sha256/size，与 expectedMd5/expectedSha256（若传）<br/>
        /// 及大小上限比对，校验通过后落对象存储。<br/>
        /// publishStatus=published 时 name / displayName / categoryId / package 必填。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UploadSkillResponse2>> UploadSkillAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.UploadSkillRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 上传自建技能（multipart）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 创建自建技能，multipart/form-data。可选上传技能包 zip（不传则按草稿创建）。<br/>
        /// 服务端单步代收 zip：边读边算 md5/sha256/size，与 expectedMd5/expectedSha256（若传）<br/>
        /// 及大小上限比对，校验通过后落对象存储。<br/>
        /// publishStatus=published 时 name / displayName / categoryId / package 必填。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UploadSkillResponse2>>> UploadSkillAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.UploadSkillRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 上传自建技能（multipart）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 创建自建技能，multipart/form-data。可选上传技能包 zip（不传则按草稿创建）。<br/>
        /// 服务端单步代收 zip：边读边算 md5/sha256/size，与 expectedMd5/expectedSha256（若传）<br/>
        /// 及大小上限比对，校验通过后落对象存储。<br/>
        /// publishStatus=published 时 name / displayName / categoryId / package 必填。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="package">
        /// 技能包 zip（可选；不传 = 草稿创建。publishStatus=published 时必填）
        /// </param>
        /// <param name="packagename">
        /// 技能包 zip（可选；不传 = 草稿创建。publishStatus=published 时必填）
        /// </param>
        /// <param name="name">
        /// slug（ASCII kebab-case），max=64<br/>
        /// Example: frontend-design
        /// </param>
        /// <param name="displayName">
        /// 企业内唯一展示名，max=30<br/>
        /// Example: 前端设计
        /// </param>
        /// <param name="displayNameEn">
        /// max=60<br/>
        /// Example: Frontend Design
        /// </param>
        /// <param name="descriptionZh">
        /// max=500<br/>
        /// Example: 前端设计技能
        /// </param>
        /// <param name="descriptionEn">
        /// max=1000
        /// </param>
        /// <param name="icon">
        /// 缺省 letter:auto<br/>
        /// Example: letter:auto
        /// </param>
        /// <param name="version">
        /// 缺省 1.0.0<br/>
        /// Example: 1.0.0
        /// </param>
        /// <param name="publishStatus">
        /// 缺省 published<br/>
        /// Example: draft
        /// </param>
        /// <param name="categoryId">
        /// draft 可空；published 必填且属当前企业<br/>
        /// Example: 10
        /// </param>
        /// <param name="expectedMd5">
        /// 可选；传则与服务端实算 md5 比对，不符返回参数错误
        /// </param>
        /// <param name="expectedSha256">
        /// 可选；同上
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UploadSkillResponse2>> UploadSkillAsync(
            string enterpriseId,
            string name,
            string displayName,
            byte[]? package = default,
            string? packagename = default,
            string? displayNameEn = default,
            string? descriptionZh = default,
            string? descriptionEn = default,
            string? icon = default,
            string? version = default,
            global::WorkBuddy.Admin.UploadSkillRequestPublishStatus? publishStatus = default,
            long? categoryId = default,
            string? expectedMd5 = default,
            string? expectedSha256 = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}