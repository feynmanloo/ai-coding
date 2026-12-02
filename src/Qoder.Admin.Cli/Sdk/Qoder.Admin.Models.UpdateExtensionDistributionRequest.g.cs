
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// Example: {"scope":"group","targetGroupIds":["62345678-1234-4234-8234-123456789abc"],"clientPolicy":"force_enabled"}
    /// </summary>
    public sealed partial class UpdateExtensionDistributionRequest
    {
        /// <summary>
        /// 下发范围。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.UpdateExtensionDistributionRequestScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qoder.Admin.UpdateExtensionDistributionRequestScope Scope { get; set; }

        /// <summary>
        /// 仅 scope=group 时必填，最多 1000 个不重复的本组织群组ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targetGroupIds")]
        public global::System.Collections.Generic.IList<string>? TargetGroupIds { get; set; }

        /// <summary>
        /// scope 非 none 时必填；scope=none 且省略时保留原策略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientPolicy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.UpdateExtensionDistributionRequestClientPolicyJsonConverter))]
        public global::Qoder.Admin.UpdateExtensionDistributionRequestClientPolicy? ClientPolicy { get; set; }

        /// <summary>
        /// Connector 更新必填，取详情中的 revision 且至少为 1；Plugin 和 Skill 不得传入。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expectedRevision")]
        public long? ExpectedRevision { get; set; }

        /// <summary>
        /// 变更说明，最多 1024 个 UTF-8 字节。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("changeNote")]
        public string? ChangeNote { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateExtensionDistributionRequest" /> class.
        /// </summary>
        /// <param name="scope">
        /// 下发范围。
        /// </param>
        /// <param name="targetGroupIds">
        /// 仅 scope=group 时必填，最多 1000 个不重复的本组织群组ID。
        /// </param>
        /// <param name="clientPolicy">
        /// scope 非 none 时必填；scope=none 且省略时保留原策略。
        /// </param>
        /// <param name="expectedRevision">
        /// Connector 更新必填，取详情中的 revision 且至少为 1；Plugin 和 Skill 不得传入。
        /// </param>
        /// <param name="changeNote">
        /// 变更说明，最多 1024 个 UTF-8 字节。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateExtensionDistributionRequest(
            global::Qoder.Admin.UpdateExtensionDistributionRequestScope scope,
            global::System.Collections.Generic.IList<string>? targetGroupIds,
            global::Qoder.Admin.UpdateExtensionDistributionRequestClientPolicy? clientPolicy,
            long? expectedRevision,
            string? changeNote)
        {
            this.Scope = scope;
            this.TargetGroupIds = targetGroupIds;
            this.ClientPolicy = clientPolicy;
            this.ExpectedRevision = expectedRevision;
            this.ChangeNote = changeNote;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateExtensionDistributionRequest" /> class.
        /// </summary>
        public UpdateExtensionDistributionRequest()
        {
        }

    }
}