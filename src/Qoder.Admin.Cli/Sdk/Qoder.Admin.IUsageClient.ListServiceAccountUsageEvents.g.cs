#nullable enable

namespace Qoder.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 列出服务账号用量事件<br/>
        /// 仅返回指定服务账号的事件，按事件开始时间倒序分页。服务账号归档后，其历史用量仍可查询；不存在或不属于该组织的服务账号返回 `404 Not Found`。<br/>
        /// - 使用目标组织的 API Key（`Authorization: Bearer &lt;organization_api_key&gt;`）调用；服务账号长期 Key 和短期 Token 不能调用（403）。<br/>
        /// - 必须同时传入 `startDate` 和 `endDate`：支持 RFC 3339（如 `2026-07-01T00:00:00Z`）或正数 Unix 毫秒时间戳（如 `1782864000000`）；两个时刻均须晚于 Unix epoch，且 `startDate` 必须早于 `endDate`；时间范围不得超过 7 天；按事件开始时间筛选，包含开始和结束时刻，分段查询时应避免重复包含边界。<br/>
        /// - 常见 `sources` 取值：`IDE`、`CLI`、`JetBrains Plugin`、`Web`、`Qoder`、`QoderWake`（非完整枚举）。常见 `operations` 取值：`Inline Chat`、`Ask`、`Agent`、`Repo Wiki`、`Quest Mode`、`Plan Mode`、`Code Review`、`Optimize Input`、`Voice Input`、`Experts`。模型等级描述历史用量，不代表当前可选模型列表。<br/>
        /// - 事件列表只返回可见来源和操作的用量，不含负向冲正。<br/>
        /// - `nextToken` 为空时不返回，表示已到最后一页；最后一页可以包含数据。下一页沿用原查询条件并原样传入返回的游标。<br/>
        /// - 金额字段（`cost`、`originalCost`）单位为美元（USD）。<br/>
        /// - 错误响应也可能保留下游业务错误码，应以实际返回的 `code` 为准。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="sources"></param>
        /// <param name="operations"></param>
        /// <param name="modelTiers"></param>
        /// <param name="sessionId"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListServiceAccountUsageEventsResponse> ListServiceAccountUsageEventsAsync(
            string organizationId,
            string serviceAccountId,
            string startDate,
            string endDate,
            string? sources = default,
            string? operations = default,
            string? modelTiers = default,
            string? sessionId = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出服务账号用量事件<br/>
        /// 仅返回指定服务账号的事件，按事件开始时间倒序分页。服务账号归档后，其历史用量仍可查询；不存在或不属于该组织的服务账号返回 `404 Not Found`。<br/>
        /// - 使用目标组织的 API Key（`Authorization: Bearer &lt;organization_api_key&gt;`）调用；服务账号长期 Key 和短期 Token 不能调用（403）。<br/>
        /// - 必须同时传入 `startDate` 和 `endDate`：支持 RFC 3339（如 `2026-07-01T00:00:00Z`）或正数 Unix 毫秒时间戳（如 `1782864000000`）；两个时刻均须晚于 Unix epoch，且 `startDate` 必须早于 `endDate`；时间范围不得超过 7 天；按事件开始时间筛选，包含开始和结束时刻，分段查询时应避免重复包含边界。<br/>
        /// - 常见 `sources` 取值：`IDE`、`CLI`、`JetBrains Plugin`、`Web`、`Qoder`、`QoderWake`（非完整枚举）。常见 `operations` 取值：`Inline Chat`、`Ask`、`Agent`、`Repo Wiki`、`Quest Mode`、`Plan Mode`、`Code Review`、`Optimize Input`、`Voice Input`、`Experts`。模型等级描述历史用量，不代表当前可选模型列表。<br/>
        /// - 事件列表只返回可见来源和操作的用量，不含负向冲正。<br/>
        /// - `nextToken` 为空时不返回，表示已到最后一页；最后一页可以包含数据。下一页沿用原查询条件并原样传入返回的游标。<br/>
        /// - 金额字段（`cost`、`originalCost`）单位为美元（USD）。<br/>
        /// - 错误响应也可能保留下游业务错误码，应以实际返回的 `code` 为准。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="sources"></param>
        /// <param name="operations"></param>
        /// <param name="modelTiers"></param>
        /// <param name="sessionId"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListServiceAccountUsageEventsResponse>> ListServiceAccountUsageEventsAsResponseAsync(
            string organizationId,
            string serviceAccountId,
            string startDate,
            string endDate,
            string? sources = default,
            string? operations = default,
            string? modelTiers = default,
            string? sessionId = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}