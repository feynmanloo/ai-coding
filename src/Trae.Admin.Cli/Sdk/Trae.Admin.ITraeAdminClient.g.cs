
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 由 https://docs.trae.cn/llms.txt「API 参考」小节的页面整理生成（原始 markdown 见 docs/trae/raw/）。<br/>
    /// 官方未提供 OpenAPI 文件，本规范为人工转换，如与原文冲突以原文为准。<br/>
    /// - 仅向订阅旗舰版套餐的企业开放。<br/>
    /// - 鉴权：先用应用凭据 `app_id`/`app_secret` 调用 `POST /openapi/v1/auth/token` 获取 `access_token`（默认 7200 秒有效），<br/>
    ///   再在业务接口请求头携带 `Authorization: Bearer {access_token}`。令牌过期返回 `code` 1002，需重新获取。<br/>
    ///   应用凭据按权限 scope 授权（如 `users:read`、`departments:write`、`quota:write`、`statistics:read`、`audit:read`），<br/>
    ///   每个操作所需权限见 `x-trae-permission`。<br/>
    /// - 所有响应为统一信封 `{code, message, request_id, data}`，`code` 为 0 表示成功。<br/>
    ///   **除限流（HTTP 429）外，文档未约定错误时的 HTTP 状态，业务错误可能以 HTTP 200 + `code != 0` 返回，调用方必须检查 `code`。**<br/>
    /// - 分页接口使用 `page`/`page_size` 请求参数，响应 `data` 为 `{items, pagination}`。<br/>
    /// - 频率限制：读接口默认 ≤ 5 QPS，写接口 ≤ 3 QPS；超限返回 HTTP 429、`code` 64290 与 `Retry-After` 响应头。<br/>
    /// If no httpClient is provided, a new one will be created.<br/>
    /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
    /// </summary>
    public partial interface ITraeAdminClient : global::System.IDisposable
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
        public global::System.Collections.Generic.List<global::Trae.Admin.EndPointAuthorization> Authorizations { get; }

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
        public global::Trae.Admin.AutoSDKClientOptions Options { get; }


        /// <summary>
        ///
        /// </summary>
        global::System.Text.Json.Serialization.JsonSerializerContext JsonSerializerContext { get; set; }


        /// <summary>
        ///
        /// </summary>
        public AuditClient Audit { get; }

        /// <summary>
        ///
        /// </summary>
        public AuthClient Auth { get; }

        /// <summary>
        ///
        /// </summary>
        public DepartmentsClient Departments { get; }

        /// <summary>
        ///
        /// </summary>
        public StatisticsClient Statistics { get; }

        /// <summary>
        ///
        /// </summary>
        public UsageClient Usage { get; }

        /// <summary>
        ///
        /// </summary>
        public UsersClient Users { get; }

    }
}