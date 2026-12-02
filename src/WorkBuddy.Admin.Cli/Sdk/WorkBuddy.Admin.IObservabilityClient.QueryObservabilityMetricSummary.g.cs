#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// 查询指标汇总<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 一次查询多个指标的窗口汇总值（含环比），与管理后台「实时监控」KPI 卡片口径一致。<br/>
        /// 每卡片独立请求、独立渲染，后端不做聚合编排。本接口恒为企业维度汇总：应用身份<br/>
        /// 没有部门语义，不开放按用户 / 会话过滤（这两类数据请使用会话追踪域接口）。<br/>
        /// 时间窗必填（Unix 秒），可查询近 30 天内数据（`range.start` 不得早于当前时间前 30 天，<br/>
        /// 容忍 5 分钟偏差），单次跨度不超过 7 天。<br/>
        /// **指标名白名单**（服务端校验，非法值返回 400，不透传数据源）：<br/>
        /// | 类别 | 指标名 |<br/>
        /// |---|---|<br/>
        /// | AI 请求 | `genai_request_count`、`genai_request_error_rate`、`genai_operation_duration_avg/p50/p95/p99` |<br/>
        /// | 模型调用 | `model_request_count`、`model_error_count`、`model_request_error_rate`、`model_invocation_duration_p50/p90/p99` |<br/>
        /// | 首 Token | `ttft_avg`、`ttft_p50/p90/p95/p99` |<br/>
        /// | 工具调用 | `tool_call_count`、`tool_error_rate` |<br/>
        /// | 对话 | `chat_trace_count`、`chat_error_count`、`chat_duration_p50/p90/p99`、`chat_ttft_p50/p90/p99`、`chat_credit_total` |<br/>
        /// | 会话 | `session_count`、`avg_session_duration`、`avg_session_rounds`、`user_count` |<br/>
        /// | 积分 / 活跃 | `credit`、`credit_cost`、`dau`、`user_daily_active` |<br/>
        /// | 活跃用户（仅时序接口可查，本接口勿用） | `summary_user_dau/wau`、`summary_chat_dau/wau` |<br/>
        /// `metrics` 必填且最多 20 个。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricSummaryResponse2>> QueryObservabilityMetricSummaryAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityMetricSummaryRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询指标汇总<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 一次查询多个指标的窗口汇总值（含环比），与管理后台「实时监控」KPI 卡片口径一致。<br/>
        /// 每卡片独立请求、独立渲染，后端不做聚合编排。本接口恒为企业维度汇总：应用身份<br/>
        /// 没有部门语义，不开放按用户 / 会话过滤（这两类数据请使用会话追踪域接口）。<br/>
        /// 时间窗必填（Unix 秒），可查询近 30 天内数据（`range.start` 不得早于当前时间前 30 天，<br/>
        /// 容忍 5 分钟偏差），单次跨度不超过 7 天。<br/>
        /// **指标名白名单**（服务端校验，非法值返回 400，不透传数据源）：<br/>
        /// | 类别 | 指标名 |<br/>
        /// |---|---|<br/>
        /// | AI 请求 | `genai_request_count`、`genai_request_error_rate`、`genai_operation_duration_avg/p50/p95/p99` |<br/>
        /// | 模型调用 | `model_request_count`、`model_error_count`、`model_request_error_rate`、`model_invocation_duration_p50/p90/p99` |<br/>
        /// | 首 Token | `ttft_avg`、`ttft_p50/p90/p95/p99` |<br/>
        /// | 工具调用 | `tool_call_count`、`tool_error_rate` |<br/>
        /// | 对话 | `chat_trace_count`、`chat_error_count`、`chat_duration_p50/p90/p99`、`chat_ttft_p50/p90/p99`、`chat_credit_total` |<br/>
        /// | 会话 | `session_count`、`avg_session_duration`、`avg_session_rounds`、`user_count` |<br/>
        /// | 积分 / 活跃 | `credit`、`credit_cost`、`dau`、`user_daily_active` |<br/>
        /// | 活跃用户（仅时序接口可查，本接口勿用） | `summary_user_dau/wau`、`summary_chat_dau/wau` |<br/>
        /// `metrics` 必填且最多 20 个。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricSummaryResponse2>>> QueryObservabilityMetricSummaryAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityMetricSummaryRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询指标汇总<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 一次查询多个指标的窗口汇总值（含环比），与管理后台「实时监控」KPI 卡片口径一致。<br/>
        /// 每卡片独立请求、独立渲染，后端不做聚合编排。本接口恒为企业维度汇总：应用身份<br/>
        /// 没有部门语义，不开放按用户 / 会话过滤（这两类数据请使用会话追踪域接口）。<br/>
        /// 时间窗必填（Unix 秒），可查询近 30 天内数据（`range.start` 不得早于当前时间前 30 天，<br/>
        /// 容忍 5 分钟偏差），单次跨度不超过 7 天。<br/>
        /// **指标名白名单**（服务端校验，非法值返回 400，不透传数据源）：<br/>
        /// | 类别 | 指标名 |<br/>
        /// |---|---|<br/>
        /// | AI 请求 | `genai_request_count`、`genai_request_error_rate`、`genai_operation_duration_avg/p50/p95/p99` |<br/>
        /// | 模型调用 | `model_request_count`、`model_error_count`、`model_request_error_rate`、`model_invocation_duration_p50/p90/p99` |<br/>
        /// | 首 Token | `ttft_avg`、`ttft_p50/p90/p95/p99` |<br/>
        /// | 工具调用 | `tool_call_count`、`tool_error_rate` |<br/>
        /// | 对话 | `chat_trace_count`、`chat_error_count`、`chat_duration_p50/p90/p99`、`chat_ttft_p50/p90/p99`、`chat_credit_total` |<br/>
        /// | 会话 | `session_count`、`avg_session_duration`、`avg_session_rounds`、`user_count` |<br/>
        /// | 积分 / 活跃 | `credit`、`credit_cost`、`dau`、`user_daily_active` |<br/>
        /// | 活跃用户（仅时序接口可查，本接口勿用） | `summary_user_dau/wau`、`summary_chat_dau/wau` |<br/>
        /// `metrics` 必填且最多 20 个。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="range"></param>
        /// <param name="metrics">
        /// 指标名列表（白名单校验，见接口说明）<br/>
        /// Example: [genai_request_count, genai_request_error_rate]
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
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricSummaryResponse2>> QueryObservabilityMetricSummaryAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.QueryObservabilityMetricSummaryRequestRange range,
            global::System.Collections.Generic.IList<string> metrics,
            string? productScene = default,
            string? agentScene = default,
            string? taskScene = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}