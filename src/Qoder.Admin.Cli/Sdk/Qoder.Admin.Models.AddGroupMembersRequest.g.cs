
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AddGroupMembersRequest
    {
        /// <summary>
        /// 要添加的用户 ID（非组织成员 ID），1–100 个非空值。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> UserIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AddGroupMembersRequest" /> class.
        /// </summary>
        /// <param name="userIds">
        /// 要添加的用户 ID（非组织成员 ID），1–100 个非空值。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AddGroupMembersRequest(
            global::System.Collections.Generic.IList<string> userIds)
        {
            this.UserIds = userIds ?? throw new global::System.ArgumentNullException(nameof(userIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddGroupMembersRequest" /> class.
        /// </summary>
        public AddGroupMembersRequest()
        {
        }

    }
}