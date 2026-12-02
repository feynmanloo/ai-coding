#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 更新 MCP 服务端配置<br/>
        /// 仅支持自建连接器。修改后建议调用 `GET /connectors/{connectorRef}/gateway` 确认路由解析结果。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorMcpResponse2>> UpdateConnectorMcpAsync(
            string enterpriseId,
            string connectorRef,

            global::WorkBuddy.Admin.UpdateConnectorMcpRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新 MCP 服务端配置<br/>
        /// 仅支持自建连接器。修改后建议调用 `GET /connectors/{connectorRef}/gateway` 确认路由解析结果。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorMcpResponse2>>> UpdateConnectorMcpAsResponseAsync(
            string enterpriseId,
            string connectorRef,

            global::WorkBuddy.Admin.UpdateConnectorMcpRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新 MCP 服务端配置<br/>
        /// 仅支持自建连接器。修改后建议调用 `GET /connectors/{connectorRef}/gateway` 确认路由解析结果。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="mcp"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorMcpResponse2>> UpdateConnectorMcpAsync(
            string enterpriseId,
            string connectorRef,
            global::WorkBuddy.Admin.ConnectorMCPInput mcp,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}