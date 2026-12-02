#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 批量调整指定成员额度<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 批量调整指定成员的额度配置。支持 userIds 与 userNames 两种标识，至少提供一个。<br/>
        /// 无法匹配的用户名会被忽略（不影响有效用户）。若全部无法匹配则 affectedCount 为 0。<br/>
        /// **⚠️ 强烈推荐使用 userIds（UUID）**：若用户名中包含特殊符号、空格、中英文混排、<br/>
        /// 全半角差异、Emoji 等字符时可能无法匹配到用户，导致目标成员额度未被调整且调用方<br/>
        /// 无法感知。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateUsageMemberQuotaResponse2>> UpdateUsageMemberQuotaAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.UpdateUsageMemberQuotaRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量调整指定成员额度<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 批量调整指定成员的额度配置。支持 userIds 与 userNames 两种标识，至少提供一个。<br/>
        /// 无法匹配的用户名会被忽略（不影响有效用户）。若全部无法匹配则 affectedCount 为 0。<br/>
        /// **⚠️ 强烈推荐使用 userIds（UUID）**：若用户名中包含特殊符号、空格、中英文混排、<br/>
        /// 全半角差异、Emoji 等字符时可能无法匹配到用户，导致目标成员额度未被调整且调用方<br/>
        /// 无法感知。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateUsageMemberQuotaResponse2>>> UpdateUsageMemberQuotaAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.UpdateUsageMemberQuotaRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量调整指定成员额度<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 批量调整指定成员的额度配置。支持 userIds 与 userNames 两种标识，至少提供一个。<br/>
        /// 无法匹配的用户名会被忽略（不影响有效用户）。若全部无法匹配则 affectedCount 为 0。<br/>
        /// **⚠️ 强烈推荐使用 userIds（UUID）**：若用户名中包含特殊符号、空格、中英文混排、<br/>
        /// 全半角差异、Emoji 等字符时可能无法匹配到用户，导致目标成员额度未被调整且调用方<br/>
        /// 无法感知。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="userIds">
        /// 用户 UUID 列表（推荐使用，与 userNames 至少提供一个）<br/>
        /// Example: [9f6fa994-1a55-46bc-8e81-1f0d9b687693]
        /// </param>
        /// <param name="userNames">
        /// 用户名列表（与 userIds 至少提供一个），单次最多 20 个。 ⚠️ 含特殊符号、空格、中英文混排、全半角差异、Emoji 等字符时可能无法匹配， 导致目标成员额度未被调整且调用方无法感知，优先推荐使用 userIds。<br/>
        /// Example: [user002]
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="limitType">
        /// 限量类型：limited（有限量）、unlimited（不限量）<br/>
        /// Example: limited
        /// </param>
        /// <param name="newLimit">
        /// 新限量值（Credits），limitType=limited 时必填，取值范围 1 ~ 999999999（如需不限量请设置 limitType=unlimited）<br/>
        /// Example: 5000
        /// </param>
        /// <param name="cycleType">
        /// 周期类型，默认 MONTHLY（可不传）<br/>
        /// Example: MONTHLY
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateUsageMemberQuotaResponse2>> UpdateUsageMemberQuotaAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.UpdateUsageMemberQuotaRequestLimitType limitType,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? userNames = default,
            global::System.Collections.Generic.IList<string>? oneidAliasIds = default,
            long? newLimit = default,
            string? cycleType = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}