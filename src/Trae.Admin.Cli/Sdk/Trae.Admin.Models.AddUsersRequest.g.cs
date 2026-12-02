
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AddUsersRequest
    {
        /// <summary>
        /// 待添加成员，1 至 100 个。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("users")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Trae.Admin.AddUsersItem> Users { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AddUsersRequest" /> class.
        /// </summary>
        /// <param name="users">
        /// 待添加成员，1 至 100 个。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AddUsersRequest(
            global::System.Collections.Generic.IList<global::Trae.Admin.AddUsersItem> users)
        {
            this.Users = users ?? throw new global::System.ArgumentNullException(nameof(users));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddUsersRequest" /> class.
        /// </summary>
        public AddUsersRequest()
        {
        }

    }
}