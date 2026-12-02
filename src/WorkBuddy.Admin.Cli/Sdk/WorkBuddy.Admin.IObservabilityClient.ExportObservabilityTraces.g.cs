#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// 批量导出对话 Trace 详情<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 批量导出所选 Trace 的完整详情，每条记录的 `detail` 与「查询对话 Trace 详情」<br/>
        /// 出参同构（可见性规则与内容口径相同：超长字段为截断内容，不回填全文）。<br/>
        /// **入参约定**：`traceIds` 与 `traces` 二选一（同时传入返回 400），去重后 1 ~ 100 条<br/>
        /// Trace，单个 Trace ID 去除首尾空白后不能为空且不超过 128 字符；超过 100 条直接返回<br/>
        /// 400，请分批导出。仅导出近 30 天内的 Trace。<br/>
        /// - `traceIds`：只传 Trace ID，每条详情默认按近 7 天查询；开始时间早于 7 天前的<br/>
        ///   Trace 输出错误行（导出 7 天前的 Trace 请使用 `traces`）。时间窗较宽，可能导致部分详情查询失败（输出错误行），推荐改用<br/>
        ///   `traces`；<br/>
        /// - `traces`（推荐）：每行带「查询对话 Trace 列表」该行的 `startTimeMs`（开始，Unix<br/>
        ///   毫秒）与 `durationMs`（耗时，毫秒），服务端按每条 Trace 自身时间窗查询详情：<br/>
        ///   [开始 − 1 小时, 开始 + 耗时 + 1 小时]，结束不晚于当前时间 + 5 分钟，单条跨度不超过<br/>
        ///   24 小时。同一 `traceId` 在列表中有多行（多轮对话）时可全部传入，取最早开始到最晚<br/>
        ///   结束，导出合并为一条。最多 200 行；`startTimeMs` 须在近 30 天内（容忍 5 分钟偏差），<br/>
        ///   `durationMs` 取值 0 ~ 86400000，否则返回 400。<br/>
        ///   本接口只导出最终查询窗口内的详情，不承诺跨窗口全量：合并后的范围超出上述<br/>
        ///   24 小时上限时，结束时间按上限截断，窗口外的后段不导出，不因此返回参数错误。<br/>
        /// **响应格式**：文件流（`Content-Type: application/x-ndjson`，<br/>
        /// `Content-Disposition: attachment`），**不使用通用响应信封**。每条 Trace 输出一个<br/>
        /// 缩进展开的 JSON 对象，按顶层对象边界切分：<br/>
        /// - 成功：`{ "traceId": "...", "detail": { ...Trace 详情... } }`<br/>
        /// - 失败：`{ "traceId": "...", "error": "..." }`（Trace 不存在、发起人被屏蔽等；<br/>
        ///   单条失败不影响其余条目）<br/>
        /// APM 排障 RequestId 经响应头 `X-Apm-Request-Ids`（逗号分隔）透出。<br/>
        /// 前置条件同「查询对话 Trace 列表」（需已确认开启会话追踪）。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Collections.Generic.IAsyncEnumerable<byte[]> ExportObservabilityTracesAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.ExportObservabilityTracesRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量导出对话 Trace 详情<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 批量导出所选 Trace 的完整详情，每条记录的 `detail` 与「查询对话 Trace 详情」<br/>
        /// 出参同构（可见性规则与内容口径相同：超长字段为截断内容，不回填全文）。<br/>
        /// **入参约定**：`traceIds` 与 `traces` 二选一（同时传入返回 400），去重后 1 ~ 100 条<br/>
        /// Trace，单个 Trace ID 去除首尾空白后不能为空且不超过 128 字符；超过 100 条直接返回<br/>
        /// 400，请分批导出。仅导出近 30 天内的 Trace。<br/>
        /// - `traceIds`：只传 Trace ID，每条详情默认按近 7 天查询；开始时间早于 7 天前的<br/>
        ///   Trace 输出错误行（导出 7 天前的 Trace 请使用 `traces`）。时间窗较宽，可能导致部分详情查询失败（输出错误行），推荐改用<br/>
        ///   `traces`；<br/>
        /// - `traces`（推荐）：每行带「查询对话 Trace 列表」该行的 `startTimeMs`（开始，Unix<br/>
        ///   毫秒）与 `durationMs`（耗时，毫秒），服务端按每条 Trace 自身时间窗查询详情：<br/>
        ///   [开始 − 1 小时, 开始 + 耗时 + 1 小时]，结束不晚于当前时间 + 5 分钟，单条跨度不超过<br/>
        ///   24 小时。同一 `traceId` 在列表中有多行（多轮对话）时可全部传入，取最早开始到最晚<br/>
        ///   结束，导出合并为一条。最多 200 行；`startTimeMs` 须在近 30 天内（容忍 5 分钟偏差），<br/>
        ///   `durationMs` 取值 0 ~ 86400000，否则返回 400。<br/>
        ///   本接口只导出最终查询窗口内的详情，不承诺跨窗口全量：合并后的范围超出上述<br/>
        ///   24 小时上限时，结束时间按上限截断，窗口外的后段不导出，不因此返回参数错误。<br/>
        /// **响应格式**：文件流（`Content-Type: application/x-ndjson`，<br/>
        /// `Content-Disposition: attachment`），**不使用通用响应信封**。每条 Trace 输出一个<br/>
        /// 缩进展开的 JSON 对象，按顶层对象边界切分：<br/>
        /// - 成功：`{ "traceId": "...", "detail": { ...Trace 详情... } }`<br/>
        /// - 失败：`{ "traceId": "...", "error": "..." }`（Trace 不存在、发起人被屏蔽等；<br/>
        ///   单条失败不影响其余条目）<br/>
        /// APM 排障 RequestId 经响应头 `X-Apm-Request-Ids`（逗号分隔）透出。<br/>
        /// 前置条件同「查询对话 Trace 列表」（需已确认开启会话追踪）。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="traceIds">
        /// 待导出的 Trace ID 列表（自动去重；详情默认按近 7 天查询）<br/>
        /// Example: [7d4bd495c4c1406296a2, b385d129de39466ac315]
        /// </param>
        /// <param name="traces">
        /// 待导出的列表行（推荐）：带开始时间与耗时，详情按每条 Trace 自身时间窗查询；同一 traceId 多行合并，去重后不超过 100 条
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Collections.Generic.IAsyncEnumerable<byte[]> ExportObservabilityTracesAsync(
            string enterpriseId,
            global::System.Collections.Generic.IList<string>? traceIds = default,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ExportObservabilityTracesRequestTrace>? traces = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}