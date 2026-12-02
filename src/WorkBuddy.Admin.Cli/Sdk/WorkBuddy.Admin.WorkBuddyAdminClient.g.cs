
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// ## 调用方约束<br/>
    /// 本文档涉及的**所有 OpenAPI 接口仅支持 admin 开发平台创建的企业级应用（应用身份）调用**，**不支持个人 API Key 调用**。<br/>
    /// 个人 API Key 调用任意接口会返回 **401 Authorization Required**。<br/>
    /// &gt; 例外：v5.40.0 新增的「连接器管理」域，个人 API Key / 个人登录调用由鉴权中间件拒绝，返回 **403 Forbidden**。<br/>
    /// ### API 分类（13 大域）<br/>
    /// | 域 | 路径前缀 | 说明 |<br/>
    /// |---|---|---|<br/>
    /// | 成员管理 | `/enterprises/{enterpriseId}/users/...`、`/enterprises/{enterpriseId}/openapi/members/...` | 企业成员增删改查、密码修改、成员添加与撤销 |<br/>
    /// | 企业管理 | `/enterprises/{enterpriseId}/info`、`/enterprises/{enterpriseId}/license`、`/enterprises/{enterpriseId}/metrics/download_url` | 企业基础信息、License 席位信息、指标下载地址 |<br/>
    /// | 监控指标 | `/enterprises/{enterpriseId}/metrics`、`/enterprises/{enterpriseId}/dashboard/...` | 活跃 / 对话 / 补全 / 代码生成分析、成员数据看板 |<br/>
    /// | License 管理 | `/enterprises/{enterpriseId}/openapi/license/...` | License 概览、成员授权状态查询、授权发放与撤销 |<br/>
    /// | 用量管理 | `/enterprises/{enterpriseId}/openapi/usage/...` | 额度周期、默认额度、成员与部门额度调整、用量明细 |<br/>
    /// | 模型管理 | `/enterprises/{enterpriseId}/openapi/models/...` | 内置 / 自定义模型同套接口；`source` 字段区分来源 |<br/>
    /// | 用户组管理 | `/enterprises/{enterpriseId}/openapi/groups/...` | 用户组增删改查 + 成员维度增删 |<br/>
    /// | 技能管理 | `/enterprises/{enterpriseId}/openapi/skills/...`、`/enterprises/{enterpriseId}/openapi/skill-categories/...` | 技能增删改查、启停、可见性 + 分类管理 |<br/>
    /// | 专家管理 | `/enterprises/{enterpriseId}/openapi/experts/...`、`/enterprises/{enterpriseId}/openapi/expert-categories/...` | 专家增删改查、启停、可见性 + 分类管理 |<br/>
    /// | 日志管理 | `/enterprises/{enterpriseId}/openapi/session-logs/...` | 对话日志列表查询、详情查询、采集设置查询与更新。该域接口后续将逐步下线，建议新接入优先使用「可观测」域，详见下方「迁移建议」 |<br/>
    /// | 可观测 | `/enterprises/{enterpriseId}/openapi/observability/...` | 实时监控指标汇总 / 时序 / 聚合记录；会话追踪对话 Trace 列表 / 详情 / 批量导出、统计卡片、会话列表查询（可查询近 30 天内数据，单次跨度不超过 7 天） |<br/>
    /// | 资源管理 | `/enterprises/{enterpriseId}/openapi/resources/...` | 企业资源额度概览（积分与席位），用于余额预警与充值决策 |<br/>
    /// | 连接器管理 | `/enterprises/{enterpriseId}/openapi/connectors/...`、`/enterprises/{enterpriseId}/openapi/connector-policies/...` | 连接器增删改查、启停、可见范围、认证凭证、MCP 与 Gateway 配置、下发策略与成员生效权限 |<br/>
    /// ### 迁移建议：日志管理（对话日志）<br/>
    /// 对话记录详情后续将统一在管理后台「可观测中心」查看，「日志管理 → 对话日志」功能后期会逐步下线。<br/>
    /// 与之对应，「日志管理」域的 OpenAPI 接口（`/enterprises/{enterpriseId}/openapi/session-logs/...`）后期也将下线，<br/>
    /// 目前仍可正常使用。建议新接入直接使用「可观测」域的会话追踪接口，已接入的调用方可结合自身节奏逐步迁移，对应关系如下：<br/>
    /// | 日志管理接口 | 建议使用的可观测接口 |<br/>
    /// |---|---|<br/>
    /// | 筛选对话日志列表 `POST /openapi/session-logs/query` | 查询对话 Trace 列表 `POST /openapi/observability/traces/query`；按会话维度查询可使用「查询会话列表」`POST /openapi/observability/sessions/query` |<br/>
    /// | 查询对话日志详情 `GET /openapi/session-logs/{conversationRequestId}` | 查询对话 Trace 详情 `POST /openapi/observability/traces/detail`；批量获取可使用「批量导出对话 Trace 详情」`POST /openapi/observability/traces/export` |<br/>
    /// | 查询对话日志设置 `GET /openapi/session-logs/settings` | 无对应 OpenAPI：会话追踪由企业超管在管理后台「可观测中心」确认开启 |<br/>
    /// | 更新对话日志设置 `POST /openapi/session-logs/settings/update` | 同上 |<br/>
    /// 迁移注意事项：<br/>
    /// - 可观测域会话追踪接口要求企业超管已在管理后台确认开启会话追踪，否则返回 403；<br/>
    /// - 可观测域接口可查询**近 30 天内**的数据，**单次查询时间跨度不超过 7 天**，时间参数为 Unix 秒；查询更早时段时请按 7 天以内的时间窗分段查询；<br/>
    /// - 查询单条对话详情时，请先通过「查询对话 Trace 列表」获取该 Trace 的开始时间（`startTimeMs`）与耗时（`durationMs`），再据此传入开始 / 结束时间。不传时间窗时仅查询近 7 天，7 天前的 Trace 必须传入时间窗才能查到；时间窗越贴近 Trace 自身，查询越快；<br/>
    /// - 列表每页最多 50 条，其余约束以各接口说明为准；<br/>
    /// - 可观测域接口暂不支持私有化部署，私有化客户如有对话记录查询需求请联系对接人。<br/>
    /// ### 适用版本<br/>
    /// - **全版本通用**：cn / i18n / exclusive / i18n-exclusive / enterprise<br/>
    /// - **非旗舰版**：仅 exclusive / i18n-exclusive / enterprise。SaaS 版调用返回 `EDITION_NOT_SUPPORTED`。典型接口：批量添加企业成员（旗舰版通过 IdP 同步管理）<br/>
    /// ### 跨企业隔离<br/>
    /// 所有接口按 `enterpriseId` 维度做硬隔离。使用 A 企业的应用身份调用 B 企业资源，会在中间件层返回错误。<br/>
    /// ### 模型资源<br/>
    /// 内置与自定义模型通过统一资源接口（查询 / 启停 / 可见性）管理，由 `source` 字段（`builtin` / `custom`）区分来源；新增 / 删除自定义模型走 `/openapi/models/custom` 路径，内置模型不涉及新增 / 删除。<br/>
    /// 注意：`/openapi/models/available`（查询用户可用模型）为独立接口，其响应沿用 `modelType` 字段区分来源（取值同为 `builtin` / `custom`），与统一接口的 `source` 语义一致但字段名不同。<br/>
    /// ## 服务地址<br/>
    /// | 版本 | Base URL |<br/>
    /// |---|---|<br/>
    /// | 标准版 | `https://api.copilot.tencent.com/api/v1` |<br/>
    /// | 专享版 | `https://{enterpriseId}.copilot.qq.com/api/v1` |<br/>
    /// | 私有化 | `https://{自定义域名}/api/v1` |<br/>
    /// 所有接口路径均在 Base URL 之后拼接。<br/>
    /// ## 认证<br/>
    /// ### 创建 API Key<br/>
    /// 1. 登录并进入【管理后台】<br/>
    /// 2. 左侧菜单选择【开放与集成】→【开放平台】<br/>
    /// 3. 点击【创建应用】，按提示填写应用信息完成创建。<br/>
    ///    ![](https://acc-1258344699.cos.ap-guangzhou.myqcloud.com/web/website/assets/api-overview-auth-create-app.png)<br/>
    /// 4. 创建成功后，页面会展示 Client ID 与 Client Secret。**Client Secret 仅在创建时显示一次，请妥善保存**；如遗失需重置秘钥。<br/>
    ///    ![](https://acc-1258344699.cos.ap-guangzhou.myqcloud.com/web/website/assets/api-overview-auth-app-created.png)<br/>
    /// 5. 在应用列表中点击目标应用，进入应用详情页。<br/>
    /// 6. 在应用详情页的【API Keys】卡片中，点击【生成 Key】。<br/>
    ///    ![](https://acc-1258344699.cos.ap-guangzhou.myqcloud.com/web/website/assets/api-overview-auth-generate-key.png)<br/>
    /// 7. 保存生成的以 `pt_` 开头的 API Key（仅创建时可见）。<br/>
    /// ### 请求头<br/>
    /// ```<br/>
    /// Authorization: Bearer pt_xxxxxxxxxxxxxxxx<br/>
    /// ```<br/>
    /// ## 响应格式<br/>
    /// #### 成功<br/>
    /// ```json<br/>
    /// {<br/>
    ///   "code": 0,<br/>
    ///   "msg": "OK",<br/>
    ///   "requestId": "5845e704-6592-4377-8f0e-ba62a7c0dc6d",<br/>
    ///   "data": { ... }<br/>
    /// }<br/>
    /// ```<br/>
    /// #### 业务错误<br/>
    /// ```json<br/>
    /// {<br/>
    ///   "code": 10001,<br/>
    ///   "msg": "10001:source is required, must be \"builtin\" or \"custom\"",<br/>
    ///   "requestId": "xxx"<br/>
    /// }<br/>
    /// ```<br/>
    /// #### Token 无效<br/>
    /// ```json<br/>
    /// {"error": "invalid_token", "error_description": "invalid or expired token"}<br/>
    /// ```<br/>
    /// #### 未携带 Authorization<br/>
    /// HTTP 401，Content-Type 为 `text/html`，由网关直接返回。<br/>
    /// ## 错误码<br/>
    /// | code | 含义 | HTTP |<br/>
    /// |---|---|---|<br/>
    /// | `0` | 成功 | 200 |<br/>
    /// | `10000` | 内部错误 / 依赖服务错 | 500 |<br/>
    /// | `10001` | 参数缺失或校验失败 | 400 |<br/>
    /// | `10067` | 企业查询失败（`enterpriseId` 不存在或无访问权限） | 400 |<br/>
    /// | `12501–12504` | API Key 名称类校验错 | 400 |<br/>
    /// | `12505` | `enterpriseId` 非法 | 400 |<br/>
    /// | `17201` | AI 资产不存在（Skill / Expert 找不到） | 404 |<br/>
    /// | `17202` | 资产名重复 | 400 |<br/>
    /// | `17203` | 版本号非法 | 400 |<br/>
    /// | `17204` | 状态非法 | 400 |<br/>
    /// | `17211` | 分类不存在 | 404 |<br/>
    /// | `17212` | 分类下仍有资产，不能删除 | 400 |<br/>
    /// | `17213` | 分类数量超限 | 400 |<br/>
    /// | `17214` | 分类名重复 | 400 |<br/>
    /// | `17221–17223` | 策略相关错 | 400 |<br/>
    /// | `17231–17233` | 上传相关错 | 400 |<br/>
    /// | `17241` | 可见范围数量超限 | 400 |<br/>
    /// | `17251–17252` | 归属权限相关 | 403 |<br/>
    /// | `17261` | Expert 配置非法 | 400 |<br/>
    /// ### 字符串错误码<br/>
    /// 部分接口通过 msg 前缀返回字符串错误码：<br/>
    /// | 字符串码 | 含义 |<br/>
    /// |---|---|<br/>
    /// | `EDITION_NOT_SUPPORTED` | 当前版本不支持本接口 |<br/>
    /// | `INVALID_BATCH_SIZE` | 批量数量超限 |<br/>
    /// | `ACCOUNT_EXISTS` | 用户名或邮箱已存在 |<br/>
    /// | `ACCOUNT_INVALID` | 账号格式非法 |<br/>
    /// | `ACCOUNT_FAILED` | 下游 Keycloak 操作失败 |<br/>
    /// | `REALM_NOT_ISOLATED` | SSO 企业禁止通过本接口添加成员 |<br/>
    /// If no httpClient is provided, a new one will be created.<br/>
    /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
    /// </summary>
    public sealed partial class WorkBuddyAdminClient : global::WorkBuddy.Admin.IWorkBuddyAdminClient, global::System.IDisposable
    {
        /// <summary>
        ///
        /// </summary>
        public const string DefaultBaseUrl = "https://api.copilot.tencent.com/api/v1";

        private bool _disposeHttpClient = true;

        /// <inheritdoc/>
        public global::System.Net.Http.HttpClient HttpClient { get; }

        /// <inheritdoc/>
        public System.Uri? BaseUri => HttpClient.BaseAddress;

        /// <inheritdoc/>
        public global::System.Collections.Generic.List<global::WorkBuddy.Admin.EndPointAuthorization> Authorizations { get; }

        /// <inheritdoc/>
        public bool ReadResponseAsString { get; set; }
#if DEBUG
            = true;
#endif

        /// <inheritdoc/>
        public global::WorkBuddy.Admin.AutoSDKClientOptions Options { get; }

        internal global::System.Lazy<global::System.Text.Json.Serialization.JsonSerializerContext> JsonSerializerContextProvider { get; set; } = new(() => global::WorkBuddy.Admin.SourceGenerationContext.Default);

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.Serialization.JsonSerializerContext JsonSerializerContext
        {
            get => JsonSerializerContextProvider.Value;
            set => JsonSerializerContextProvider = new(() => value);
        }


        /// <summary>
        /// 连接器与下发策略.
        /// </summary>
        public ConnectorsClient Connectors => new ConnectorsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
        };

        /// <summary>
        /// 企业基础信息与 License / 指标下载.
        /// </summary>
        public EnterpriseClient Enterprise => new EnterpriseClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
        };

        /// <summary>
        /// 专家与专家分类.
        /// </summary>
        public ExpertsClient Experts => new ExpertsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
        };

        /// <summary>
        /// 用户组与组成员.
        /// </summary>
        public GroupsClient Groups => new GroupsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
        };

        /// <summary>
        /// 企业 License 概览与成员授权.
        /// </summary>
        public LicenseClient License => new LicenseClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
        };

        /// <summary>
        /// 企业成员（legacy /users 与 /openapi/members 两套路径）.
        /// </summary>
        public MembersClient Members => new MembersClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
        };

        /// <summary>
        /// 企业指标旧看板与仪表盘分析.
        /// </summary>
        public MetricsClient Metrics => new MetricsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
        };

        /// <summary>
        /// 内置 / 自定义 / 统一模型.
        /// </summary>
        public ModelsClient Models => new ModelsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
        };

        /// <summary>
        /// 可观测（Trace / 会话 / 指标）.
        /// </summary>
        public ObservabilityClient Observability => new ObservabilityClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
        };

        /// <summary>
        /// 企业资源额度概览.
        /// </summary>
        public ResourcesClient Resources => new ResourcesClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
        };

        /// <summary>
        /// 对话日志（已废弃，新应用 observability）.
        /// </summary>
        public SessionLogsClient SessionLogs => new SessionLogsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
        };

        /// <summary>
        /// 技能与技能分类.
        /// </summary>
        public SkillsClient Skills => new SkillsClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
        };

        /// <summary>
        /// 企业额度与成员用量.
        /// </summary>
        public UsageClient Usage => new UsageClient(HttpClient, baseUri: null, authorizations: Authorizations, options: Options)
        {
            ReadResponseAsString = ReadResponseAsString,
            JsonSerializerContextProvider = JsonSerializerContextProvider,
        };

        /// <summary>
        /// Creates a new instance of the WorkBuddyAdminClient.
        /// If no httpClient is provided, a new one will be created.
        /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
        /// </summary>
        /// <param name="httpClient">The HttpClient instance. If not provided, a new one will be created.</param>
        /// <param name="baseUri">The base URL for the API. If not provided, the default baseUri from OpenAPI spec will be used.</param>
        /// <param name="authorizations">The authorizations to use for the requests.</param>
        /// <param name="disposeHttpClient">Dispose the HttpClient when the instance is disposed. True by default.</param>
        public WorkBuddyAdminClient(
            global::System.Net.Http.HttpClient? httpClient = null,
            global::System.Uri? baseUri = null,
            global::System.Collections.Generic.List<global::WorkBuddy.Admin.EndPointAuthorization>? authorizations = null,
            bool disposeHttpClient = true) : this(
                httpClient,
                baseUri,
                authorizations,
                options: null,
                disposeHttpClient: disposeHttpClient)
        {
        }

        /// <summary>
        /// Creates a new instance of the WorkBuddyAdminClient with explicit options but no base URL override.
        /// Skips passing <c>baseUri</c> so the default base URL from the OpenAPI spec applies.
        /// </summary>
        /// <param name="httpClient">The HttpClient instance. If not provided, a new one will be created.</param>
        /// <param name="authorizations">The authorizations to use for the requests.</param>
        /// <param name="options">Client-wide request defaults such as headers, query parameters, retries, and timeout.</param>
        /// <param name="disposeHttpClient">Dispose the HttpClient when the instance is disposed. True by default.</param>
        public WorkBuddyAdminClient(
            global::System.Net.Http.HttpClient? httpClient,
            global::System.Collections.Generic.List<global::WorkBuddy.Admin.EndPointAuthorization>? authorizations,
            global::WorkBuddy.Admin.AutoSDKClientOptions? options,
            bool disposeHttpClient = true) : this(
                httpClient,
                baseUri: null,
                authorizations,
                options,
                disposeHttpClient: disposeHttpClient)
        {
        }

        /// <summary>
        /// Creates a new instance of the WorkBuddyAdminClient.
        /// If no httpClient is provided, a new one will be created.
        /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
        /// </summary>
        /// <param name="httpClient">The HttpClient instance. If not provided, a new one will be created.</param>
        /// <param name="baseUri">The base URL for the API. If not provided, the default baseUri from OpenAPI spec will be used.</param>
        /// <param name="authorizations">The authorizations to use for the requests.</param>
        /// <param name="options">Client-wide request defaults such as headers, query parameters, retries, and timeout.</param>
        /// <param name="disposeHttpClient">Dispose the HttpClient when the instance is disposed. True by default.</param>
        public WorkBuddyAdminClient(
            global::System.Net.Http.HttpClient? httpClient,
            global::System.Uri? baseUri,
            global::System.Collections.Generic.List<global::WorkBuddy.Admin.EndPointAuthorization>? authorizations,
            global::WorkBuddy.Admin.AutoSDKClientOptions? options,
            bool disposeHttpClient = true)
        {

            HttpClient = httpClient ?? new global::System.Net.Http.HttpClient();
            HttpClient.BaseAddress ??= baseUri ?? new global::System.Uri(DefaultBaseUrl);
            Authorizations = authorizations ?? new global::System.Collections.Generic.List<global::WorkBuddy.Admin.EndPointAuthorization>();
            Options = options ?? new global::WorkBuddy.Admin.AutoSDKClientOptions();
            _disposeHttpClient = disposeHttpClient;

            Initialized(HttpClient);
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (_disposeHttpClient)
            {
                HttpClient.Dispose();
            }
        }

        partial void Initialized(
            global::System.Net.Http.HttpClient client);
        partial void PrepareArguments(
            global::System.Net.Http.HttpClient client);
        partial void PrepareRequest(
            global::System.Net.Http.HttpClient client,
            global::System.Net.Http.HttpRequestMessage request);
        partial void ProcessResponse(
            global::System.Net.Http.HttpClient client,
            global::System.Net.Http.HttpResponseMessage response);
        partial void ProcessResponseContent(
            global::System.Net.Http.HttpClient client,
            global::System.Net.Http.HttpResponseMessage response,
            ref string content);
    }
}