
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListGroupMembersResponseDataItem
    {
        /// <summary>
        /// WorkBuddy 用户 UUID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </summary>
        /// <example>8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 入参为 oneidAliasIds 时回填的 OneID alias ID
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidAliasId")]
        public string? OneidAliasId { get; set; }

        /// <summary>
        /// Example: alice
        /// </summary>
        /// <example>alice</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userName")]
        public string? UserName { get; set; }

        /// <summary>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("isMain")]
        public bool? IsMain { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListGroupMembersResponseDataItem" /> class.
        /// </summary>
        /// <param name="userId">
        /// WorkBuddy 用户 UUID<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </param>
        /// <param name="oneidAliasId">
        /// 入参为 oneidAliasIds 时回填的 OneID alias ID
        /// </param>
        /// <param name="userName">
        /// Example: alice
        /// </param>
        /// <param name="isMain">
        /// Example: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListGroupMembersResponseDataItem(
            string? userId,
            string? oneidAliasId,
            string? userName,
            bool? isMain)
        {
            this.UserId = userId;
            this.OneidAliasId = oneidAliasId;
            this.UserName = userName;
            this.IsMain = isMain;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListGroupMembersResponseDataItem" /> class.
        /// </summary>
        public ListGroupMembersResponseDataItem()
        {
        }

    }
}