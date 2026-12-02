#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 批量启用 / 禁用连接器<br/>
        /// 单次最多 100 个。逐项返回失败原因，部分成功时 `succeeded` 与 `failed` 同时存在。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.BatchToggleConnectorsResponse2>> BatchToggleConnectorsAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.BatchToggleConnectorsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量启用 / 禁用连接器<br/>
        /// 单次最多 100 个。逐项返回失败原因，部分成功时 `succeeded` 与 `failed` 同时存在。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.BatchToggleConnectorsResponse2>>> BatchToggleConnectorsAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.BatchToggleConnectorsRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量启用 / 禁用连接器<br/>
        /// 单次最多 100 个。逐项返回失败原因，部分成功时 `succeeded` 与 `failed` 同时存在。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="enabled"></param>
        /// <param name="items"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.BatchToggleConnectorsResponse2>> BatchToggleConnectorsAsync(
            string enterpriseId,
            bool enabled,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.BatchToggleConnectorsRequestItem> items,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}