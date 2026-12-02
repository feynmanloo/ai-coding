#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 创建自建连接器<br/>
        /// 创建企业自建连接器。`name` 为企业内唯一标识，创建后不可修改；<br/>
        /// `authType` 决定 `credential` 需要填写的字段。创建结果与后台控制台列表 / 详情一致。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateConnectorResponse2>> CreateConnectorAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.CreateConnectorRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建自建连接器<br/>
        /// 创建企业自建连接器。`name` 为企业内唯一标识，创建后不可修改；<br/>
        /// `authType` 决定 `credential` 需要填写的字段。创建结果与后台控制台列表 / 详情一致。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateConnectorResponse2>>> CreateConnectorAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.CreateConnectorRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建自建连接器<br/>
        /// 创建企业自建连接器。`name` 为企业内唯一标识，创建后不可修改；<br/>
        /// `authType` 决定 `credential` 需要填写的字段。创建结果与后台控制台列表 / 详情一致。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="name">
        /// Example: my_crm
        /// </param>
        /// <param name="displayName"></param>
        /// <param name="description"></param>
        /// <param name="iconUrl"></param>
        /// <param name="prompt"></param>
        /// <param name="authType"></param>
        /// <param name="credential">
        /// 凭证写入；按连接器 authType 只填对应字段，未填字段保持原值。
        /// </param>
        /// <param name="mcp"></param>
        /// <param name="gateway"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateConnectorResponse2>> CreateConnectorAsync(
            string enterpriseId,
            string name,
            global::WorkBuddy.Admin.CreateConnectorRequestAuthType authType,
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