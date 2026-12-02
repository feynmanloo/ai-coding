
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListEnterpriseUsersResponseDataUser
    {
        /// <summary>
        /// 用户 id<br/>
        /// Example: 1234567890
        /// </summary>
        /// <example>1234567890</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("uid")]
        public string? Uid { get; set; }

        /// <summary>
        /// 用户昵称<br/>
        /// Example: zhangsan
        /// </summary>
        /// <example>zhangsan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("nickname")]
        public string? Nickname { get; set; }

        /// <summary>
        /// 企业内用户名称<br/>
        /// Example: zhangsan
        /// </summary>
        /// <example>zhangsan</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enterpriseUserName")]
        public string? EnterpriseUserName { get; set; }

        /// <summary>
        /// 用户来源<br/>
        /// Example: feishu
        /// </summary>
        /// <example>feishu</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("Source")]
        public string? Source { get; set; }

        /// <summary>
        /// 插件是否启用<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pluginEnabled")]
        public bool? PluginEnabled { get; set; }

        /// <summary>
        /// 加入企业时间<br/>
        /// Example: 1732274421
        /// </summary>
        /// <example>1732274421</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("joinEnterpriseAt")]
        public int? JoinEnterpriseAt { get; set; }

        /// <summary>
        /// 手机号，必须+86开头<br/>
        /// Example: +86138001380xxx
        /// </summary>
        /// <example>+86138001380xxx</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone")]
        public string? Phone { get; set; }

        /// <summary>
        /// 邮箱<br/>
        /// Example: &lt;EMAIL&gt;
        /// </summary>
        /// <example>&lt;EMAIL&gt;</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 是否是创建者<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("isCreator")]
        public bool? IsCreator { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("roles")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListEnterpriseUsersResponseDataUserRole>? Roles { get; set; }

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
        /// Initializes a new instance of the <see cref="ListEnterpriseUsersResponseDataUser" /> class.
        /// </summary>
        /// <param name="uid">
        /// 用户 id<br/>
        /// Example: 1234567890
        /// </param>
        /// <param name="nickname">
        /// 用户昵称<br/>
        /// Example: zhangsan
        /// </param>
        /// <param name="enterpriseUserName">
        /// 企业内用户名称<br/>
        /// Example: zhangsan
        /// </param>
        /// <param name="source">
        /// 用户来源<br/>
        /// Example: feishu
        /// </param>
        /// <param name="pluginEnabled">
        /// 插件是否启用<br/>
        /// Example: true
        /// </param>
        /// <param name="joinEnterpriseAt">
        /// 加入企业时间<br/>
        /// Example: 1732274421
        /// </param>
        /// <param name="phone">
        /// 手机号，必须+86开头<br/>
        /// Example: +86138001380xxx
        /// </param>
        /// <param name="email">
        /// 邮箱<br/>
        /// Example: &lt;EMAIL&gt;
        /// </param>
        /// <param name="isCreator">
        /// 是否是创建者<br/>
        /// Example: true
        /// </param>
        /// <param name="roles"></param>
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
        public ListEnterpriseUsersResponseDataUser(
            string? uid,
            string? nickname,
            string? enterpriseUserName,
            string? source,
            bool? pluginEnabled,
            int? joinEnterpriseAt,
            string? phone,
            string? email,
            bool? isCreator,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListEnterpriseUsersResponseDataUserRole>? roles,
            string? oneidUnionId,
            string? oneidAliasId,
            string? oneidUsername)
        {
            this.Uid = uid;
            this.Nickname = nickname;
            this.EnterpriseUserName = enterpriseUserName;
            this.Source = source;
            this.PluginEnabled = pluginEnabled;
            this.JoinEnterpriseAt = joinEnterpriseAt;
            this.Phone = phone;
            this.Email = email;
            this.IsCreator = isCreator;
            this.Roles = roles;
            this.OneidUnionId = oneidUnionId;
            this.OneidAliasId = oneidAliasId;
            this.OneidUsername = oneidUsername;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListEnterpriseUsersResponseDataUser" /> class.
        /// </summary>
        public ListEnterpriseUsersResponseDataUser()
        {
        }

    }
}