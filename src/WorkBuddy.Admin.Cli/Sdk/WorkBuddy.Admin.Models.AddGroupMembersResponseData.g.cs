
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AddGroupMembersResponseData
    {
        /// <summary>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("addedUserCount")]
        public int? AddedUserCount { get; set; }

        /// <summary>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("addedOrgNodeCount")]
        public int? AddedOrgNodeCount { get; set; }

        /// <summary>
        /// oneidAliasIds 解析出的 WorkBuddy 用户 UUID
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 未命中、未写入用户组的 OneID alias ID
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalidOneidAliasIds")]
        public global::System.Collections.Generic.IList<string>? InvalidOneidAliasIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AddGroupMembersResponseData" /> class.
        /// </summary>
        /// <param name="addedUserCount">
        /// Example: 2
        /// </param>
        /// <param name="addedOrgNodeCount">
        /// Example: 2
        /// </param>
        /// <param name="userIds">
        /// oneidAliasIds 解析出的 WorkBuddy 用户 UUID
        /// </param>
        /// <param name="invalidOneidAliasIds">
        /// 未命中、未写入用户组的 OneID alias ID
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AddGroupMembersResponseData(
            int? addedUserCount,
            int? addedOrgNodeCount,
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? invalidOneidAliasIds)
        {
            this.AddedUserCount = addedUserCount;
            this.AddedOrgNodeCount = addedOrgNodeCount;
            this.UserIds = userIds;
            this.InvalidOneidAliasIds = invalidOneidAliasIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddGroupMembersResponseData" /> class.
        /// </summary>
        public AddGroupMembersResponseData()
        {
        }

    }
}