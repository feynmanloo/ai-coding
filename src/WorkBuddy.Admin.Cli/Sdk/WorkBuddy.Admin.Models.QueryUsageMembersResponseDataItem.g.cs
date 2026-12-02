
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryUsageMembersResponseDataItem
    {
        /// <summary>
        /// Keycloak 用户 UUID<br/>
        /// Example: 9f6fa994-1a55-46bc-8e81-1f0d9b687693
        /// </summary>
        /// <example>9f6fa994-1a55-46bc-8e81-1f0d9b687693</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 企业用户名<br/>
        /// Example: user001
        /// </summary>
        /// <example>user001</example>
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
        /// 限量显示文本（如 "4444" 或 "不限量"）<br/>
        /// Example: 4444
        /// </summary>
        /// <example>4444</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cycleLimitDisplay")]
        public string? CycleLimitDisplay { get; set; }

        /// <summary>
        /// 周期内聚合用量消耗（Credits）<br/>
        /// Example: 150.7
        /// </summary>
        /// <example>150.7</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalUsed")]
        public double? TotalUsed { get; set; }

        /// <summary>
        /// 客户端授权状态。每个成员的状态都是确定的，恒返回 authorized（已授权）或 unauthorized（未授权），不会为空串 （空串仅作为请求侧「全部」的入参语义）。 严格指成员是否持有客户端授权，与账号启用状态、成员审核状态无关。<br/>
        /// Example: authorized
        /// </summary>
        /// <example>authorized</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("authStatus")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryUsageMembersResponseDataItemAuthStatusJsonConverter))]
        public global::WorkBuddy.Admin.QueryUsageMembersResponseDataItemAuthStatus? AuthStatus { get; set; }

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
        /// Initializes a new instance of the <see cref="QueryUsageMembersResponseDataItem" /> class.
        /// </summary>
        /// <param name="userId">
        /// Keycloak 用户 UUID<br/>
        /// Example: 9f6fa994-1a55-46bc-8e81-1f0d9b687693
        /// </param>
        /// <param name="userName">
        /// 企业用户名<br/>
        /// Example: user001
        /// </param>
        /// <param name="cycleLimit">
        /// 周期限量值，null 表示不限量<br/>
        /// Example: 4444
        /// </param>
        /// <param name="cycleLimitDisplay">
        /// 限量显示文本（如 "4444" 或 "不限量"）<br/>
        /// Example: 4444
        /// </param>
        /// <param name="totalUsed">
        /// 周期内聚合用量消耗（Credits）<br/>
        /// Example: 150.7
        /// </param>
        /// <param name="authStatus">
        /// 客户端授权状态。每个成员的状态都是确定的，恒返回 authorized（已授权）或 unauthorized（未授权），不会为空串 （空串仅作为请求侧「全部」的入参语义）。 严格指成员是否持有客户端授权，与账号启用状态、成员审核状态无关。<br/>
        /// Example: authorized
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
        public QueryUsageMembersResponseDataItem(
            string? userId,
            string? userName,
            long? cycleLimit,
            string? cycleLimitDisplay,
            double? totalUsed,
            global::WorkBuddy.Admin.QueryUsageMembersResponseDataItemAuthStatus? authStatus,
            string? oneidUnionId,
            string? oneidAliasId,
            string? oneidUsername)
        {
            this.UserId = userId;
            this.UserName = userName;
            this.CycleLimit = cycleLimit;
            this.CycleLimitDisplay = cycleLimitDisplay;
            this.TotalUsed = totalUsed;
            this.AuthStatus = authStatus;
            this.OneidUnionId = oneidUnionId;
            this.OneidAliasId = oneidAliasId;
            this.OneidUsername = oneidUsername;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMembersResponseDataItem" /> class.
        /// </summary>
        public QueryUsageMembersResponseDataItem()
        {
        }

    }
}