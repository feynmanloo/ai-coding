#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IObservabilityClient
    {
        /// <summary>
        /// 查询对话 Trace 列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 分页查询企业内的对话 Trace 明细，与管理后台「可观测中心 → 会话追踪」列表口径一致<br/>
        /// （输入 / 输出为 120 字符截断摘要；排序固定按开始时间倒序）。<br/>
        /// **前置条件**：企业超管需已在管理后台确认开启会话追踪，否则返回 403<br/>
        /// （`14193` 未确认开启 / `14194` 已关闭）。「屏蔽敏感部门/成员」名单内成员的<br/>
        /// Trace 不会出现在结果中。<br/>
        /// **数据可见性**：列表为摘要口径，`input` / `output` 为 120 字符截断摘要；<br/>
        /// 对话内容与 span 明细见「查询对话 Trace 详情」。<br/>
        /// **入参约定**<br/>
        /// - `range.start` / `range.end` 必填，Unix 秒；**可查询近 30 天内数据**（`range.start`<br/>
        ///   不得早于当前时间前 30 天），**单次跨度不超过 7 天**，`end` 不得晚于当前时间（均容忍<br/>
        ///   5 分钟偏差）。查询 7 天前的数据时，按 7 天以内的时间窗分段查询；<br/>
        /// - `pageSize` 缺省 20，**上限 50**。分页支持两种方式：<br/>
        ///   - **游标分页（推荐）**：首次请求不传 `cursor`，之后把上一页响应的 `nextCursor`<br/>
        ///     作为 `cursor` 传入取下一页，`nextCursor` 为空表示没有更多数据。游标分页不限<br/>
        ///     总条数（无 10000 深度上限），传 `cursor` 时 `page` 被忽略；翻页期间请保持其余<br/>
        ///     查询条件（含 `range`）不变；<br/>
        ///   - **页码分页**：`page` 缺省 1，`page*pageSize` 上限 10000；<br/>
        /// - 游标翻页时若总数统计临时失败，`total` 返回 0，请沿用首页返回的 `total`；<br/>
        /// - `durationMinMs` / `durationMaxMs` 为耗时区间（毫秒），`min` 不得大于 `max`；<br/>
        /// - 应用身份无部门数据范围语义，部门类筛选参数不开放。<br/>
        /// 单条 Trace 的 span 树明细请使用「查询对话 Trace 详情」接口。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTracesResponse2>> QueryObservabilityTracesAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityTracesRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询对话 Trace 列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 分页查询企业内的对话 Trace 明细，与管理后台「可观测中心 → 会话追踪」列表口径一致<br/>
        /// （输入 / 输出为 120 字符截断摘要；排序固定按开始时间倒序）。<br/>
        /// **前置条件**：企业超管需已在管理后台确认开启会话追踪，否则返回 403<br/>
        /// （`14193` 未确认开启 / `14194` 已关闭）。「屏蔽敏感部门/成员」名单内成员的<br/>
        /// Trace 不会出现在结果中。<br/>
        /// **数据可见性**：列表为摘要口径，`input` / `output` 为 120 字符截断摘要；<br/>
        /// 对话内容与 span 明细见「查询对话 Trace 详情」。<br/>
        /// **入参约定**<br/>
        /// - `range.start` / `range.end` 必填，Unix 秒；**可查询近 30 天内数据**（`range.start`<br/>
        ///   不得早于当前时间前 30 天），**单次跨度不超过 7 天**，`end` 不得晚于当前时间（均容忍<br/>
        ///   5 分钟偏差）。查询 7 天前的数据时，按 7 天以内的时间窗分段查询；<br/>
        /// - `pageSize` 缺省 20，**上限 50**。分页支持两种方式：<br/>
        ///   - **游标分页（推荐）**：首次请求不传 `cursor`，之后把上一页响应的 `nextCursor`<br/>
        ///     作为 `cursor` 传入取下一页，`nextCursor` 为空表示没有更多数据。游标分页不限<br/>
        ///     总条数（无 10000 深度上限），传 `cursor` 时 `page` 被忽略；翻页期间请保持其余<br/>
        ///     查询条件（含 `range`）不变；<br/>
        ///   - **页码分页**：`page` 缺省 1，`page*pageSize` 上限 10000；<br/>
        /// - 游标翻页时若总数统计临时失败，`total` 返回 0，请沿用首页返回的 `total`；<br/>
        /// - `durationMinMs` / `durationMaxMs` 为耗时区间（毫秒），`min` 不得大于 `max`；<br/>
        /// - 应用身份无部门数据范围语义，部门类筛选参数不开放。<br/>
        /// 单条 Trace 的 span 树明细请使用「查询对话 Trace 详情」接口。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTracesResponse2>>> QueryObservabilityTracesAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityTracesRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询对话 Trace 列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 分页查询企业内的对话 Trace 明细，与管理后台「可观测中心 → 会话追踪」列表口径一致<br/>
        /// （输入 / 输出为 120 字符截断摘要；排序固定按开始时间倒序）。<br/>
        /// **前置条件**：企业超管需已在管理后台确认开启会话追踪，否则返回 403<br/>
        /// （`14193` 未确认开启 / `14194` 已关闭）。「屏蔽敏感部门/成员」名单内成员的<br/>
        /// Trace 不会出现在结果中。<br/>
        /// **数据可见性**：列表为摘要口径，`input` / `output` 为 120 字符截断摘要；<br/>
        /// 对话内容与 span 明细见「查询对话 Trace 详情」。<br/>
        /// **入参约定**<br/>
        /// - `range.start` / `range.end` 必填，Unix 秒；**可查询近 30 天内数据**（`range.start`<br/>
        ///   不得早于当前时间前 30 天），**单次跨度不超过 7 天**，`end` 不得晚于当前时间（均容忍<br/>
        ///   5 分钟偏差）。查询 7 天前的数据时，按 7 天以内的时间窗分段查询；<br/>
        /// - `pageSize` 缺省 20，**上限 50**。分页支持两种方式：<br/>
        ///   - **游标分页（推荐）**：首次请求不传 `cursor`，之后把上一页响应的 `nextCursor`<br/>
        ///     作为 `cursor` 传入取下一页，`nextCursor` 为空表示没有更多数据。游标分页不限<br/>
        ///     总条数（无 10000 深度上限），传 `cursor` 时 `page` 被忽略；翻页期间请保持其余<br/>
        ///     查询条件（含 `range`）不变；<br/>
        ///   - **页码分页**：`page` 缺省 1，`page*pageSize` 上限 10000；<br/>
        /// - 游标翻页时若总数统计临时失败，`total` 返回 0，请沿用首页返回的 `total`；<br/>
        /// - `durationMinMs` / `durationMaxMs` 为耗时区间（毫秒），`min` 不得大于 `max`；<br/>
        /// - 应用身份无部门数据范围语义，部门类筛选参数不开放。<br/>
        /// 单条 Trace 的 span 树明细请使用「查询对话 Trace 详情」接口。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="range"></param>
        /// <param name="cursor">
        /// 游标：上一页响应的 nextCursor；首次请求不传。传入时忽略 page，不受 10000 深度上限约束<br/>
        /// Example: ZGVzYzoxNzU1MDYyNDAwOjdkNGJkNDk1OmExYjJjM2Q0
        /// </param>
        /// <param name="page">
        /// 页码（从 1 开始；传 cursor 时忽略）<br/>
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
        /// <param name="traceId">
        /// Trace ID 精确匹配<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </param>
        /// <param name="sessionId">
        /// 会话 ID 精确匹配<br/>
        /// Example: conv-abc123
        /// </param>
        /// <param name="userId">
        /// 用户 ID 精确匹配<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </param>
        /// <param name="oneidAliasId">
        /// OneID alias ID（控制台「用户ID」）。与 userId 互斥。纯空白视为未传，不触发互斥。已不是本企业成员的也算未命中。命中后按 WorkBuddy userId 筛选，出参 userId 为 WB 用户 UUID。未命中返回空结果并带 invalidOneidAliasIds。企业未接入 OneID 返回业务码 10118。<br/>
        /// Example: 2e9ab64edad74b8caa31fa5272d7ab67
        /// </param>
        /// <param name="durationMinMs">
        /// 耗时下界（毫秒）<br/>
        /// Example: 1000
        /// </param>
        /// <param name="durationMaxMs">
        /// 耗时上界（毫秒）<br/>
        /// Example: 60000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTracesResponse2>> QueryObservabilityTracesAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.QueryObservabilityTracesRequestRange range,
            string? cursor = default,
            int? page = default,
            int? pageSize = default,
            string? productScene = default,
            string? agentScene = default,
            string? taskScene = default,
            string? traceId = default,
            string? sessionId = default,
            string? userId = default,
            string? oneidAliasId = default,
            long? durationMinMs = default,
            long? durationMaxMs = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}