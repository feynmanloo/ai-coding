
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RevokeLicenseMembersResponseDataSuccessListItem
    {
        /// <summary>
        /// WorkBuddy 用户 UUID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </summary>
        /// <example>8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 入参为 oneidAliasIds 时回填
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidAliasId")]
        public string? OneidAliasId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RevokeLicenseMembersResponseDataSuccessListItem" /> class.
        /// </summary>
        /// <param name="userId">
        /// WorkBuddy 用户 UUID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </param>
        /// <param name="oneidAliasId">
        /// 入参为 oneidAliasIds 时回填
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RevokeLicenseMembersResponseDataSuccessListItem(
            string? userId,
            string? oneidAliasId)
        {
            this.UserId = userId;
            this.OneidAliasId = oneidAliasId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RevokeLicenseMembersResponseDataSuccessListItem" /> class.
        /// </summary>
        public RevokeLicenseMembersResponseDataSuccessListItem()
        {
        }

    }
}