#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 批量查询成员限量配置<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 批量查询成员的限量配置（不含用量数据），性能优于 members/query 接口。<br/>
        /// 支持 userIds（UUID）与 userNames 两种标识，至少提供一个。<br/>
        /// userNames 单次最多 100 个。响应中包含最近操作人及操作时间（未调整过限量时为空）。<br/>
        /// **⚠️ 强烈推荐使用 userIds（UUID）**：若用户名中包含特殊符号、空格、中英文混排、<br/>
        /// 全半角差异、Emoji 等字符时可能无法匹配到用户，被归入 invalidUserNames。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberLimitsResponse2>> QueryUsageMemberLimitsAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryUsageMemberLimitsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量查询成员限量配置<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 批量查询成员的限量配置（不含用量数据），性能优于 members/query 接口。<br/>
        /// 支持 userIds（UUID）与 userNames 两种标识，至少提供一个。<br/>
        /// userNames 单次最多 100 个。响应中包含最近操作人及操作时间（未调整过限量时为空）。<br/>
        /// **⚠️ 强烈推荐使用 userIds（UUID）**：若用户名中包含特殊符号、空格、中英文混排、<br/>
        /// 全半角差异、Emoji 等字符时可能无法匹配到用户，被归入 invalidUserNames。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberLimitsResponse2>>> QueryUsageMemberLimitsAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryUsageMemberLimitsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量查询成员限量配置<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 批量查询成员的限量配置（不含用量数据），性能优于 members/query 接口。<br/>
        /// 支持 userIds（UUID）与 userNames 两种标识，至少提供一个。<br/>
        /// userNames 单次最多 100 个。响应中包含最近操作人及操作时间（未调整过限量时为空）。<br/>
        /// **⚠️ 强烈推荐使用 userIds（UUID）**：若用户名中包含特殊符号、空格、中英文混排、<br/>
        /// 全半角差异、Emoji 等字符时可能无法匹配到用户，被归入 invalidUserNames。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="userIds">
        /// 用户 UUID 列表（推荐使用，与 userNames 至少提供一个）<br/>
        /// Example: [9f6fa994-1a55-46bc-8e81-1f0d9b687693]
        /// </param>
        /// <param name="userNames">
        /// 用户名列表（与 userIds 至少提供一个），单次最多 100 个。 ⚠️ 含特殊符号、空格、中英文混排、全半角差异、Emoji 等字符时可能无法匹配， 优先推荐使用 userIds。<br/>
        /// Example: [user001, user002]
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="pageNum">
        /// 页码，从 1 开始，默认 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小，默认 20，最大 500<br/>
        /// Example: 20
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberLimitsResponse2>> QueryUsageMemberLimitsAsync(
            string enterpriseId,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? userNames = default,
            global::System.Collections.Generic.IList<string>? oneidAliasIds = default,
            int? pageNum = default,
            int? pageSize = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}