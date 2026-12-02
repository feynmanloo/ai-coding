
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 当前群组的前 20 名成员，不包含分页字段。
    /// </summary>
    public sealed partial class AddGroupMembersResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("members")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.GroupMember>? Members { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AddGroupMembersResponse" /> class.
        /// </summary>
        /// <param name="members"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AddGroupMembersResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.GroupMember>? members)
        {
            this.Members = members;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddGroupMembersResponse" /> class.
        /// </summary>
        public AddGroupMembersResponse()
        {
        }

    }
}