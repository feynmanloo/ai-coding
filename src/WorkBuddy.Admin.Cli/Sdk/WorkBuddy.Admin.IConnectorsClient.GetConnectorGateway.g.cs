#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 查询 Gateway 网关配置<br/>
        /// 仅自定义连接器可查；未配置 `gateway_config` 时返回 404。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorGatewayResponse2>> GetConnectorGatewayAsync(
            string enterpriseId,
            string connectorRef,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询 Gateway 网关配置<br/>
        /// 仅自定义连接器可查；未配置 `gateway_config` 时返回 404。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetConnectorGatewayResponse2>>> GetConnectorGatewayAsResponseAsync(
            string enterpriseId,
            string connectorRef,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}