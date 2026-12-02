
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateAccessTokenRequest
    {
        /// <summary>
        /// 应用唯一标识，在控制台创建应用凭据后获取。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("app_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AppId { get; set; }

        /// <summary>
        /// 应用密钥，在控制台创建应用凭据后获取（仅显示一次）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("app_secret")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AppSecret { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAccessTokenRequest" /> class.
        /// </summary>
        /// <param name="appId">
        /// 应用唯一标识，在控制台创建应用凭据后获取。
        /// </param>
        /// <param name="appSecret">
        /// 应用密钥，在控制台创建应用凭据后获取（仅显示一次）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateAccessTokenRequest(
            string appId,
            string appSecret)
        {
            this.AppId = appId ?? throw new global::System.ArgumentNullException(nameof(appId));
            this.AppSecret = appSecret ?? throw new global::System.ArgumentNullException(nameof(appSecret));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateAccessTokenRequest" /> class.
        /// </summary>
        public CreateAccessTokenRequest()
        {
        }

    }
}