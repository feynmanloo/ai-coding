#nullable enable

namespace Qoder.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 列出组织用量事件<br/>
        /// 分页获取指定组织下所有成员的聚合 Token 用量记录。返回结构与成员用量事件接口一致。<br/>
        /// - 部分记录可能**不返回** `userEmail` 或 `modelTier`，集成时请按可选字段处理。<br/>
        /// - 接口默认与成员用量事件接口保持一致，不额外过滤正向 Credits 记录；退款、冲正等负向记录也可能返回。<br/>
        /// - `nextToken` 为空时不返回，表示已到最后一页。<br/>
        /// - 金额字段（`cost`、`originalCost`）单位为美元（USD）。
        /// </summary>
        /// <param name="organizationId"></param>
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
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListOrganizationUsageEventsResponse> ListOrganizationUsageEventsAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
            string? sources = default,
            string? operations = default,
            string? modelTiers = default,
            string? sessionId = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出组织用量事件<br/>
        /// 分页获取指定组织下所有成员的聚合 Token 用量记录。返回结构与成员用量事件接口一致。<br/>
        /// - 部分记录可能**不返回** `userEmail` 或 `modelTier`，集成时请按可选字段处理。<br/>
        /// - 接口默认与成员用量事件接口保持一致，不额外过滤正向 Credits 记录；退款、冲正等负向记录也可能返回。<br/>
        /// - `nextToken` 为空时不返回，表示已到最后一页。<br/>
        /// - 金额字段（`cost`、`originalCost`）单位为美元（USD）。
        /// </summary>
        /// <param name="organizationId"></param>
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
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListOrganizationUsageEventsResponse>> ListOrganizationUsageEventsAsResponseAsync(
            string organizationId,
            string? startDate = default,
            string? endDate = default,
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