#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 启用 / 禁用连接器<br/>
        /// 内置与自建连接器均支持。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ToggleConnectorResponse2>> ToggleConnectorAsync(
            string enterpriseId,
            string connectorRef,

            global::WorkBuddy.Admin.ToggleConnectorRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 启用 / 禁用连接器<br/>
        /// 内置与自建连接器均支持。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ToggleConnectorResponse2>>> ToggleConnectorAsResponseAsync(
            string enterpriseId,
            string connectorRef,

            global::WorkBuddy.Admin.ToggleConnectorRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 启用 / 禁用连接器<br/>
        /// 内置与自建连接器均支持。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="enabled"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ToggleConnectorResponse2>> ToggleConnectorAsync(
            string enterpriseId,
            string connectorRef,
            bool enabled,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}