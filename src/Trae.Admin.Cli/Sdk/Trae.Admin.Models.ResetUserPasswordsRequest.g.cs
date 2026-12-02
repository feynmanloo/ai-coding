
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResetUserPasswordsRequest
    {
        /// <summary>
        /// 待重置账号密码的成员列表，1 至 100 个。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("users")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Trae.Admin.ResetUserPasswordsItem> Users { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResetUserPasswordsRequest" /> class.
        /// </summary>
        /// <param name="users">
        /// 待重置账号密码的成员列表，1 至 100 个。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResetUserPasswordsRequest(
            global::System.Collections.Generic.IList<global::Trae.Admin.ResetUserPasswordsItem> users)
        {
            this.Users = users ?? throw new global::System.ArgumentNullException(nameof(users));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResetUserPasswordsRequest" /> class.
        /// </summary>
        public ResetUserPasswordsRequest()
        {
        }

    }
}