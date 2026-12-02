
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateServiceAccountKeyRequest
    {
        /// <summary>
        /// 去除首尾空白后长度为 1 至 100。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 一个或多个空格分隔的 Scope；可用值请与 Qoder 实施团队确认。不得为空或重复，最多 20 个，每个最长 100 个字符。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Scope { get; set; }

        /// <summary>
        /// 过期时间，必须是晚于当前时间的 RFC 3339 时间。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateServiceAccountKeyRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// 去除首尾空白后长度为 1 至 100。
        /// </param>
        /// <param name="scope">
        /// 一个或多个空格分隔的 Scope；可用值请与 Qoder 实施团队确认。不得为空或重复，最多 20 个，每个最长 100 个字符。
        /// </param>
        /// <param name="expiresAt">
        /// 过期时间，必须是晚于当前时间的 RFC 3339 时间。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateServiceAccountKeyRequest(
            string name,
            string scope,
            global::System.DateTime? expiresAt)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Scope = scope ?? throw new global::System.ArgumentNullException(nameof(scope));
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateServiceAccountKeyRequest" /> class.
        /// </summary>
        public CreateServiceAccountKeyRequest()
        {
        }

    }
}