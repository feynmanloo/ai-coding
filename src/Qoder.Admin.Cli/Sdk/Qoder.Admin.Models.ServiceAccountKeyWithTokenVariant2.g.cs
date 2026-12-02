
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ServiceAccountKeyWithTokenVariant2
    {
        /// <summary>
        /// 明文长期 Key，仅在创建或轮转成功响应中返回一次，之后无法恢复；请立即保存到服务端密钥系统，勿写入日志、URL、错误消息或源码。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token")]
        public string? Token { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountKeyWithTokenVariant2" /> class.
        /// </summary>
        /// <param name="token">
        /// 明文长期 Key，仅在创建或轮转成功响应中返回一次，之后无法恢复；请立即保存到服务端密钥系统，勿写入日志、URL、错误消息或源码。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceAccountKeyWithTokenVariant2(
            string? token)
        {
            this.Token = token;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccountKeyWithTokenVariant2" /> class.
        /// </summary>
        public ServiceAccountKeyWithTokenVariant2()
        {
        }

    }
}