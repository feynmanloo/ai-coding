
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 加入组织的申请（接口中字段名为 `invitation(s)`）。
    /// </summary>
    public sealed partial class JoinRequest
    {
        /// <summary>
        /// 申请 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 申请人信息。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invitee")]
        public global::Qoder.Admin.JoinRequestInvitee? Invitee { get; set; }

        /// <summary>
        /// 加入申请状态。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.JoinRequestStatusJsonConverter))]
        public global::Qoder.Admin.JoinRequestStatus? Status { get; set; }

        /// <summary>
        /// 申请时间。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// 分配的角色，未设置时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("assignedRole")]
        public string? AssignedRole { get; set; }

        /// <summary>
        /// 处理时间，未设置时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("processedAt")]
        public global::System.DateTime? ProcessedAt { get; set; }

        /// <summary>
        /// 记录的管理员用户 ID，未设置时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("processorId")]
        public string? ProcessorId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="JoinRequest" /> class.
        /// </summary>
        /// <param name="id">
        /// 申请 ID。
        /// </param>
        /// <param name="invitee">
        /// 申请人信息。
        /// </param>
        /// <param name="status">
        /// 加入申请状态。
        /// </param>
        /// <param name="createdAt">
        /// 申请时间。
        /// </param>
        /// <param name="assignedRole">
        /// 分配的角色，未设置时省略。
        /// </param>
        /// <param name="processedAt">
        /// 处理时间，未设置时省略。
        /// </param>
        /// <param name="processorId">
        /// 记录的管理员用户 ID，未设置时省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public JoinRequest(
            string? id,
            global::Qoder.Admin.JoinRequestInvitee? invitee,
            global::Qoder.Admin.JoinRequestStatus? status,
            global::System.DateTime? createdAt,
            string? assignedRole,
            global::System.DateTime? processedAt,
            string? processorId)
        {
            this.Id = id;
            this.Invitee = invitee;
            this.Status = status;
            this.CreatedAt = createdAt;
            this.AssignedRole = assignedRole;
            this.ProcessedAt = processedAt;
            this.ProcessorId = processorId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="JoinRequest" /> class.
        /// </summary>
        public JoinRequest()
        {
        }

    }
}