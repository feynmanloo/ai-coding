
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 专享版企业信息
    /// </summary>
    public sealed partial class GetEnterpriseInfoResponseDataExclusiveInfo
    {
        /// <summary>
        /// 下单的腾讯云账号<br/>
        /// Example: 70000123456789
        /// </summary>
        /// <example>70000123456789</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tencentCloudUin")]
        public string? TencentCloudUin { get; set; }

        /// <summary>
        /// 管理员用户名<br/>
        /// Example: admin
        /// </summary>
        /// <example>admin</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("adminUsername")]
        public string? AdminUsername { get; set; }

        /// <summary>
        /// 是否已初始化管理员密码<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("adminPasswordInit")]
        public bool? AdminPasswordInit { get; set; }

        /// <summary>
        /// 企业域名<br/>
        /// Example: ltxxx.copilot.qq.com
        /// </summary>
        /// <example>ltxxx.copilot.qq.com</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("domain")]
        public string? Domain { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseInfoResponseDataExclusiveInfo" /> class.
        /// </summary>
        /// <param name="tencentCloudUin">
        /// 下单的腾讯云账号<br/>
        /// Example: 70000123456789
        /// </param>
        /// <param name="adminUsername">
        /// 管理员用户名<br/>
        /// Example: admin
        /// </param>
        /// <param name="adminPasswordInit">
        /// 是否已初始化管理员密码<br/>
        /// Example: false
        /// </param>
        /// <param name="domain">
        /// 企业域名<br/>
        /// Example: ltxxx.copilot.qq.com
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetEnterpriseInfoResponseDataExclusiveInfo(
            string? tencentCloudUin,
            string? adminUsername,
            bool? adminPasswordInit,
            string? domain)
        {
            this.TencentCloudUin = tencentCloudUin;
            this.AdminUsername = adminUsername;
            this.AdminPasswordInit = adminPasswordInit;
            this.Domain = domain;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseInfoResponseDataExclusiveInfo" /> class.
        /// </summary>
        public GetEnterpriseInfoResponseDataExclusiveInfo()
        {
        }

    }
}