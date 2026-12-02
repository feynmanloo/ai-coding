
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListEnterpriseUsersResponseDataUserRole
    {
        /// <summary>
        /// 角色 id<br/>
        /// Example: 1234567890
        /// </summary>
        /// <example>1234567890</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 角色名称<br/>
        /// Example: admin
        /// </summary>
        /// <example>admin</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListEnterpriseUsersResponseDataUserRole" /> class.
        /// </summary>
        /// <param name="id">
        /// 角色 id<br/>
        /// Example: 1234567890
        /// </param>
        /// <param name="name">
        /// 角色名称<br/>
        /// Example: admin
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListEnterpriseUsersResponseDataUserRole(
            string? id,
            string? name)
        {
            this.Id = id;
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListEnterpriseUsersResponseDataUserRole" /> class.
        /// </summary>
        public ListEnterpriseUsersResponseDataUserRole()
        {
        }

    }
}