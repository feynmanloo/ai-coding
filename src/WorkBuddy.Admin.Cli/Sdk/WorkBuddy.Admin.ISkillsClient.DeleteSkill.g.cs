#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface ISkillsClient
    {
        /// <summary>
        /// 删除自建技能<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 仅自建（custom）。级联删除可见范围 / 策略项；若存在被引用的下发策略，返回需处理的孤儿策略。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="skillRef">
        /// Example: sk-123
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteSkillResponse2>> DeleteSkillAsync(
            string enterpriseId,
            string skillRef,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 删除自建技能<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.10.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.10.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.10.0 起支持 | 私有化域名 |<br/>
        /// 仅自建（custom）。级联删除可见范围 / 策略项；若存在被引用的下发策略，返回需处理的孤儿策略。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="skillRef">
        /// Example: sk-123
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.DeleteSkillResponse2>>> DeleteSkillAsResponseAsync(
            string enterpriseId,
            string skillRef,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}