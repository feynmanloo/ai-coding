
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryUsageMemberLimitsResponseDataItem
    {
        /// <summary>
        /// Keycloak 用户 UUID<br/>
        /// Example: 9f6fa994-1a55-46bc-8e81-1f0d9b687693
        /// </summary>
        /// <example>9f6fa994-1a55-46bc-8e81-1f0d9b687693</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 企业用户名（此接口为提升性能不填充用户名，保留字段）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userName")]
        public string? UserName { get; set; }

        /// <summary>
        /// 周期限量值，null 表示不限量<br/>
        /// Example: 4444
        /// </summary>
        /// <example>4444</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cycleLimit")]
        public long? CycleLimit { get; set; }

        /// <summary>
        /// 限量显示文本<br/>
        /// Example: 4444
        /// </summary>
        /// <example>4444</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cycleLimitDisplay")]
        public string? CycleLimitDisplay { get; set; }

        /// <summary>
        /// 最近操作人 UUID（未调整过限量时为空串）<br/>
        /// Example: b3d4a2e1-1c8f-4f3a-9b2d-abcd12345678
        /// </summary>
        /// <example>b3d4a2e1-1c8f-4f3a-9b2d-abcd12345678</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("operatorId")]
        public string? OperatorId { get; set; }

        /// <summary>
        /// 最近操作人名称（未调整过限量时为空串）<br/>
        /// Example: admin001
        /// </summary>
        /// <example>admin001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("operator")]
        public string? Operator { get; set; }

        /// <summary>
        /// 最近操作时间（未调整过限量时为空串，格式 ISO 8601）<br/>
        /// Example: 2025-01-15T10:30:00+08:00
        /// </summary>
        /// <example>2025-01-15T10:30:00+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("operatedAt")]
        public string? OperatedAt { get; set; }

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
        /// Initializes a new instance of the <see cref="QueryUsageMemberLimitsResponseDataItem" /> class.
        /// </summary>
        /// <param name="userId">
        /// Keycloak 用户 UUID<br/>
        /// Example: 9f6fa994-1a55-46bc-8e81-1f0d9b687693
        /// </param>
        /// <param name="userName">
        /// 企业用户名（此接口为提升性能不填充用户名，保留字段）
        /// </param>
        /// <param name="cycleLimit">
        /// 周期限量值，null 表示不限量<br/>
        /// Example: 4444
        /// </param>
        /// <param name="cycleLimitDisplay">
        /// 限量显示文本<br/>
        /// Example: 4444
        /// </param>
        /// <param name="operatorId">
        /// 最近操作人 UUID（未调整过限量时为空串）<br/>
        /// Example: b3d4a2e1-1c8f-4f3a-9b2d-abcd12345678
        /// </param>
        /// <param name="operator">
        /// 最近操作人名称（未调整过限量时为空串）<br/>
        /// Example: admin001
        /// </param>
        /// <param name="operatedAt">
        /// 最近操作时间（未调整过限量时为空串，格式 ISO 8601）<br/>
        /// Example: 2025-01-15T10:30:00+08:00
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
        public QueryUsageMemberLimitsResponseDataItem(
            string? userId,
            string? userName,
            long? cycleLimit,
            string? cycleLimitDisplay,
            string? operatorId,
            string? @operator,
            string? operatedAt,
            string? oneidUnionId,
            string? oneidAliasId,
            string? oneidUsername)
        {
            this.UserId = userId;
            this.UserName = userName;
            this.CycleLimit = cycleLimit;
            this.CycleLimitDisplay = cycleLimitDisplay;
            this.OperatorId = operatorId;
            this.Operator = @operator;
            this.OperatedAt = operatedAt;
            this.OneidUnionId = oneidUnionId;
            this.OneidAliasId = oneidAliasId;
            this.OneidUsername = oneidUsername;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMemberLimitsResponseDataItem" /> class.
        /// </summary>
        public QueryUsageMemberLimitsResponseDataItem()
        {
        }

    }
}