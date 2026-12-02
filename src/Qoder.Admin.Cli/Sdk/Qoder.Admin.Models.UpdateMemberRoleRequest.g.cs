
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateMemberRoleRequest
    {
        /// <summary>
        /// `org_admin`：组织管理员；`org_member`：组织成员；`org_config_admin`：Config Admin；`org_directory`：Directory。不可省略、为 `null` 或为空字符串。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MemberRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qoder.Admin.MemberRole Role { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMemberRoleRequest" /> class.
        /// </summary>
        /// <param name="role">
        /// `org_admin`：组织管理员；`org_member`：组织成员；`org_config_admin`：Config Admin；`org_directory`：Directory。不可省略、为 `null` 或为空字符串。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateMemberRoleRequest(
            global::Qoder.Admin.MemberRole role)
        {
            this.Role = role;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMemberRoleRequest" /> class.
        /// </summary>
        public UpdateMemberRoleRequest()
        {
        }

    }
}