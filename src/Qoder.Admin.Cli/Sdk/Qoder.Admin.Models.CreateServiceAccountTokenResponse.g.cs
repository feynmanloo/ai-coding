
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateServiceAccountTokenResponse
    {
        /// <summary>
        /// 不透明的短期 Service Account Token，仅在本次响应中返回；直接以 Bearer 方式使用，不依赖其内部结构，也不将其写入日志。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("accessToken")]
        public string? AccessToken { get; set; }

        /// <summary>
        /// Token 类型，例如 `Bearer`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tokenType")]
        public string? TokenType { get; set; }

        /// <summary>
        /// 有效期（秒）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresIn")]
        public int? ExpiresIn { get; set; }

        /// <summary>
        /// 过期时间。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateServiceAccountTokenResponse" /> class.
        /// </summary>
        /// <param name="accessToken">
        /// 不透明的短期 Service Account Token，仅在本次响应中返回；直接以 Bearer 方式使用，不依赖其内部结构，也不将其写入日志。
        /// </param>
        /// <param name="tokenType">
        /// Token 类型，例如 `Bearer`。
        /// </param>
        /// <param name="expiresIn">
        /// 有效期（秒）。
        /// </param>
        /// <param name="expiresAt">
        /// 过期时间。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateServiceAccountTokenResponse(
            string? accessToken,
            string? tokenType,
            int? expiresIn,
            global::System.DateTime? expiresAt)
        {
            this.AccessToken = accessToken;
            this.TokenType = tokenType;
            this.ExpiresIn = expiresIn;
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateServiceAccountTokenResponse" /> class.
        /// </summary>
        public CreateServiceAccountTokenResponse()
        {
        }

    }
}