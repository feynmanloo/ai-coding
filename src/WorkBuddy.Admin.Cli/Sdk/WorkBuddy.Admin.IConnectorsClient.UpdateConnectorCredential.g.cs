#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 更新 / 轮换凭证<br/>
        /// 仅支持自建连接器。只更新显式传入的非空字段，其余字段保持原值。<br/>
        /// 把查询接口返回的脱敏占位符（`********`）原样回传表示「该字段不修改」，不会覆盖已有凭据。<br/>
        /// 日志与审计仅记录「发生了轮换」，不记录任何凭据值。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorCredentialResponse2>> UpdateConnectorCredentialAsync(
            string enterpriseId,
            string connectorRef,

            global::WorkBuddy.Admin.UpdateConnectorCredentialRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新 / 轮换凭证<br/>
        /// 仅支持自建连接器。只更新显式传入的非空字段，其余字段保持原值。<br/>
        /// 把查询接口返回的脱敏占位符（`********`）原样回传表示「该字段不修改」，不会覆盖已有凭据。<br/>
        /// 日志与审计仅记录「发生了轮换」，不记录任何凭据值。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorCredentialResponse2>>> UpdateConnectorCredentialAsResponseAsync(
            string enterpriseId,
            string connectorRef,

            global::WorkBuddy.Admin.UpdateConnectorCredentialRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新 / 轮换凭证<br/>
        /// 仅支持自建连接器。只更新显式传入的非空字段，其余字段保持原值。<br/>
        /// 把查询接口返回的脱敏占位符（`********`）原样回传表示「该字段不修改」，不会覆盖已有凭据。<br/>
        /// 日志与审计仅记录「发生了轮换」，不记录任何凭据值。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="connectorRef"></param>
        /// <param name="credential">
        /// 凭证写入；按连接器 authType 只填对应字段，未填字段保持原值。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateConnectorCredentialResponse2>> UpdateConnectorCredentialAsync(
            string enterpriseId,
            string connectorRef,
            global::WorkBuddy.Admin.ConnectorCredentialInput credential,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}