
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAccessTokenData
    {
        /// <summary>
        /// 访问令牌，用于后续 API 调用（`Authorization: Bearer {access_token}`）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }

        /// <summary>
        /// 有效期，单位为秒，默认 7200 秒（2 小时）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expire")]
        public int? Expire { get; set; }

        /// <summary>
        /// 访问令牌类型，固定为 `Bearer`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_type")]
        public string? TokenType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAccessTokenData" /> class.
        /// </summary>
        /// <param name="accessToken">
        /// 访问令牌，用于后续 API 调用（`Authorization: Bearer {access_token}`）。
        /// </param>
        /// <param name="expire">
        /// 有效期，单位为秒，默认 7200 秒（2 小时）。
        /// </param>
        /// <param name="tokenType">
        /// 访问令牌类型，固定为 `Bearer`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAccessTokenData(
            string? accessToken,
            int? expire,
            string? tokenType)
        {
            this.AccessToken = accessToken;
            this.Expire = expire;
            this.TokenType = tokenType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAccessTokenData" /> class.
        /// </summary>
        public CreateAccessTokenData()
        {
        }

    }
}