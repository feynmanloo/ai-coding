
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 由 https://docs.qoder.com/zh/account/teams/openapi.md 及其子页面整理生成（原始 markdown 见 docs/qoder/raw/）。<br/>
    /// 官方未提供 OpenAPI 文件，本规范为人工转换，如与原文冲突以原文为准。<br/>
    /// - 认证：`Authorization: Bearer &lt;api_key&gt;`，Key 与组织绑定，只能访问该组织数据。<br/>
    /// - 字段命名 lowerCamelCase；时间为 ISO 8601（RFC 3339），部分接口支持 Unix 毫秒。<br/>
    /// - 列表接口使用游标分页：`maxResults`（默认 20，上限 100）+ `nextToken`；响应 `nextToken` 省略或为空表示无更多数据；不保证返回 totalCount。<br/>
    /// - 错误：非 2xx，响应体 `{requestId, code, message, details}`，`code` 为字符串；HTTP 状态与 code 组合以实际响应为准。<br/>
    /// If no httpClient is provided, a new one will be created.<br/>
    /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
    /// </summary>
    public partial interface IQoderAdminClient : global::System.IDisposable
    {
        /// <summary>
        /// The HttpClient instance.
        /// </summary>
        public global::System.Net.Http.HttpClient HttpClient { get; }

        /// <summary>
        /// The base URL for the API.
        /// </summary>
        public System.Uri? BaseUri { get; }

        /// <summary>
        /// The authorizations to use for the requests.
        /// </summary>
        public global::System.Collections.Generic.List<global::Qoder.Admin.EndPointAuthorization> Authorizations { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the response content should be read as a string.
        /// True by default in debug builds, false otherwise.
        /// When false, successful responses are deserialized directly from the response stream for better performance.
        /// Error responses are always read as strings regardless of this setting,
        /// ensuring <see cref="ApiException.ResponseBody"/> is populated.
        /// </summary>
        public bool ReadResponseAsString { get; set; }
        /// <summary>
        /// Client-wide request defaults such as headers, query parameters, retries, and timeout.
        /// </summary>
        public global::Qoder.Admin.AutoSDKClientOptions Options { get; }


        /// <summary>
        ///
        /// </summary>
        global::System.Text.Json.Serialization.JsonSerializerContext JsonSerializerContext { get; set; }


        /// <summary>
        ///
        /// </summary>
        public AiCodeMetricsClient AiCodeMetrics { get; }

        /// <summary>
        ///
        /// </summary>
        public BillingGroupsClient BillingGroups { get; }

        /// <summary>
        ///
        /// </summary>
        public EnterpriseMarketClient EnterpriseMarket { get; }

        /// <summary>
        ///
        /// </summary>
        public GroupsClient Groups { get; }

        /// <summary>
        ///
        /// </summary>
        public MembersClient Members { get; }

        /// <summary>
        ///
        /// </summary>
        public ModelsClient Models { get; }

        /// <summary>
        ///
        /// </summary>
        public PublicClient Public { get; }

        /// <summary>
        ///
        /// </summary>
        public ServiceAccountsClient ServiceAccounts { get; }

        /// <summary>
        ///
        /// </summary>
        public UsageClient Usage { get; }

    }
}