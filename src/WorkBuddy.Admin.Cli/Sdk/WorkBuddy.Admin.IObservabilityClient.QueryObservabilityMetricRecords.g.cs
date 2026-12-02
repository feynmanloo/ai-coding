#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// 查询指标聚合记录<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 查询指标的聚合记录，与管理后台「实时监控」分布 / TopN 卡片口径一致。两类用法：<br/>
        /// - **整窗聚合**（`groupBy` 缺省）：返回单条记录，含各指标当前值与昨日同比；<br/>
        /// - **TopN 分组聚合**（`groupBy` + `limit` + `orderBy`）：按分组维度聚合并排序，<br/>
        ///   典型两步用法的第一步（第二步用返回的分组值经时序接口 `filters` 的 `in` 过滤拉曲线）。<br/>
        /// 时间窗必填（Unix 秒），可查询近 30 天内数据，单次跨度不超过 7 天。指标名白名单同<br/>
        /// 「查询指标汇总」（`metrics` 与 `orderBy.key` 均校验）。`groupBy` 取值同「查询指标<br/>
        /// 时序」（不支持 `department`）。<br/>
        /// `limit` 缺省 10、上限 100（服务端校验，负数或超限返回 400）；`orderBy.key` 为白名单<br/>
        /// 指标名，`orderBy.order` 为 `asc` / `desc`（缺省或非法值按 `desc`）。分位表达式指标<br/>
        /// 不支持 ORDER BY，服务端自动降级为同表可聚合指标。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponse2>> QueryObservabilityMetricRecordsAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询指标聚合记录<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 查询指标的聚合记录，与管理后台「实时监控」分布 / TopN 卡片口径一致。两类用法：<br/>
        /// - **整窗聚合**（`groupBy` 缺省）：返回单条记录，含各指标当前值与昨日同比；<br/>
        /// - **TopN 分组聚合**（`groupBy` + `limit` + `orderBy`）：按分组维度聚合并排序，<br/>
        ///   典型两步用法的第一步（第二步用返回的分组值经时序接口 `filters` 的 `in` 过滤拉曲线）。<br/>
        /// 时间窗必填（Unix 秒），可查询近 30 天内数据，单次跨度不超过 7 天。指标名白名单同<br/>
        /// 「查询指标汇总」（`metrics` 与 `orderBy.key` 均校验）。`groupBy` 取值同「查询指标<br/>
        /// 时序」（不支持 `department`）。<br/>
        /// `limit` 缺省 10、上限 100（服务端校验，负数或超限返回 400）；`orderBy.key` 为白名单<br/>
        /// 指标名，`orderBy.order` 为 `asc` / `desc`（缺省或非法值按 `desc`）。分位表达式指标<br/>
        /// 不支持 ORDER BY，服务端自动降级为同表可聚合指标。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponse2>>> QueryObservabilityMetricRecordsAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询指标聚合记录<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 查询指标的聚合记录，与管理后台「实时监控」分布 / TopN 卡片口径一致。两类用法：<br/>
        /// - **整窗聚合**（`groupBy` 缺省）：返回单条记录，含各指标当前值与昨日同比；<br/>
        /// - **TopN 分组聚合**（`groupBy` + `limit` + `orderBy`）：按分组维度聚合并排序，<br/>
        ///   典型两步用法的第一步（第二步用返回的分组值经时序接口 `filters` 的 `in` 过滤拉曲线）。<br/>
        /// 时间窗必填（Unix 秒），可查询近 30 天内数据，单次跨度不超过 7 天。指标名白名单同<br/>
        /// 「查询指标汇总」（`metrics` 与 `orderBy.key` 均校验）。`groupBy` 取值同「查询指标<br/>
        /// 时序」（不支持 `department`）。<br/>
        /// `limit` 缺省 10、上限 100（服务端校验，负数或超限返回 400）；`orderBy.key` 为白名单<br/>
        /// 指标名，`orderBy.order` 为 `asc` / `desc`（缺省或非法值按 `desc`）。分位表达式指标<br/>
        /// 不支持 ORDER BY，服务端自动降级为同表可聚合指标。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="range"></param>
        /// <param name="metrics">
        /// 指标名列表（白名单同「查询指标汇总」）<br/>
        /// Example: [model_request_count, model_request_error_rate]
        /// </param>
        /// <param name="groupBy">
        /// 分组维度（缺省 = 整窗聚合）<br/>
        /// Example: genai.response.model
        /// </param>
        /// <param name="limit">
        /// TopN 条数（仅分组聚合有意义）<br/>
        /// Default Value: 10<br/>
        /// Example: 10
        /// </param>
        /// <param name="orderBy">
        /// TopN 排序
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricRecordsResponse2>> QueryObservabilityMetricRecordsAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestRange range,
            global::System.Collections.Generic.IList<string> metrics,
            global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestGroupBy? groupBy = default,
            int? limit = default,
            global::WorkBuddy.Admin.QueryObservabilityMetricRecordsRequestOrderBy? orderBy = default,
            string? productScene = default,
            string? agentScene = default,
            string? taskScene = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}