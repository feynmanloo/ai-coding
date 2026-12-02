#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// 查询指标时序<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 查询指标的窗口时序曲线（已按请求粒度分桶、负样本已清洗），与管理后台<br/>
        /// 「实时监控」趋势图口径一致。支持 `groupBy` 分组多序列。<br/>
        /// 时间窗必填（Unix 秒），可查询近 30 天内数据，单次跨度不超过 7 天。指标名白名单同「查询指标汇总」。<br/>
        /// **分组维度**（`groupBy`，可选，缺省为单序列）：`tapm.instance.key`、<br/>
        /// `genai.request.model`、`genai.response.model`、`gen_ai.tool.name`、<br/>
        /// `gen_ai.agent.name`；其他取值返回 400。`department` 维度**不支持**（依赖组织架构，<br/>
        /// 应用身份无该语义）。AI 请求级指标（`genai_request_count` / `genai_request_error_rate`）<br/>
        /// 按 `genai.response.model` 分组时，服务端自动改写为 `genai.request.model`。<br/>
        /// **自定义过滤**（`filters`，最多 10 条，多条之间 AND）：<br/>
        /// - `key` 取值：`gen_ai.agent.name`、`gen_ai.tool.name`、`genai.response.model`、<br/>
        ///   `min_start_time_expr`（会话首次开始时间，`value` 为 Unix 秒）；<br/>
        ///   `user.id` **不支持**（应用身份无用户维度剪裁语义，传入返回 400）；<br/>
        /// - `op` 取值：`=`、`in`（`value` 逗号分隔多值）、`&gt;=`、`&lt;=`；<br/>
        /// - `value` 必填。<br/>
        /// `granularity` 缺省 `auto`（≤2 天→5 分钟，≤7 天→1 小时，&gt;7 天→1 天），响应<br/>
        /// `bucketSeconds` 回传实际粒度。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2>> QueryObservabilityMetricTrendAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询指标时序<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 查询指标的窗口时序曲线（已按请求粒度分桶、负样本已清洗），与管理后台<br/>
        /// 「实时监控」趋势图口径一致。支持 `groupBy` 分组多序列。<br/>
        /// 时间窗必填（Unix 秒），可查询近 30 天内数据，单次跨度不超过 7 天。指标名白名单同「查询指标汇总」。<br/>
        /// **分组维度**（`groupBy`，可选，缺省为单序列）：`tapm.instance.key`、<br/>
        /// `genai.request.model`、`genai.response.model`、`gen_ai.tool.name`、<br/>
        /// `gen_ai.agent.name`；其他取值返回 400。`department` 维度**不支持**（依赖组织架构，<br/>
        /// 应用身份无该语义）。AI 请求级指标（`genai_request_count` / `genai_request_error_rate`）<br/>
        /// 按 `genai.response.model` 分组时，服务端自动改写为 `genai.request.model`。<br/>
        /// **自定义过滤**（`filters`，最多 10 条，多条之间 AND）：<br/>
        /// - `key` 取值：`gen_ai.agent.name`、`gen_ai.tool.name`、`genai.response.model`、<br/>
        ///   `min_start_time_expr`（会话首次开始时间，`value` 为 Unix 秒）；<br/>
        ///   `user.id` **不支持**（应用身份无用户维度剪裁语义，传入返回 400）；<br/>
        /// - `op` 取值：`=`、`in`（`value` 逗号分隔多值）、`&gt;=`、`&lt;=`；<br/>
        /// - `value` 必填。<br/>
        /// `granularity` 缺省 `auto`（≤2 天→5 分钟，≤7 天→1 小时，&gt;7 天→1 天），响应<br/>
        /// `bucketSeconds` 回传实际粒度。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2>>> QueryObservabilityMetricTrendAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询指标时序<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 查询指标的窗口时序曲线（已按请求粒度分桶、负样本已清洗），与管理后台<br/>
        /// 「实时监控」趋势图口径一致。支持 `groupBy` 分组多序列。<br/>
        /// 时间窗必填（Unix 秒），可查询近 30 天内数据，单次跨度不超过 7 天。指标名白名单同「查询指标汇总」。<br/>
        /// **分组维度**（`groupBy`，可选，缺省为单序列）：`tapm.instance.key`、<br/>
        /// `genai.request.model`、`genai.response.model`、`gen_ai.tool.name`、<br/>
        /// `gen_ai.agent.name`；其他取值返回 400。`department` 维度**不支持**（依赖组织架构，<br/>
        /// 应用身份无该语义）。AI 请求级指标（`genai_request_count` / `genai_request_error_rate`）<br/>
        /// 按 `genai.response.model` 分组时，服务端自动改写为 `genai.request.model`。<br/>
        /// **自定义过滤**（`filters`，最多 10 条，多条之间 AND）：<br/>
        /// - `key` 取值：`gen_ai.agent.name`、`gen_ai.tool.name`、`genai.response.model`、<br/>
        ///   `min_start_time_expr`（会话首次开始时间，`value` 为 Unix 秒）；<br/>
        ///   `user.id` **不支持**（应用身份无用户维度剪裁语义，传入返回 400）；<br/>
        /// - `op` 取值：`=`、`in`（`value` 逗号分隔多值）、`&gt;=`、`&lt;=`；<br/>
        /// - `value` 必填。<br/>
        /// `granularity` 缺省 `auto`（≤2 天→5 分钟，≤7 天→1 小时，&gt;7 天→1 天），响应<br/>
        /// `bucketSeconds` 回传实际粒度。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="range"></param>
        /// <param name="metrics">
        /// 指标名列表（白名单同「查询指标汇总」）<br/>
        /// Example: [model_request_count]
        /// </param>
        /// <param name="groupBy">
        /// 分组维度（缺省为单序列；不支持 department）<br/>
        /// Example: genai.response.model
        /// </param>
        /// <param name="granularity">
        /// 分桶粒度（非法值按 auto 处理）<br/>
        /// Default Value: auto<br/>
        /// Example: auto
        /// </param>
        /// <param name="filters">
        /// 自定义过滤条件（key / op 白名单校验，见接口说明）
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
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2>> QueryObservabilityMetricTrendAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestRange range,
            global::System.Collections.Generic.IList<string> metrics,
            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGroupBy? groupBy = default,
            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGranularity? granularity = default,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilter>? filters = default,
            string? productScene = default,
            string? agentScene = default,
            string? taskScene = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}