
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RemoveGroupMembersResponseData
    {
        /// <summary>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("removedUserCount")]
        public int? RemovedUserCount { get; set; }

        /// <summary>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("removedOrgNodeCount")]
        public int? RemovedOrgNodeCount { get; set; }

        /// <summary>
        /// oneidAliasIds 解析出的 WorkBuddy 用户 UUID
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 未命中、未从用户组移除的 OneID alias ID
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalidOneidAliasIds")]
        public global::System.Collections.Generic.IList<string>? InvalidOneidAliasIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveGroupMembersResponseData" /> class.
        /// </summary>
        /// <param name="removedUserCount">
        /// Example: 1
        /// </param>
        /// <param name="removedOrgNodeCount">
        /// Example: 1
        /// </param>
        /// <param name="userIds">
        /// oneidAliasIds 解析出的 WorkBuddy 用户 UUID
        /// </param>
        /// <param name="invalidOneidAliasIds">
        /// 未命中、未从用户组移除的 OneID alias ID
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RemoveGroupMembersResponseData(
            int? removedUserCount,
            int? removedOrgNodeCount,
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? invalidOneidAliasIds)
        {
            this.RemovedUserCount = removedUserCount;
            this.RemovedOrgNodeCount = removedOrgNodeCount;
            this.UserIds = userIds;
            this.InvalidOneidAliasIds = invalidOneidAliasIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveGroupMembersResponseData" /> class.
        /// </summary>
        public RemoveGroupMembersResponseData()
        {
        }

    }
}