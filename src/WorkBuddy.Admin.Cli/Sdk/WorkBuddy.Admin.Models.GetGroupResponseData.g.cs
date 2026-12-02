
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetGroupResponseData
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
        /// Example: 内部 AI 实验小组
        /// </summary>
        /// <example>内部 AI 实验小组</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Example: 32
        /// </summary>
        /// <example>32</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberCount")]
        public int? MemberCount { get; set; }

        /// <summary>
        /// Example: [org-001, org-002]
        /// </summary>
        /// <example>[org-001, org-002]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("orgNodeIds")]
        public global::System.Collections.Generic.IList<string>? OrgNodeIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetGroupResponseData" /> class.
        /// </summary>
        /// <param name="groupId">
        /// Example: g-7f6a8b
        /// </param>
        /// <param name="groupName">
        /// Example: AI Lab
        /// </param>
        /// <param name="description">
        /// Example: 内部 AI 实验小组
        /// </param>
        /// <param name="memberCount">
        /// Example: 32
        /// </param>
        /// <param name="orgNodeIds">
        /// Example: [org-001, org-002]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetGroupResponseData(
            string? groupId,
            string? groupName,
            string? description,
            int? memberCount,
            global::System.Collections.Generic.IList<string>? orgNodeIds)
        {
            this.GroupId = groupId;
            this.GroupName = groupName;
            this.Description = description;
            this.MemberCount = memberCount;
            this.OrgNodeIds = orgNodeIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetGroupResponseData" /> class.
        /// </summary>
        public GetGroupResponseData()
        {
        }

    }
}