#nullable enable

namespace Qoder.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 获取服务账号净用量汇总<br/>
        /// 返回指定服务账号的 Credits 净用量。归档后的历史用量仍可查询；不存在或不属于该组织的服务账号返回 `404`。<br/>
        /// - 使用目标组织的 API Key 调用；服务账号长期 Key 和短期 Token 不能调用（403）。<br/>
        /// - 仅接受 `startDate` 和 `endDate`；传入 `sources`、`groupBy` 等额外参数返回 `400`。<br/>
        /// - 必须同时传入 `startDate` 和 `endDate`：支持 RFC 3339 或正数 Unix 毫秒时间戳；两个时刻均须晚于 Unix epoch，且 `startDate` 必须早于 `endDate`；时间范围不得超过 7 天；按事件开始时间筛选，包含开始和结束时刻。<br/>
        /// - 汇总包含负向冲正，因此可能为负数（事件列表不含负向冲正）。没有用量时 `credits` 为 0。<br/>
        /// - 错误响应也可能保留下游业务错误码，应以实际返回的 `code` 为准。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.GetServiceAccountUsageSummaryResponse> GetServiceAccountUsageSummaryAsync(
            string organizationId,
            string serviceAccountId,
            string startDate,
            string endDate,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取服务账号净用量汇总<br/>
        /// 返回指定服务账号的 Credits 净用量。归档后的历史用量仍可查询；不存在或不属于该组织的服务账号返回 `404`。<br/>
        /// - 使用目标组织的 API Key 调用；服务账号长期 Key 和短期 Token 不能调用（403）。<br/>
        /// - 仅接受 `startDate` 和 `endDate`；传入 `sources`、`groupBy` 等额外参数返回 `400`。<br/>
        /// - 必须同时传入 `startDate` 和 `endDate`：支持 RFC 3339 或正数 Unix 毫秒时间戳；两个时刻均须晚于 Unix epoch，且 `startDate` 必须早于 `endDate`；时间范围不得超过 7 天；按事件开始时间筛选，包含开始和结束时刻。<br/>
        /// - 汇总包含负向冲正，因此可能为负数（事件列表不含负向冲正）。没有用量时 `credits` 为 0。<br/>
        /// - 错误响应也可能保留下游业务错误码，应以实际返回的 `code` 为准。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.GetServiceAccountUsageSummaryResponse>> GetServiceAccountUsageSummaryAsResponseAsync(
            string organizationId,
            string serviceAccountId,
            string startDate,
            string endDate,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}