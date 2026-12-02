
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryUsageMemberDetailResponseDataItem
    {
        /// <summary>
        /// 记录 ID / 事件 ID<br/>
        /// Example: rec-20251201-0001
        /// </summary>
        /// <example>rec-20251201-0001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("recordId")]
        public string? RecordId { get; set; }

        /// <summary>
        /// 请求 ID（来自计量服务）<br/>
        /// Example: req-abc123
        /// </summary>
        /// <example>req-abc123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("requestId")]
        public string? RequestId { get; set; }

        /// <summary>
        /// 事件类型，如 chat.completion、inline.completion<br/>
        /// Example: chat.completion
        /// </summary>
        /// <example>chat.completion</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("eventType")]
        public string? EventType { get; set; }

        /// <summary>
        /// 事件唯一标识<br/>
        /// Example: evt-9f7a
        /// </summary>
        /// <example>evt-9f7a</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("eventId")]
        public string? EventId { get; set; }

        /// <summary>
        /// 消息编号<br/>
        /// Example: msg-001
        /// </summary>
        /// <example>msg-001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("messageId")]
        public string? MessageId { get; set; }

        /// <summary>
        /// 触发 ID<br/>
        /// Example: trg-001
        /// </summary>
        /// <example>trg-001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("triggerId")]
        public string? TriggerId { get; set; }

        /// <summary>
        /// 成员 ID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </summary>
        /// <example>8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 成员姓名<br/>
        /// Example: 张三
        /// </summary>
        /// <example>张三</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userName")]
        public string? UserName { get; set; }

        /// <summary>
        /// 部门 ID<br/>
        /// Example: dept-001
        /// </summary>
        /// <example>dept-001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("departmentId")]
        public string? DepartmentId { get; set; }

        /// <summary>
        /// 部门详情，可能为 null
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("departmentInfo")]
        public global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItemDepartmentInfo? DepartmentInfo { get; set; }

        /// <summary>
        /// 模型名称<br/>
        /// Example: hunyuan-pro
        /// </summary>
        /// <example>hunyuan-pro</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelName")]
        public string? ModelName { get; set; }

        /// <summary>
        /// 客户端来源<br/>
        /// Example: vscode
        /// </summary>
        /// <example>vscode</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("client")]
        public string? Client { get; set; }

        /// <summary>
        /// 主体类型：user=成员，app=应用<br/>
        /// Example: user
        /// </summary>
        /// <example>user</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("principalType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryUsageMemberDetailResponseDataItemPrincipalTypeJsonConverter))]
        public global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItemPrincipalType? PrincipalType { get; set; }

        /// <summary>
        /// 应用 ClientID（principalType=app 时有值）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientId")]
        public string? ClientId { get; set; }

        /// <summary>
        /// 使用时间（透传计量服务返回的字符串）<br/>
        /// Example: 2025-12-01 10:23:45
        /// </summary>
        /// <example>2025-12-01 10:23:45</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("usageTime")]
        public string? UsageTime { get; set; }

        /// <summary>
        /// 本条消耗的 credit<br/>
        /// Example: 1.5
        /// </summary>
        /// <example>1.5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("creditConsumed")]
        public float? CreditConsumed { get; set; }

        /// <summary>
        /// 加量包 ID<br/>
        /// Example: pkg-001
        /// </summary>
        /// <example>pkg-001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("packageId")]
        public string? PackageId { get; set; }

        /// <summary>
        /// 消耗类型（如月固定用量 / 加量包）<br/>
        /// Example: monthlyQuota
        /// </summary>
        /// <example>monthlyQuota</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("consumptionType")]
        public string? ConsumptionType { get; set; }

        /// <summary>
        /// 项目 ID（可选，按需返回）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectId")]
        public string? ProjectId { get; set; }

        /// <summary>
        /// 会话 ID（可选，按需返回）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sessionId")]
        public string? SessionId { get; set; }

        /// <summary>
        /// OneID union ID（OneID 租户内用户唯一 ID）。成员被 OneID 接管时返回；企业未接入 OneID、成员未被接管时为空，字段不出现。<br/>
        /// Example: 1486166236373976224
        /// </summary>
        /// <example>1486166236373976224</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidUnionId")]
        public string? OneidUnionId { get; set; }

        /// <summary>
        /// OneID alias ID（企业用户别名 / 自定义 ID，即 OneID 控制台「用户ID」列）。格式随企业形态而异（普通 OneID 企业为 32 位 hex、腾讯企业为英文名、企微企业为 open_userid）；OneID 侧无别名时为空。<br/>
        /// Example: 2e9ab64edad74b8caa31fa5272d7ab67
        /// </summary>
        /// <example>2e9ab64edad74b8caa31fa5272d7ab67</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidAliasId")]
        public string? OneidAliasId { get; set; }

        /// <summary>
        /// OneID 登录用户名。成员被 OneID 接管时返回，否则为空。<br/>
        /// Example: zhangsan
        /// </summary>
        /// <example>zhangsan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidUsername")]
        public string? OneidUsername { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMemberDetailResponseDataItem" /> class.
        /// </summary>
        /// <param name="recordId">
        /// 记录 ID / 事件 ID<br/>
        /// Example: rec-20251201-0001
        /// </param>
        /// <param name="requestId">
        /// 请求 ID（来自计量服务）<br/>
        /// Example: req-abc123
        /// </param>
        /// <param name="eventType">
        /// 事件类型，如 chat.completion、inline.completion<br/>
        /// Example: chat.completion
        /// </param>
        /// <param name="eventId">
        /// 事件唯一标识<br/>
        /// Example: evt-9f7a
        /// </param>
        /// <param name="messageId">
        /// 消息编号<br/>
        /// Example: msg-001
        /// </param>
        /// <param name="triggerId">
        /// 触发 ID<br/>
        /// Example: trg-001
        /// </param>
        /// <param name="userId">
        /// 成员 ID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </param>
        /// <param name="userName">
        /// 成员姓名<br/>
        /// Example: 张三
        /// </param>
        /// <param name="departmentId">
        /// 部门 ID<br/>
        /// Example: dept-001
        /// </param>
        /// <param name="departmentInfo">
        /// 部门详情，可能为 null
        /// </param>
        /// <param name="modelName">
        /// 模型名称<br/>
        /// Example: hunyuan-pro
        /// </param>
        /// <param name="client">
        /// 客户端来源<br/>
        /// Example: vscode
        /// </param>
        /// <param name="principalType">
        /// 主体类型：user=成员，app=应用<br/>
        /// Example: user
        /// </param>
        /// <param name="clientId">
        /// 应用 ClientID（principalType=app 时有值）
        /// </param>
        /// <param name="usageTime">
        /// 使用时间（透传计量服务返回的字符串）<br/>
        /// Example: 2025-12-01 10:23:45
        /// </param>
        /// <param name="creditConsumed">
        /// 本条消耗的 credit<br/>
        /// Example: 1.5
        /// </param>
        /// <param name="packageId">
        /// 加量包 ID<br/>
        /// Example: pkg-001
        /// </param>
        /// <param name="consumptionType">
        /// 消耗类型（如月固定用量 / 加量包）<br/>
        /// Example: monthlyQuota
        /// </param>
        /// <param name="projectId">
        /// 项目 ID（可选，按需返回）
        /// </param>
        /// <param name="sessionId">
        /// 会话 ID（可选，按需返回）
        /// </param>
        /// <param name="oneidUnionId">
        /// OneID union ID（OneID 租户内用户唯一 ID）。成员被 OneID 接管时返回；企业未接入 OneID、成员未被接管时为空，字段不出现。<br/>
        /// Example: 1486166236373976224
        /// </param>
        /// <param name="oneidAliasId">
        /// OneID alias ID（企业用户别名 / 自定义 ID，即 OneID 控制台「用户ID」列）。格式随企业形态而异（普通 OneID 企业为 32 位 hex、腾讯企业为英文名、企微企业为 open_userid）；OneID 侧无别名时为空。<br/>
        /// Example: 2e9ab64edad74b8caa31fa5272d7ab67
        /// </param>
        /// <param name="oneidUsername">
        /// OneID 登录用户名。成员被 OneID 接管时返回，否则为空。<br/>
        /// Example: zhangsan
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryUsageMemberDetailResponseDataItem(
            string? recordId,
            string? requestId,
            string? eventType,
            string? eventId,
            string? messageId,
            string? triggerId,
            string? userId,
            string? userName,
            string? departmentId,
            global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItemDepartmentInfo? departmentInfo,
            string? modelName,
            string? client,
            global::WorkBuddy.Admin.QueryUsageMemberDetailResponseDataItemPrincipalType? principalType,
            string? clientId,
            string? usageTime,
            float? creditConsumed,
            string? packageId,
            string? consumptionType,
            string? projectId,
            string? sessionId,
            string? oneidUnionId,
            string? oneidAliasId,
            string? oneidUsername)
        {
            this.RecordId = recordId;
            this.RequestId = requestId;
            this.EventType = eventType;
            this.EventId = eventId;
            this.MessageId = messageId;
            this.TriggerId = triggerId;
            this.UserId = userId;
            this.UserName = userName;
            this.DepartmentId = departmentId;
            this.DepartmentInfo = departmentInfo;
            this.ModelName = modelName;
            this.Client = client;
            this.PrincipalType = principalType;
            this.ClientId = clientId;
            this.UsageTime = usageTime;
            this.CreditConsumed = creditConsumed;
            this.PackageId = packageId;
            this.ConsumptionType = consumptionType;
            this.ProjectId = projectId;
            this.SessionId = sessionId;
            this.OneidUnionId = oneidUnionId;
            this.OneidAliasId = oneidAliasId;
            this.OneidUsername = oneidUsername;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMemberDetailResponseDataItem" /> class.
        /// </summary>
        public QueryUsageMemberDetailResponseDataItem()
        {
        }

    }
}