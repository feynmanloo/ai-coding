#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 更新内容元信息<br/>
        /// 至少提供 `displayName`、`description`、`categoryId` 或 `config` 之一。<br/>
        /// - 更新 Connector 时必须传 `expectedRevision`（先获取详情，取其中的 `revision`）；缺少时返回 400，revision 冲突返回 409。Plugin 和 Skill 不得传入该参数。<br/>
        /// - `config` 仅 Connector 支持，不接受 OAuth 凭据或认证配置。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionEnvelope> UpdateExtensionMetadataAsync(
            string organizationId,
            string extensionId,

            global::Qoder.Admin.UpdateExtensionMetadataRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新内容元信息<br/>
        /// 至少提供 `displayName`、`description`、`categoryId` 或 `config` 之一。<br/>
        /// - 更新 Connector 时必须传 `expectedRevision`（先获取详情，取其中的 `revision`）；缺少时返回 400，revision 冲突返回 409。Plugin 和 Skill 不得传入该参数。<br/>
        /// - `config` 仅 Connector 支持，不接受 OAuth 凭据或认证配置。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtensionEnvelope>> UpdateExtensionMetadataAsResponseAsync(
            string organizationId,
            string extensionId,

            global::Qoder.Admin.UpdateExtensionMetadataRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新内容元信息<br/>
        /// 至少提供 `displayName`、`description`、`categoryId` 或 `config` 之一。<br/>
        /// - 更新 Connector 时必须传 `expectedRevision`（先获取详情，取其中的 `revision`）；缺少时返回 400，revision 冲突返回 409。Plugin 和 Skill 不得传入该参数。<br/>
        /// - `config` 仅 Connector 支持，不接受 OAuth 凭据或认证配置。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="displayName">
        /// 显示名称。
        /// </param>
        /// <param name="description">
        /// 描述。
        /// </param>
        /// <param name="categoryId">
        /// 分类ID；null 清除分类；省略保留原分类。
        /// </param>
        /// <param name="config">
        /// Connector 可公开的连接配置。仅接受列出的连接字段，不接受 OAuth 凭据或认证配置。
        /// </param>
        /// <param name="expectedRevision">
        /// Connector 更新必填，取详情中的 revision 且至少为 1；Plugin 和 Skill 不得传入。
        /// </param>
        /// <param name="changeNote">
        /// 变更说明，最多 1024 个 UTF-8 字节。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionEnvelope> UpdateExtensionMetadataAsync(
            string organizationId,
            string extensionId,
            string? displayName = default,
            string? description = default,
            string? categoryId = default,
            global::Qoder.Admin.MarketConnectorConfig? config = default,
            long? expectedRevision = default,
            string? changeNote = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}