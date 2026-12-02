
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 服务账号专属 Credits 资源包（无 `source`、`activatedAt` 字段）。
    /// </summary>
    public sealed partial class UsageServiceAccountResourcePackage
    {
        /// <summary>
        /// 资源包唯一标识。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 资源包名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 为空字符串时，组织内服务账号共享该专属包；非空时，为绑定的服务账号 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targetId")]
        public string? TargetId { get; set; }

        /// <summary>
        /// 固定为 `big_model_credits`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quotaKey")]
        public string? QuotaKey { get; set; }

        /// <summary>
        /// 状态：`active` 生效中；`exhausted` 额度已用完；`expired` 已过期；`suspended` 已暂停；`refunded` 已退款（停止后续消费，保留累计用量）；`unknown` 无法识别的状态。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.UsageServiceAccountResourcePackageStatusJsonConverter))]
        public global::Qoder.Admin.UsageServiceAccountResourcePackageStatus? Status { get; set; }

        /// <summary>
        /// 创建时间。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// 到期时间。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// 资源包总额度。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limitValue")]
        public double? LimitValue { get; set; }

        /// <summary>
        /// 资源包累计已使用额度（生命周期累计，可能超过总额度）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usedValue")]
        public double? UsedValue { get; set; }

        /// <summary>
        /// 资源包账面剩余额度，最低为 0。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remainingValue")]
        public double? RemainingValue { get; set; }

        /// <summary>
        /// 固定为 `credits`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        public string? Unit { get; set; }

        /// <summary>
        /// 资源包的消费适用条件；空数组表示不限定消费维度。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("applicabilityConditions")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.UsageApplicabilityCondition>? ApplicabilityConditions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageServiceAccountResourcePackage" /> class.
        /// </summary>
        /// <param name="id">
        /// 资源包唯一标识。
        /// </param>
        /// <param name="name">
        /// 资源包名称。
        /// </param>
        /// <param name="targetId">
        /// 为空字符串时，组织内服务账号共享该专属包；非空时，为绑定的服务账号 ID。
        /// </param>
        /// <param name="quotaKey">
        /// 固定为 `big_model_credits`。
        /// </param>
        /// <param name="status">
        /// 状态：`active` 生效中；`exhausted` 额度已用完；`expired` 已过期；`suspended` 已暂停；`refunded` 已退款（停止后续消费，保留累计用量）；`unknown` 无法识别的状态。
        /// </param>
        /// <param name="createdAt">
        /// 创建时间。
        /// </param>
        /// <param name="expiresAt">
        /// 到期时间。
        /// </param>
        /// <param name="limitValue">
        /// 资源包总额度。
        /// </param>
        /// <param name="usedValue">
        /// 资源包累计已使用额度（生命周期累计，可能超过总额度）。
        /// </param>
        /// <param name="remainingValue">
        /// 资源包账面剩余额度，最低为 0。
        /// </param>
        /// <param name="unit">
        /// 固定为 `credits`。
        /// </param>
        /// <param name="applicabilityConditions">
        /// 资源包的消费适用条件；空数组表示不限定消费维度。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageServiceAccountResourcePackage(
            string? id,
            string? name,
            string? targetId,
            string? quotaKey,
            global::Qoder.Admin.UsageServiceAccountResourcePackageStatus? status,
            global::System.DateTime? createdAt,
            global::System.DateTime? expiresAt,
            double? limitValue,
            double? usedValue,
            double? remainingValue,
            string? unit,
            global::System.Collections.Generic.IList<global::Qoder.Admin.UsageApplicabilityCondition>? applicabilityConditions)
        {
            this.Id = id;
            this.Name = name;
            this.TargetId = targetId;
            this.QuotaKey = quotaKey;
            this.Status = status;
            this.CreatedAt = createdAt;
            this.ExpiresAt = expiresAt;
            this.LimitValue = limitValue;
            this.UsedValue = usedValue;
            this.RemainingValue = remainingValue;
            this.Unit = unit;
            this.ApplicabilityConditions = applicabilityConditions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageServiceAccountResourcePackage" /> class.
        /// </summary>
        public UsageServiceAccountResourcePackage()
        {
        }

    }
}