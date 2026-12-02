
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 邀请码对象。
    /// </summary>
    public sealed partial class InvitationCode
    {
        /// <summary>
        /// 邀请码记录 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 撤销时使用的邀请码。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public string? Code { get; set; }

        /// <summary>
        /// 邀请页面 URL。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("link")]
        public string? Link { get; set; }

        /// <summary>
        /// 过期时间，未设置时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// 创建时间。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InvitationCode" /> class.
        /// </summary>
        /// <param name="id">
        /// 邀请码记录 ID。
        /// </param>
        /// <param name="code">
        /// 撤销时使用的邀请码。
        /// </param>
        /// <param name="link">
        /// 邀请页面 URL。
        /// </param>
        /// <param name="expiresAt">
        /// 过期时间，未设置时省略。
        /// </param>
        /// <param name="createdAt">
        /// 创建时间。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InvitationCode(
            string? id,
            string? code,
            string? link,
            global::System.DateTime? expiresAt,
            global::System.DateTime? createdAt)
        {
            this.Id = id;
            this.Code = code;
            this.Link = link;
            this.ExpiresAt = expiresAt;
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvitationCode" /> class.
        /// </summary>
        public InvitationCode()
        {
        }

    }
}