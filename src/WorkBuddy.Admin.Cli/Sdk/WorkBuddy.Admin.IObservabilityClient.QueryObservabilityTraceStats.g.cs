#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// 查询对话统计卡片<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 查询时间窗内的对话统计数据（对话数、耗时分位、首 Token 耗时分位、<br/>
        /// 积分消耗），与管理后台「会话追踪」顶部统计卡片口径一致。每个指标含当前值与<br/>
        /// 环比（`momRate` 为 null 表示上一周期基数为 0 无法计算）。<br/>
        /// 入参约定同「查询对话 Trace 列表」（时间窗必填 Unix 秒、近 30 天内且单次跨度不超过 7 天；无分页）；<br/>
        /// 前置条件与屏蔽名单规则亦相同。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTraceStatsResponse2>> QueryObservabilityTraceStatsAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityTraceStatsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询对话统计卡片<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 查询时间窗内的对话统计数据（对话数、耗时分位、首 Token 耗时分位、<br/>
        /// 积分消耗），与管理后台「会话追踪」顶部统计卡片口径一致。每个指标含当前值与<br/>
        /// 环比（`momRate` 为 null 表示上一周期基数为 0 无法计算）。<br/>
        /// 入参约定同「查询对话 Trace 列表」（时间窗必填 Unix 秒、近 30 天内且单次跨度不超过 7 天；无分页）；<br/>
        /// 前置条件与屏蔽名单规则亦相同。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTraceStatsResponse2>>> QueryObservabilityTraceStatsAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityTraceStatsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询对话统计卡片<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 查询时间窗内的对话统计数据（对话数、耗时分位、首 Token 耗时分位、<br/>
        /// 积分消耗），与管理后台「会话追踪」顶部统计卡片口径一致。每个指标含当前值与<br/>
        /// 环比（`momRate` 为 null 表示上一周期基数为 0 无法计算）。<br/>
        /// 入参约定同「查询对话 Trace 列表」（时间窗必填 Unix 秒、近 30 天内且单次跨度不超过 7 天；无分页）；<br/>
        /// 前置条件与屏蔽名单规则亦相同。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="range"></param>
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
        /// <param name="traceId">
        /// Trace ID 精确匹配<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </param>
        /// <param name="sessionId">
        /// 会话 ID 精确匹配<br/>
        /// Example: conv-abc123
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTraceStatsResponse2>> QueryObservabilityTraceStatsAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.QueryObservabilityTraceStatsRequestRange range,
            string? productScene = default,
            string? agentScene = default,
            string? taskScene = default,
            string? userId = default,
            string? oneidAliasId = default,
            string? traceId = default,
            string? sessionId = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}