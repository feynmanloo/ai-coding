#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// 查询会话列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 分页查询时间窗内的任务会话列表，与管理后台「会话追踪 → 会话」Tab 口径一致。<br/>
        /// 每条记录为一个会话（多轮对话聚合），含轮次、起止时间等。<br/>
        /// 入参约定同「查询对话 Trace 列表」（时间窗必填 Unix 秒、近 30 天内且单次跨度不超过 7 天；分页缺省<br/>
        /// 1 / 20，`pageSize` 上限 50），差异：会话列表翻页深度上限为 1000<br/>
        /// （`page*pageSize ≤ 1000`，对话 Trace 列表为 10000）。`sessionId` 为会话 ID 精确检索。<br/>
        /// 前置条件与屏蔽名单规则同「查询对话 Trace 列表」。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilitySessionsResponse2>> QueryObservabilitySessionsAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilitySessionsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询会话列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 分页查询时间窗内的任务会话列表，与管理后台「会话追踪 → 会话」Tab 口径一致。<br/>
        /// 每条记录为一个会话（多轮对话聚合），含轮次、起止时间等。<br/>
        /// 入参约定同「查询对话 Trace 列表」（时间窗必填 Unix 秒、近 30 天内且单次跨度不超过 7 天；分页缺省<br/>
        /// 1 / 20，`pageSize` 上限 50），差异：会话列表翻页深度上限为 1000<br/>
        /// （`page*pageSize ≤ 1000`，对话 Trace 列表为 10000）。`sessionId` 为会话 ID 精确检索。<br/>
        /// 前置条件与屏蔽名单规则同「查询对话 Trace 列表」。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilitySessionsResponse2>>> QueryObservabilitySessionsAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilitySessionsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询会话列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 分页查询时间窗内的任务会话列表，与管理后台「会话追踪 → 会话」Tab 口径一致。<br/>
        /// 每条记录为一个会话（多轮对话聚合），含轮次、起止时间等。<br/>
        /// 入参约定同「查询对话 Trace 列表」（时间窗必填 Unix 秒、近 30 天内且单次跨度不超过 7 天；分页缺省<br/>
        /// 1 / 20，`pageSize` 上限 50），差异：会话列表翻页深度上限为 1000<br/>
        /// （`page*pageSize ≤ 1000`，对话 Trace 列表为 10000）。`sessionId` 为会话 ID 精确检索。<br/>
        /// 前置条件与屏蔽名单规则同「查询对话 Trace 列表」。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="range"></param>
        /// <param name="page">
        /// 页码（从 1 开始）<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小，最大 50<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="productScene">
        /// 业务场景精确匹配<br/>
        /// Example: coding
        /// </param>
        /// <param name="agentScene">
        /// 应用名称精确匹配<br/>
        /// Example: workbuddy
        /// </param>
        /// <param name="taskScene">
        /// 任务场景精确匹配<br/>
        /// Example: chat
        /// </param>
        /// <param name="userId">
        /// 用户 ID 精确匹配<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </param>
        /// <param name="oneidAliasId">
        /// OneID alias ID（控制台「用户ID」）。与 userId 互斥。纯空白视为未传，不触发互斥。已不是本企业成员的也算未命中。命中后按 WorkBuddy userId 筛选，出参 userId 为 WB 用户 UUID。未命中返回空结果并带 invalidOneidAliasIds。企业未接入 OneID 返回业务码 10118。<br/>
        /// Example: 2e9ab64edad74b8caa31fa5272d7ab67
        /// </param>
        /// <param name="sessionId">
        /// 会话 ID 精确匹配<br/>
        /// Example: conv-abc123
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilitySessionsResponse2>> QueryObservabilitySessionsAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.QueryObservabilitySessionsRequestRange range,
            int? page = default,
            int? pageSize = default,
            string? productScene = default,
            string? agentScene = default,
            string? taskScene = default,
            string? userId = default,
            string? oneidAliasId = default,
            string? sessionId = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}