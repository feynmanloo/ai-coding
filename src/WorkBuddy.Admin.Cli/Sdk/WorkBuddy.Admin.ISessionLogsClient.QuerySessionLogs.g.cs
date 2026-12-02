#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface ISessionLogsClient
    {
        /// <summary>
        /// 筛选对话日志列表<br/>
        /// &gt; **说明**：本接口后期将会下线，建议使用「可观测」域的「查询对话 Trace 列表」<br/>
        /// &gt; （`POST /enterprises/{enterpriseId}/openapi/observability/traces/query`），<br/>
        /// &gt; 按会话维度查询可使用「查询会话列表」（`POST /enterprises/{enterpriseId}/openapi/observability/sessions/query`）。<br/>
        /// &gt; 迁移说明见文档开头「迁移建议」。<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持 | 私有化域名 |<br/>
        /// 分页查询企业内的对话日志明细，每条记录对应一次请求，包含会话请求 ID、输入内容摘要、<br/>
        /// 模型名称、操作端、请求人与请求时间。返回结果与管理后台「日志管理 → 对话日志」逐条一致。<br/>
        /// **筛选条件组合规则**<br/>
        /// - 不同字段之间是 **AND**（交集，条件越多结果越少）；<br/>
        /// - 同一字段的多个取值之间是 **OR**（并集，取值越多结果越多）；<br/>
        /// - `filter` 内任一字段**缺省或传空数组，一律视为不按该维度筛选**，不会报错。<br/>
        /// **时间范围**<br/>
        /// - `timeRange` 可整体省略；省略时服务端按 `[开启采集时间, 当前时间]` 合成默认区间；<br/>
        /// - `startTime` / `endTime` 必须**同时提供或同时省略**，只给一个返回 400；<br/>
        /// - 有效区间会被**静默收窄**到 `[max(开启采集时间, 当前时间 - 保留天数), 当前时间]`。<br/>
        ///   若收窄后区间为空（例如查询区间早于开启采集时间），返回 `total: 0` 与空列表，HTTP 状态码仍为 **200**。<br/>
        /// **查询指定会话**<br/>
        /// 本接口不提供按会话 ID 精确筛选的独立字段。把会话请求 ID 传入 `filter.keyword` 即可<br/>
        /// —— 该字段的模糊匹配已覆盖 `conversationRequestId` 列，与管理后台搜索框行为一致。<br/>
        /// **导出**<br/>
        /// 本域不提供导出接口。程序化调用方可通过翻页拉取全量数据。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QuerySessionLogsResponse2>> QuerySessionLogsAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QuerySessionLogsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 筛选对话日志列表<br/>
        /// &gt; **说明**：本接口后期将会下线，建议使用「可观测」域的「查询对话 Trace 列表」<br/>
        /// &gt; （`POST /enterprises/{enterpriseId}/openapi/observability/traces/query`），<br/>
        /// &gt; 按会话维度查询可使用「查询会话列表」（`POST /enterprises/{enterpriseId}/openapi/observability/sessions/query`）。<br/>
        /// &gt; 迁移说明见文档开头「迁移建议」。<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持 | 私有化域名 |<br/>
        /// 分页查询企业内的对话日志明细，每条记录对应一次请求，包含会话请求 ID、输入内容摘要、<br/>
        /// 模型名称、操作端、请求人与请求时间。返回结果与管理后台「日志管理 → 对话日志」逐条一致。<br/>
        /// **筛选条件组合规则**<br/>
        /// - 不同字段之间是 **AND**（交集，条件越多结果越少）；<br/>
        /// - 同一字段的多个取值之间是 **OR**（并集，取值越多结果越多）；<br/>
        /// - `filter` 内任一字段**缺省或传空数组，一律视为不按该维度筛选**，不会报错。<br/>
        /// **时间范围**<br/>
        /// - `timeRange` 可整体省略；省略时服务端按 `[开启采集时间, 当前时间]` 合成默认区间；<br/>
        /// - `startTime` / `endTime` 必须**同时提供或同时省略**，只给一个返回 400；<br/>
        /// - 有效区间会被**静默收窄**到 `[max(开启采集时间, 当前时间 - 保留天数), 当前时间]`。<br/>
        ///   若收窄后区间为空（例如查询区间早于开启采集时间），返回 `total: 0` 与空列表，HTTP 状态码仍为 **200**。<br/>
        /// **查询指定会话**<br/>
        /// 本接口不提供按会话 ID 精确筛选的独立字段。把会话请求 ID 传入 `filter.keyword` 即可<br/>
        /// —— 该字段的模糊匹配已覆盖 `conversationRequestId` 列，与管理后台搜索框行为一致。<br/>
        /// **导出**<br/>
        /// 本域不提供导出接口。程序化调用方可通过翻页拉取全量数据。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QuerySessionLogsResponse2>>> QuerySessionLogsAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QuerySessionLogsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 筛选对话日志列表<br/>
        /// &gt; **说明**：本接口后期将会下线，建议使用「可观测」域的「查询对话 Trace 列表」<br/>
        /// &gt; （`POST /enterprises/{enterpriseId}/openapi/observability/traces/query`），<br/>
        /// &gt; 按会话维度查询可使用「查询会话列表」（`POST /enterprises/{enterpriseId}/openapi/observability/sessions/query`）。<br/>
        /// &gt; 迁移说明见文档开头「迁移建议」。<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持 | 私有化域名 |<br/>
        /// 分页查询企业内的对话日志明细，每条记录对应一次请求，包含会话请求 ID、输入内容摘要、<br/>
        /// 模型名称、操作端、请求人与请求时间。返回结果与管理后台「日志管理 → 对话日志」逐条一致。<br/>
        /// **筛选条件组合规则**<br/>
        /// - 不同字段之间是 **AND**（交集，条件越多结果越少）；<br/>
        /// - 同一字段的多个取值之间是 **OR**（并集，取值越多结果越多）；<br/>
        /// - `filter` 内任一字段**缺省或传空数组，一律视为不按该维度筛选**，不会报错。<br/>
        /// **时间范围**<br/>
        /// - `timeRange` 可整体省略；省略时服务端按 `[开启采集时间, 当前时间]` 合成默认区间；<br/>
        /// - `startTime` / `endTime` 必须**同时提供或同时省略**，只给一个返回 400；<br/>
        /// - 有效区间会被**静默收窄**到 `[max(开启采集时间, 当前时间 - 保留天数), 当前时间]`。<br/>
        ///   若收窄后区间为空（例如查询区间早于开启采集时间），返回 `total: 0` 与空列表，HTTP 状态码仍为 **200**。<br/>
        /// **查询指定会话**<br/>
        /// 本接口不提供按会话 ID 精确筛选的独立字段。把会话请求 ID 传入 `filter.keyword` 即可<br/>
        /// —— 该字段的模糊匹配已覆盖 `conversationRequestId` 列，与管理后台搜索框行为一致。<br/>
        /// **导出**<br/>
        /// 本域不提供导出接口。程序化调用方可通过翻页拉取全量数据。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="timeRange">
        /// 查询时间范围（可整体省略）。省略时按 [开启采集时间, 当前时间] 合成。
        /// </param>
        /// <param name="filter">
        /// 筛选条件（可整体省略）。任一字段缺省或传空数组均视为不按该维度筛选。
        /// </param>
        /// <param name="orderBy">
        /// 排序规则，格式 `字段:方向`，多字段以逗号分隔。允许字段：startTime、userName；允许方向：asc、desc。默认 startTime:desc<br/>
        /// Example: startTime:desc
        /// </param>
        /// <param name="pageNum">
        /// 页码（从 1 开始），不传默认 1<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小，不传默认 20，最大 100，超出返回 400<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QuerySessionLogsResponse2>> QuerySessionLogsAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.QuerySessionLogsRequestTimeRange? timeRange = default,
            global::WorkBuddy.Admin.QuerySessionLogsRequestFilter? filter = default,
            string? orderBy = default,
            int? pageNum = default,
            int? pageSize = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}