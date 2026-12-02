#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 注册Connector<br/>
        /// 通过 JSON 注册 Connector（不上传 ZIP）。集合 `type` 必须为 connector。不接收 OAuth 凭据或认证配置。<br/>
        /// - `config` 必须包含且仅包含一个 server；所选协议、URL 及运行方式需符合当前产品的连接配置规则。<br/>
        /// - 省略 `distribution` 时默认 `scope=none`、`clientPolicy=configurable`。<br/>
        /// - 名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionEnvelope> CreateConnectorInCollectionAsync(
            string organizationId,
            string collectionId,

            global::Qoder.Admin.CreateConnectorInCollectionRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 注册Connector<br/>
        /// 通过 JSON 注册 Connector（不上传 ZIP）。集合 `type` 必须为 connector。不接收 OAuth 凭据或认证配置。<br/>
        /// - `config` 必须包含且仅包含一个 server；所选协议、URL 及运行方式需符合当前产品的连接配置规则。<br/>
        /// - 省略 `distribution` 时默认 `scope=none`、`clientPolicy=configurable`。<br/>
        /// - 名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtensionEnvelope>> CreateConnectorInCollectionAsResponseAsync(
            string organizationId,
            string collectionId,

            global::Qoder.Admin.CreateConnectorInCollectionRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 注册Connector<br/>
        /// 通过 JSON 注册 Connector（不上传 ZIP）。集合 `type` 必须为 connector。不接收 OAuth 凭据或认证配置。<br/>
        /// - `config` 必须包含且仅包含一个 server；所选协议、URL 及运行方式需符合当前产品的连接配置规则。<br/>
        /// - 省略 `distribution` 时默认 `scope=none`、`clientPolicy=configurable`。<br/>
        /// - 名称冲突返回 409。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="name">
        /// 连接器程序标识，最多 128 个 UTF-8 字节；仅支持小写字母、数字，以及分隔这些字符段的单个连字符（例如 docs-search），不允许开头、结尾或连续的连字符。展示名称使用 displayName。
        /// </param>
        /// <param name="displayName">
        /// 显示名称。
        /// </param>
        /// <param name="description">
        /// 描述。
        /// </param>
        /// <param name="categoryId">
        /// 企业分类ID，省略时不指定分类。
        /// </param>
        /// <param name="config">
        /// Connector 可公开的连接配置。仅接受列出的连接字段，不接受 OAuth 凭据或认证配置。
        /// </param>
        /// <param name="distribution">
        /// 内容的下发范围和客户端启用策略。新上传或注册时省略则默认 scope=none、clientPolicy=configurable。
        /// </param>
        /// <param name="changeNote">
        /// 变更说明，最多 1024 个 UTF-8 字节。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionEnvelope> CreateConnectorInCollectionAsync(
            string organizationId,
            string collectionId,
            string name,
            string displayName,
            global::Qoder.Admin.MarketConnectorConfig config,
            string? description = default,
            string? categoryId = default,
            global::Qoder.Admin.MarketDistribution? distribution = default,
            string? changeNote = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}