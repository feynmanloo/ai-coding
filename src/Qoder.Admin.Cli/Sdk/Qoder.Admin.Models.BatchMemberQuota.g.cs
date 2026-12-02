
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 批量用量查询中的单个成员结果；成员没有额度记录时仅返回 `memberId` 和 `userId`。
    /// </summary>
    public sealed partial class BatchMemberQuota
    {
        /// <summary>
        /// 成员 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberId")]
        public string? MemberId { get; set; }

        /// <summary>
        /// 用户 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// Plan 配额信息；无数据时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("planQuota")]
        public global::Qoder.Admin.MemberQuotaInfo? PlanQuota { get; set; }

        /// <summary>
        /// 资源包配额信息；无数据时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resourcePackageQuota")]
        public global::Qoder.Admin.MemberQuotaInfo? ResourcePackageQuota { get; set; }

        /// <summary>
        /// 总计配额信息；无数据时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalQuota")]
        public global::Qoder.Admin.MemberQuotaInfo? TotalQuota { get; set; }

        /// <summary>
        /// 成员共享额度上限和用量；无数据时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sharedQuota")]
        public global::Qoder.Admin.MemberQuotaInfo? SharedQuota { get; set; }

        /// <summary>
        /// 上次重置时间（ISO 8601）；无数据时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastResetAt")]
        public global::System.DateTime? LastResetAt { get; set; }

        /// <summary>
        /// 下次重置时间（ISO 8601）；无数据时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextResetAt")]
        public global::System.DateTime? NextResetAt { get; set; }

        /// <summary>
        /// `active` 或 `restricted`；无额度数据时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MemberQuotaStatusJsonConverter))]
        public global::Qoder.Admin.MemberQuotaStatus? Status { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchMemberQuota" /> class.
        /// </summary>
        /// <param name="memberId">
        /// 成员 ID。
        /// </param>
        /// <param name="userId">
        /// 用户 ID。
        /// </param>
        /// <param name="planQuota">
        /// Plan 配额信息；无数据时不返回。
        /// </param>
        /// <param name="resourcePackageQuota">
        /// 资源包配额信息；无数据时不返回。
        /// </param>
        /// <param name="totalQuota">
        /// 总计配额信息；无数据时不返回。
        /// </param>
        /// <param name="sharedQuota">
        /// 成员共享额度上限和用量；无数据时不返回。
        /// </param>
        /// <param name="lastResetAt">
        /// 上次重置时间（ISO 8601）；无数据时不返回。
        /// </param>
        /// <param name="nextResetAt">
        /// 下次重置时间（ISO 8601）；无数据时不返回。
        /// </param>
        /// <param name="status">
        /// `active` 或 `restricted`；无额度数据时不返回。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchMemberQuota(
            string? memberId,
            string? userId,
            global::Qoder.Admin.MemberQuotaInfo? planQuota,
            global::Qoder.Admin.MemberQuotaInfo? resourcePackageQuota,
            global::Qoder.Admin.MemberQuotaInfo? totalQuota,
            global::Qoder.Admin.MemberQuotaInfo? sharedQuota,
            global::System.DateTime? lastResetAt,
            global::System.DateTime? nextResetAt,
            global::Qoder.Admin.MemberQuotaStatus? status)
        {
            this.MemberId = memberId;
            this.UserId = userId;
            this.PlanQuota = planQuota;
            this.ResourcePackageQuota = resourcePackageQuota;
            this.TotalQuota = totalQuota;
            this.SharedQuota = sharedQuota;
            this.LastResetAt = lastResetAt;
            this.NextResetAt = nextResetAt;
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchMemberQuota" /> class.
        /// </summary>
        public BatchMemberQuota()
        {
        }

    }
}