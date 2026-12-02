#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// 查询对话 Trace 详情<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 按 Trace ID 查询单条对话的完整 span 树（与管理后台「会话追踪 → 详情」的树 /<br/>
        /// 甘特 / 流程图 / 面板四视图同源）。`traceId` 可从「查询对话 Trace 列表」获取。<br/>
        /// span 之间的父子关系由 `parentSpanId` 表达，布局由调用方自行推导。<br/>
        /// **查询时间窗**（`range`，可选）：<br/>
        /// - 传入时 `range.start` / `range.end` 须成对出现，Unix 秒；校验口径与「查询对话<br/>
        ///   Trace 列表」相同：`range.start` 不得早于当前时间前 30 天，跨度不超过 7 天，`end`<br/>
        ///   不得晚于当前时间（均容忍 5 分钟偏差）；<br/>
        /// - **推荐按该 Trace 自身时间窗传入**：从「查询对话 Trace 列表」该行取 `startTimeMs`<br/>
        ///   （开始，Unix 毫秒）与 `durationMs`（耗时，毫秒），`range.start` = 开始 − 1 小时，<br/>
        ///   `range.end` = min(开始 + 耗时 + 1 小时, 当前时间)，换算为 Unix 秒；同一 `traceId`<br/>
        ///   在列表中有多行（多轮对话）时，取最早开始到最晚结束。外扩 1 小时覆盖同一 Trace<br/>
        ///   后续根 span 与时钟偏差；<br/>
        /// - 时间窗越宽查询越慢，跨度过大（如直接透传 7 天的列表筛选窗）可能导致详情查询<br/>
        ///   失败，建议单次跨度控制在 24 小时内；<br/>
        /// - **不传时默认查询近 7 天**（`[当前时间 − 7 天, 当前时间]`），与跨度过大同样<br/>
        ///   可能查询失败，不建议依赖；不传时**开始时间早于 7 天前的 Trace 将返回 404**（与<br/>
        ///   Trace 不存在同形态）。查询 7 天前（30 天内）的 Trace **必须传入时间窗**：先通过<br/>
        ///   「查询对话 Trace 列表」获取该 Trace 的 `startTimeMs` / `durationMs`，再按上述方式推算。<br/>
        /// **前置条件**：同「查询对话 Trace 列表」（需已确认开启会话追踪）。Trace 发起人<br/>
        /// 在「屏蔽敏感部门/成员」名单内（或 Trace 未上报发起人）时，返回 404，与 Trace<br/>
        /// 不存在同形态。<br/>
        /// **数据可见性**（与管理后台详情页同口径）<br/>
        /// - 返回 span 树全量字段，含对话内容（`payloads`）与 span 属性（`attributes`）；<br/>
        /// - `payloads` 为 span 上报的原始内容：未超长的字段即为完整内容；超长字段为<br/>
        ///   截断内容，此时 `fields` 非空（列出被截断的来源字段）。OpenAPI 不提供<br/>
        ///   超长原文的全文加载。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2>> GetObservabilityTraceDetailAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.GetObservabilityTraceDetailRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询对话 Trace 详情<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 按 Trace ID 查询单条对话的完整 span 树（与管理后台「会话追踪 → 详情」的树 /<br/>
        /// 甘特 / 流程图 / 面板四视图同源）。`traceId` 可从「查询对话 Trace 列表」获取。<br/>
        /// span 之间的父子关系由 `parentSpanId` 表达，布局由调用方自行推导。<br/>
        /// **查询时间窗**（`range`，可选）：<br/>
        /// - 传入时 `range.start` / `range.end` 须成对出现，Unix 秒；校验口径与「查询对话<br/>
        ///   Trace 列表」相同：`range.start` 不得早于当前时间前 30 天，跨度不超过 7 天，`end`<br/>
        ///   不得晚于当前时间（均容忍 5 分钟偏差）；<br/>
        /// - **推荐按该 Trace 自身时间窗传入**：从「查询对话 Trace 列表」该行取 `startTimeMs`<br/>
        ///   （开始，Unix 毫秒）与 `durationMs`（耗时，毫秒），`range.start` = 开始 − 1 小时，<br/>
        ///   `range.end` = min(开始 + 耗时 + 1 小时, 当前时间)，换算为 Unix 秒；同一 `traceId`<br/>
        ///   在列表中有多行（多轮对话）时，取最早开始到最晚结束。外扩 1 小时覆盖同一 Trace<br/>
        ///   后续根 span 与时钟偏差；<br/>
        /// - 时间窗越宽查询越慢，跨度过大（如直接透传 7 天的列表筛选窗）可能导致详情查询<br/>
        ///   失败，建议单次跨度控制在 24 小时内；<br/>
        /// - **不传时默认查询近 7 天**（`[当前时间 − 7 天, 当前时间]`），与跨度过大同样<br/>
        ///   可能查询失败，不建议依赖；不传时**开始时间早于 7 天前的 Trace 将返回 404**（与<br/>
        ///   Trace 不存在同形态）。查询 7 天前（30 天内）的 Trace **必须传入时间窗**：先通过<br/>
        ///   「查询对话 Trace 列表」获取该 Trace 的 `startTimeMs` / `durationMs`，再按上述方式推算。<br/>
        /// **前置条件**：同「查询对话 Trace 列表」（需已确认开启会话追踪）。Trace 发起人<br/>
        /// 在「屏蔽敏感部门/成员」名单内（或 Trace 未上报发起人）时，返回 404，与 Trace<br/>
        /// 不存在同形态。<br/>
        /// **数据可见性**（与管理后台详情页同口径）<br/>
        /// - 返回 span 树全量字段，含对话内容（`payloads`）与 span 属性（`attributes`）；<br/>
        /// - `payloads` 为 span 上报的原始内容：未超长的字段即为完整内容；超长字段为<br/>
        ///   截断内容，此时 `fields` 非空（列出被截断的来源字段）。OpenAPI 不提供<br/>
        ///   超长原文的全文加载。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2>>> GetObservabilityTraceDetailAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.GetObservabilityTraceDetailRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询对话 Trace 详情<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 按 Trace ID 查询单条对话的完整 span 树（与管理后台「会话追踪 → 详情」的树 /<br/>
        /// 甘特 / 流程图 / 面板四视图同源）。`traceId` 可从「查询对话 Trace 列表」获取。<br/>
        /// span 之间的父子关系由 `parentSpanId` 表达，布局由调用方自行推导。<br/>
        /// **查询时间窗**（`range`，可选）：<br/>
        /// - 传入时 `range.start` / `range.end` 须成对出现，Unix 秒；校验口径与「查询对话<br/>
        ///   Trace 列表」相同：`range.start` 不得早于当前时间前 30 天，跨度不超过 7 天，`end`<br/>
        ///   不得晚于当前时间（均容忍 5 分钟偏差）；<br/>
        /// - **推荐按该 Trace 自身时间窗传入**：从「查询对话 Trace 列表」该行取 `startTimeMs`<br/>
        ///   （开始，Unix 毫秒）与 `durationMs`（耗时，毫秒），`range.start` = 开始 − 1 小时，<br/>
        ///   `range.end` = min(开始 + 耗时 + 1 小时, 当前时间)，换算为 Unix 秒；同一 `traceId`<br/>
        ///   在列表中有多行（多轮对话）时，取最早开始到最晚结束。外扩 1 小时覆盖同一 Trace<br/>
        ///   后续根 span 与时钟偏差；<br/>
        /// - 时间窗越宽查询越慢，跨度过大（如直接透传 7 天的列表筛选窗）可能导致详情查询<br/>
        ///   失败，建议单次跨度控制在 24 小时内；<br/>
        /// - **不传时默认查询近 7 天**（`[当前时间 − 7 天, 当前时间]`），与跨度过大同样<br/>
        ///   可能查询失败，不建议依赖；不传时**开始时间早于 7 天前的 Trace 将返回 404**（与<br/>
        ///   Trace 不存在同形态）。查询 7 天前（30 天内）的 Trace **必须传入时间窗**：先通过<br/>
        ///   「查询对话 Trace 列表」获取该 Trace 的 `startTimeMs` / `durationMs`，再按上述方式推算。<br/>
        /// **前置条件**：同「查询对话 Trace 列表」（需已确认开启会话追踪）。Trace 发起人<br/>
        /// 在「屏蔽敏感部门/成员」名单内（或 Trace 未上报发起人）时，返回 404，与 Trace<br/>
        /// 不存在同形态。<br/>
        /// **数据可见性**（与管理后台详情页同口径）<br/>
        /// - 返回 span 树全量字段，含对话内容（`payloads`）与 span 属性（`attributes`）；<br/>
        /// - `payloads` 为 span 上报的原始内容：未超长的字段即为完整内容；超长字段为<br/>
        ///   截断内容，此时 `fields` 非空（列出被截断的来源字段）。OpenAPI 不提供<br/>
        ///   超长原文的全文加载。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="traceId">
        /// Trace ID（去除首尾空白后不能为空，最长 128 字符）<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </param>
        /// <param name="range">
        /// 查询时间窗（可选，近 30 天内、跨度不超过 7 天）。推荐由列表行 startTimeMs / durationMs 推算（开始 − 1 小时 ~ 开始 + 耗时 + 1 小时）；不传默认近 7 天，此时开始时间早于 7 天前的 Trace 返回 404，查询 7 天前的 Trace 须传入
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2>> GetObservabilityTraceDetailAsync(
            string enterpriseId,
            string traceId,
            global::WorkBuddy.Admin.GetObservabilityTraceDetailRequestRange? range = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}