#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 更新自建连接器<br/>
        /// 仅支持自建连接器；内置连接器调用返回 `20007`（OperationNotAllowed）。<br/>
        /// 标识 `name` 不可修改。未传字段保持原值（服务端读后合并），<br/>
        /// 并发更新同一连接器时后写覆盖先写。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorResponse2>> UpdateConnectorAsync(
            string enterpriseId,
            string connectorRef,

            global::WorkBuddy.Admin.UpdateConnectorRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新自建连接器<br/>
        /// 仅支持自建连接器；内置连接器调用返回 `20007`（OperationNotAllowed）。<br/>
        /// 标识 `name` 不可修改。未传字段保持原值（服务端读后合并），<br/>
        /// 并发更新同一连接器时后写覆盖先写。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorResponse2>>> UpdateConnectorAsResponseAsync(
            string enterpriseId,
            string connectorRef,

            global::WorkBuddy.Admin.UpdateConnectorRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新自建连接器<br/>
        /// 仅支持自建连接器；内置连接器调用返回 `20007`（OperationNotAllowed）。<br/>
        /// 标识 `name` 不可修改。未传字段保持原值（服务端读后合并），<br/>
        /// 并发更新同一连接器时后写覆盖先写。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="displayName"></param>
        /// <param name="description"></param>
        /// <param name="iconUrl"></param>
        /// <param name="prompt"></param>
        /// <param name="credential">
        /// 凭证写入；按连接器 authType 只填对应字段，未填字段保持原值。
        /// </param>
        /// <param name="mcp"></param>
        /// <param name="gateway"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorResponse2>> UpdateConnectorAsync(
            string enterpriseId,
            string connectorRef,
            string? displayName = default,
            string? description = default,
            string? iconUrl = default,
            string? prompt = default,
            global::WorkBuddy.Admin.ConnectorCredentialInput? credential = default,
            global::WorkBuddy.Admin.ConnectorMCPInput? mcp = default,
            global::WorkBuddy.Admin.ConnectorGatewayInput? gateway = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}