
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateUsersRequest
    {
        /// <summary>
        /// 待更新成员的列表，1 至 20 个。每项需至少提供一个定位参数和一个待更新参数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("users")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Trae.Admin.UpdateUsersItem> Users { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsersRequest" /> class.
        /// </summary>
        /// <param name="users">
        /// 待更新成员的列表，1 至 20 个。每项需至少提供一个定位参数和一个待更新参数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateUsersRequest(
            global::System.Collections.Generic.IList<global::Trae.Admin.UpdateUsersItem> users)
        {
            this.Users = users ?? throw new global::System.ArgumentNullException(nameof(users));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsersRequest" /> class.
        /// </summary>
        public UpdateUsersRequest()
        {
        }

    }
}