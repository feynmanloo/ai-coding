
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListGroupsResponseDataItem
    {
        /// <summary>
        /// Example: g-7f6a8b
        /// </summary>
        /// <example>g-7f6a8b</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupId")]
        public string? GroupId { get; set; }

        /// <summary>
        /// Example: AI Lab
        /// </summary>
        /// <example>AI Lab</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupName")]
        public string? GroupName { get; set; }

        /// <summary>
        /// Example: 32
        /// </summary>
        /// <example>32</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberCount")]
        public int? MemberCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListGroupsResponseDataItem" /> class.
        /// </summary>
        /// <param name="groupId">
        /// Example: g-7f6a8b
        /// </param>
        /// <param name="groupName">
        /// Example: AI Lab
        /// </param>
        /// <param name="memberCount">
        /// Example: 32
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListGroupsResponseDataItem(
            string? groupId,
            string? groupName,
            int? memberCount)
        {
            this.GroupId = groupId;
            this.GroupName = groupName;
            this.MemberCount = memberCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListGroupsResponseDataItem" /> class.
        /// </summary>
        public ListGroupsResponseDataItem()
        {
        }

    }
}