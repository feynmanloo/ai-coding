
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InviteUsersRequest
    {
        /// <summary>
        /// 待邀请成员列表，1 至 20 个。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("users")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Trae.Admin.InviteUsersItem> Users { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InviteUsersRequest" /> class.
        /// </summary>
        /// <param name="users">
        /// 待邀请成员列表，1 至 20 个。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InviteUsersRequest(
            global::System.Collections.Generic.IList<global::Trae.Admin.InviteUsersItem> users)
        {
            this.Users = users ?? throw new global::System.ArgumentNullException(nameof(users));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InviteUsersRequest" /> class.
        /// </summary>
        public InviteUsersRequest()
        {
        }

    }
}