
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RejectJoinRequestRequest
    {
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
        /// Initializes a new instance of the <see cref="RejectJoinRequestRequest" /> class.
        /// </summary>
        /// <param name="operatorUserId">
        /// 本组织有效管理员的用户 UUID，角色为 `org_admin` 或 `org_config_admin`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RejectJoinRequestRequest(
            string operatorUserId)
        {
            this.OperatorUserId = operatorUserId ?? throw new global::System.ArgumentNullException(nameof(operatorUserId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RejectJoinRequestRequest" /> class.
        /// </summary>
        public RejectJoinRequestRequest()
        {
        }

    }
}