
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 成员额度与使用情况。
    /// </summary>
    public sealed partial class MemberQuota
    {
        /// <summary>
        /// 用户 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// Plan 配额信息。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("planQuota")]
        public global::Qoder.Admin.MemberQuotaInfo? PlanQuota { get; set; }

        /// <summary>
        /// 资源包配额信息；成员没有资源包时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resourcePackageQuota")]
        public global::Qoder.Admin.MemberQuotaInfo? ResourcePackageQuota { get; set; }

        /// <summary>
        /// 总计配额信息（Plan + 资源包）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalQuota")]
        public global::Qoder.Admin.MemberQuotaInfo? TotalQuota { get; set; }

        /// <summary>
        /// 成员共享额度上限和用量，`-1` 表示不限制；可能为 null 或不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sharedQuota")]
        public global::Qoder.Admin.MemberQuotaInfo? SharedQuota { get; set; }

        /// <summary>
        /// 上次重置时间（ISO 8601）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastResetAt")]
        public global::System.DateTime? LastResetAt { get; set; }

        /// <summary>
        /// 下次重置时间（ISO 8601）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextResetAt")]
        public global::System.DateTime? NextResetAt { get; set; }

        /// <summary>
        /// 用户状态：`active`（正常）或 `restricted`（使用受限）。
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
        /// Initializes a new instance of the <see cref="MemberQuota" /> class.
        /// </summary>
        /// <param name="userId">
        /// 用户 ID。
        /// </param>
        /// <param name="planQuota">
        /// Plan 配额信息。
        /// </param>
        /// <param name="resourcePackageQuota">
        /// 资源包配额信息；成员没有资源包时不返回。
        /// </param>
        /// <param name="totalQuota">
        /// 总计配额信息（Plan + 资源包）。
        /// </param>
        /// <param name="sharedQuota">
        /// 成员共享额度上限和用量，`-1` 表示不限制；可能为 null 或不返回。
        /// </param>
        /// <param name="lastResetAt">
        /// 上次重置时间（ISO 8601）。
        /// </param>
        /// <param name="nextResetAt">
        /// 下次重置时间（ISO 8601）。
        /// </param>
        /// <param name="status">
        /// 用户状态：`active`（正常）或 `restricted`（使用受限）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MemberQuota(
            string? userId,
            global::Qoder.Admin.MemberQuotaInfo? planQuota,
            global::Qoder.Admin.MemberQuotaInfo? resourcePackageQuota,
            global::Qoder.Admin.MemberQuotaInfo? totalQuota,
            global::Qoder.Admin.MemberQuotaInfo? sharedQuota,
            global::System.DateTime? lastResetAt,
            global::System.DateTime? nextResetAt,
            global::Qoder.Admin.MemberQuotaStatus? status)
        {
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
        /// Initializes a new instance of the <see cref="MemberQuota" /> class.
        /// </summary>
        public MemberQuota()
        {
        }

    }
}