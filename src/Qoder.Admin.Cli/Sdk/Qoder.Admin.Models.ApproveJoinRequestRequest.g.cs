
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ApproveJoinRequestRequest
    {
        /// <summary>
        /// 分配给申请人的角色：`org_member`、`org_admin`、`org_config_admin` 或 `org_directory`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MemberRoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qoder.Admin.MemberRole Role { get; set; }

        /// <summary>
        /// 本组织有效管理员的用户 UUID，角色为 `org_admin` 或 `org_config_admin`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operatorUserId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OperatorUserId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApproveJoinRequestRequest" /> class.
        /// </summary>
        /// <param name="role">
        /// 分配给申请人的角色：`org_member`、`org_admin`、`org_config_admin` 或 `org_directory`。
        /// </param>
        /// <param name="operatorUserId">
        /// 本组织有效管理员的用户 UUID，角色为 `org_admin` 或 `org_config_admin`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApproveJoinRequestRequest(
            global::Qoder.Admin.MemberRole role,
            string operatorUserId)
        {
            this.Role = role;
            this.OperatorUserId = operatorUserId ?? throw new global::System.ArgumentNullException(nameof(operatorUserId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApproveJoinRequestRequest" /> class.
        /// </summary>
        public ApproveJoinRequestRequest()
        {
        }

    }
}