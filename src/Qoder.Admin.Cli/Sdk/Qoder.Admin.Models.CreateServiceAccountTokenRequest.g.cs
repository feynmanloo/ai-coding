
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 只接受以下三个字段；未知字段、显式 `null` 和错误类型均会被拒绝。
    /// </summary>
    public sealed partial class CreateServiceAccountTokenRequest
    {
        /// <summary>
        /// 一个或多个空格分隔的 Scope；可用值请与 Qoder 实施团队确认，且必须是来源 Key Scopes 的子集；总长度最多 2,048 个字符，最多 20 个不同 Scope，每个最多 100 个字符。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Scope { get; set; }

        /// <summary>
        /// Token 有效期（秒）。`0` 或省略时使用 3,600 秒；可设置为 1 至 43,200 秒，且不会超过来源 Key 的剩余有效期。<br/>
        /// Default Value: 3600
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expirationSeconds")]
        public int? ExpirationSeconds { get; set; }

        /// <summary>
        /// 1 至 128 个 ASCII 字符，用于审计归因；首字符必须是字母或数字，其余字符可包含字母、数字及 `._:/@+-`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("customId")]
        public string? CustomId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateServiceAccountTokenRequest" /> class.
        /// </summary>
        /// <param name="scope">
        /// 一个或多个空格分隔的 Scope；可用值请与 Qoder 实施团队确认，且必须是来源 Key Scopes 的子集；总长度最多 2,048 个字符，最多 20 个不同 Scope，每个最多 100 个字符。
        /// </param>
        /// <param name="expirationSeconds">
        /// Token 有效期（秒）。`0` 或省略时使用 3,600 秒；可设置为 1 至 43,200 秒，且不会超过来源 Key 的剩余有效期。<br/>
        /// Default Value: 3600
        /// </param>
        /// <param name="customId">
        /// 1 至 128 个 ASCII 字符，用于审计归因；首字符必须是字母或数字，其余字符可包含字母、数字及 `._:/@+-`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateServiceAccountTokenRequest(
            string scope,
            int? expirationSeconds,
            string? customId)
        {
            this.Scope = scope ?? throw new global::System.ArgumentNullException(nameof(scope));
            this.ExpirationSeconds = expirationSeconds;
            this.CustomId = customId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateServiceAccountTokenRequest" /> class.
        /// </summary>
        public CreateServiceAccountTokenRequest()
        {
        }

    }
}