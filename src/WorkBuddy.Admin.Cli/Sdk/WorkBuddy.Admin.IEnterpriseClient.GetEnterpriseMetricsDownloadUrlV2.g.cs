#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IEnterpriseClient
    {
        /// <summary>
        /// 获取企业指标信息下载地址v2（新面板）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="queries">
        /// Example: ActiveUserNum,CompletionActiveUserNum,ChatActiveUserNum,ChatNum,ChatSlashNum,ChatAgentNum,ChatKnowledgeBaseNum,ChatAcceptCodesNum,CompletionNum,CompletionAcceptNum,CompletionAcceptRate,CompletionLineNum,CompletionAcceptLineNum,LineIncreaseNum,CompletionAcceptLineRate,CompletionGenerateLineRate,CompletionCharacterNum,CompletionAcceptCharacterNum,CharacterIncreaseNum,CompletionAcceptCharacterRate,CompletionGenerateCharacterRate
        /// </param>
        /// <param name="rangeStart">
        /// Example: 2025-03-20 00:00:00
        /// </param>
        /// <param name="rangeEnd">
        /// Example: 2025-03-20 00:00:00
        /// </param>
        /// <param name="rangeStep">
        /// Example: 86400
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV2Response2>> GetEnterpriseMetricsDownloadUrlV2Async(
            string enterpriseId,
            string queries,
            string rangeStart,
            string rangeEnd,
            int rangeStep,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取企业指标信息下载地址v2（新面板）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="queries">
        /// Example: ActiveUserNum,CompletionActiveUserNum,ChatActiveUserNum,ChatNum,ChatSlashNum,ChatAgentNum,ChatKnowledgeBaseNum,ChatAcceptCodesNum,CompletionNum,CompletionAcceptNum,CompletionAcceptRate,CompletionLineNum,CompletionAcceptLineNum,LineIncreaseNum,CompletionAcceptLineRate,CompletionGenerateLineRate,CompletionCharacterNum,CompletionAcceptCharacterNum,CharacterIncreaseNum,CompletionAcceptCharacterRate,CompletionGenerateCharacterRate
        /// </param>
        /// <param name="rangeStart">
        /// Example: 2025-03-20 00:00:00
        /// </param>
        /// <param name="rangeEnd">
        /// Example: 2025-03-20 00:00:00
        /// </param>
        /// <param name="rangeStep">
        /// Example: 86400
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetEnterpriseMetricsDownloadUrlV2Response2>>> GetEnterpriseMetricsDownloadUrlV2AsResponseAsync(
            string enterpriseId,
            string queries,
            string rangeStart,
            string rangeEnd,
            int rangeStep,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}