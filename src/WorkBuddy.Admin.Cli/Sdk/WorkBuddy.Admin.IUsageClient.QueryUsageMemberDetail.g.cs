#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 用量明细查询<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 按事件逐条查询企业成员的用量明细，每条记录包含成员、模型、客户端、消耗 credit、使用时间等信息。<br/>
        /// 分页支持两种模式，由请求体 `version` 字段切换，二者不可混用：<br/>
        /// - **兼容模式（默认）**：不传 `version` 或传 `0`/`1`，用 `pageNum`/`pageSize` 按页码翻页。<br/>
        /// - **游标模式**：传 `version=2`，用 `pageToken`/`nextPageToken` 游标翻页拉取全量明细——首页 `pageToken` 留空，之后传上一页返回的 `nextPageToken`，为空即表示已拉完。该模式支持 `principalTypes` 过滤，但 `totalCount` 仅为当前页条数；`startTime` 不早于 90 天前，单次查询跨度不超过 31 天（覆盖更长区间请分段查询）。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2>> QueryUsageMemberDetailAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryUsageMemberDetailRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 用量明细查询<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 按事件逐条查询企业成员的用量明细，每条记录包含成员、模型、客户端、消耗 credit、使用时间等信息。<br/>
        /// 分页支持两种模式，由请求体 `version` 字段切换，二者不可混用：<br/>
        /// - **兼容模式（默认）**：不传 `version` 或传 `0`/`1`，用 `pageNum`/`pageSize` 按页码翻页。<br/>
        /// - **游标模式**：传 `version=2`，用 `pageToken`/`nextPageToken` 游标翻页拉取全量明细——首页 `pageToken` 留空，之后传上一页返回的 `nextPageToken`，为空即表示已拉完。该模式支持 `principalTypes` 过滤，但 `totalCount` 仅为当前页条数；`startTime` 不早于 90 天前，单次查询跨度不超过 31 天（覆盖更长区间请分段查询）。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2>>> QueryUsageMemberDetailAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryUsageMemberDetailRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 用量明细查询<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 按事件逐条查询企业成员的用量明细，每条记录包含成员、模型、客户端、消耗 credit、使用时间等信息。<br/>
        /// 分页支持两种模式，由请求体 `version` 字段切换，二者不可混用：<br/>
        /// - **兼容模式（默认）**：不传 `version` 或传 `0`/`1`，用 `pageNum`/`pageSize` 按页码翻页。<br/>
        /// - **游标模式**：传 `version=2`，用 `pageToken`/`nextPageToken` 游标翻页拉取全量明细——首页 `pageToken` 留空，之后传上一页返回的 `nextPageToken`，为空即表示已拉完。该模式支持 `principalTypes` 过滤，但 `totalCount` 仅为当前页条数；`startTime` 不早于 90 天前，单次查询跨度不超过 31 天（覆盖更长区间请分段查询）。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="timeRange">
        /// 查询时间范围（必填）。支持 RFC3339 / DateTime / DateOnly 三种格式。version=2 时：startTime 不可早于今天往前 90 天，且 startTime~endTime 跨度不超过 31 个日历日。
        /// </param>
        /// <param name="departmentIds">
        /// Example: [dept-001]
        /// </param>
        /// <param name="userIds">
        /// Example: [8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c]
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="eventTypes">
        /// Example: [chat.completion, inline.completion]
        /// </param>
        /// <param name="principalTypes">
        /// 仅旧分页模式 version=0/1 支持；version=2 不支持，传入会返回 400<br/>
        /// Example: [user]
        /// </param>
        /// <param name="pageNum">
        /// 【V1 专用】页码，从 1 开始；version=2 时忽略<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小，最大 1000，超出返回 400（BATCH_SIZE_EXCEEDED）；V1/V2 均生效<br/>
        /// Default Value: 100<br/>
        /// Example: 100
        /// </param>
        /// <param name="groupId">
        /// 按用户组过滤（可选）<br/>
        /// Example: g-7f6a8b
        /// </param>
        /// <param name="version">
        /// 分页模式：0/1=兼容模式（pageNum/pageSize 翻页）；2=游标模式（pageToken/nextPageToken 翻页，可拉全量）<br/>
        /// Default Value: 0<br/>
        /// Example: 2
        /// </param>
        /// <param name="pageToken">
        /// 【V2 专用】游标。首页留空；后续请求填上一页响应返回的 nextPageToken
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryUsageMemberDetailResponse2>> QueryUsageMemberDetailAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.QueryUsageMemberDetailRequestTimeRange timeRange,
            global::System.Collections.Generic.IList<string>? departmentIds = default,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? oneidAliasIds = default,
            global::System.Collections.Generic.IList<string>? eventTypes = default,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType>? principalTypes = default,
            int? pageNum = default,
            int? pageSize = default,
            string? groupId = default,
            int? version = default,
            string? pageToken = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}