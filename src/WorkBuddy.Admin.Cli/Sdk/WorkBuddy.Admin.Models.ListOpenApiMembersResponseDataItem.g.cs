
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListOpenApiMembersResponseDataItem
    {
        /// <summary>
        /// 用户 UUID<br/>
        /// Example: b1c2d3e4-f5a6-7890-bcde-f01234567890
        /// </summary>
        /// <example>b1c2d3e4-f5a6-7890-bcde-f01234567890</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 企业用户名（昵称）<br/>
        /// Example: zhangsan
        /// </summary>
        /// <example>zhangsan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userName")]
        public string? UserName { get; set; }

        /// <summary>
        /// 邮箱，可能为空<br/>
        /// Example: zhangsan@example.com
        /// </summary>
        /// <example>zhangsan@example.com</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 所属部门 ID 列表<br/>
        /// Example: [dept-001, dept-002]
        /// </summary>
        /// <example>[dept-001, dept-002]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("departmentIds")]
        public global::System.Collections.Generic.IList<string>? DepartmentIds { get; set; }

        /// <summary>
        /// 主部门名称，便于展示<br/>
        /// Example: 研发中心/平台产品部
        /// </summary>
        /// <example>研发中心/平台产品部</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("departmentName")]
        public string? DepartmentName { get; set; }

        /// <summary>
        /// 加入时间（RFC3339）<br/>
        /// Example: 2025-01-01T10:00:00+08:00
        /// </summary>
        /// <example>2025-01-01T10:00:00+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("joinedAt")]
        public global::System.DateTime? JoinedAt { get; set; }

        /// <summary>
        /// 账号是否启用<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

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
        /// Initializes a new instance of the <see cref="ListOpenApiMembersResponseDataItem" /> class.
        /// </summary>
        /// <param name="userId">
        /// 用户 UUID<br/>
        /// Example: b1c2d3e4-f5a6-7890-bcde-f01234567890
        /// </param>
        /// <param name="userName">
        /// 企业用户名（昵称）<br/>
        /// Example: zhangsan
        /// </param>
        /// <param name="email">
        /// 邮箱，可能为空<br/>
        /// Example: zhangsan@example.com
        /// </param>
        /// <param name="departmentIds">
        /// 所属部门 ID 列表<br/>
        /// Example: [dept-001, dept-002]
        /// </param>
        /// <param name="departmentName">
        /// 主部门名称，便于展示<br/>
        /// Example: 研发中心/平台产品部
        /// </param>
        /// <param name="joinedAt">
        /// 加入时间（RFC3339）<br/>
        /// Example: 2025-01-01T10:00:00+08:00
        /// </param>
        /// <param name="enabled">
        /// 账号是否启用<br/>
        /// Example: true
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
        public ListOpenApiMembersResponseDataItem(
            string? userId,
            string? userName,
            string? email,
            global::System.Collections.Generic.IList<string>? departmentIds,
            string? departmentName,
            global::System.DateTime? joinedAt,
            bool? enabled,
            string? oneidUnionId,
            string? oneidAliasId,
            string? oneidUsername)
        {
            this.UserId = userId;
            this.UserName = userName;
            this.Email = email;
            this.DepartmentIds = departmentIds;
            this.DepartmentName = departmentName;
            this.JoinedAt = joinedAt;
            this.Enabled = enabled;
            this.OneidUnionId = oneidUnionId;
            this.OneidAliasId = oneidAliasId;
            this.OneidUsername = oneidUsername;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOpenApiMembersResponseDataItem" /> class.
        /// </summary>
        public ListOpenApiMembersResponseDataItem()
        {
        }

    }
}