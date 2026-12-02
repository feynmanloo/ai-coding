
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 席位·月余额批次。
    /// </summary>
    public sealed partial class UsageSeatMonthBatch
    {
        /// <summary>
        /// 席位·月批次 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 关联兑换码记录 ID，不是兑换码明文，可能为空或不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redemptionCodeId")]
        public string? RedemptionCodeId { get; set; }

        /// <summary>
        /// 批次状态：`active` 生效中；`exhausted` 已用尽；`expired` 已过期（后台异步刷新）；`refunded` 已退款作废。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.UsageSeatMonthBatchStatusJsonConverter))]
        public global::Qoder.Admin.UsageSeatMonthBatchStatus? Status { get; set; }

        /// <summary>
        /// 来源渠道，例如兑换码（`REDEMPTION_CODE`）、年包返还（`ANNUAL_RETURN`）、云市场等，可能为空或不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceChannel")]
        public string? SourceChannel { get; set; }

        /// <summary>
        /// 三方实例 ID，可能为空或不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("thirdPartyInstanceId")]
        public string? ThirdPartyInstanceId { get; set; }

        /// <summary>
        /// 三方商品码，可能为空或不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("productCode")]
        public string? ProductCode { get; set; }

        /// <summary>
        /// 是否参与云市场用量上报。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reportRequired")]
        public bool? ReportRequired { get; set; }

        /// <summary>
        /// 该批次原始席位·月总量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalSeatMonths")]
        public double? TotalSeatMonths { get; set; }

        /// <summary>
        /// 该批次已消耗席位·月。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usedSeatMonths")]
        public double? UsedSeatMonths { get; set; }

        /// <summary>
        /// 该批次剩余席位·月。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remainingSeatMonths")]
        public double? RemainingSeatMonths { get; set; }

        /// <summary>
        /// 生效时间（RFC 3339 / ISO 8601，UTC）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("effectiveAt")]
        public global::System.DateTime? EffectiveAt { get; set; }

        /// <summary>
        /// 到期时间（RFC 3339 / ISO 8601，UTC）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// 创建时间（RFC 3339 / ISO 8601，UTC）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// 更新时间（RFC 3339 / ISO 8601，UTC）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSeatMonthBatch" /> class.
        /// </summary>
        /// <param name="id">
        /// 席位·月批次 ID。
        /// </param>
        /// <param name="redemptionCodeId">
        /// 关联兑换码记录 ID，不是兑换码明文，可能为空或不返回。
        /// </param>
        /// <param name="status">
        /// 批次状态：`active` 生效中；`exhausted` 已用尽；`expired` 已过期（后台异步刷新）；`refunded` 已退款作废。
        /// </param>
        /// <param name="sourceChannel">
        /// 来源渠道，例如兑换码（`REDEMPTION_CODE`）、年包返还（`ANNUAL_RETURN`）、云市场等，可能为空或不返回。
        /// </param>
        /// <param name="thirdPartyInstanceId">
        /// 三方实例 ID，可能为空或不返回。
        /// </param>
        /// <param name="productCode">
        /// 三方商品码，可能为空或不返回。
        /// </param>
        /// <param name="reportRequired">
        /// 是否参与云市场用量上报。
        /// </param>
        /// <param name="totalSeatMonths">
        /// 该批次原始席位·月总量。
        /// </param>
        /// <param name="usedSeatMonths">
        /// 该批次已消耗席位·月。
        /// </param>
        /// <param name="remainingSeatMonths">
        /// 该批次剩余席位·月。
        /// </param>
        /// <param name="effectiveAt">
        /// 生效时间（RFC 3339 / ISO 8601，UTC）。
        /// </param>
        /// <param name="expiresAt">
        /// 到期时间（RFC 3339 / ISO 8601，UTC）。
        /// </param>
        /// <param name="createdAt">
        /// 创建时间（RFC 3339 / ISO 8601，UTC）。
        /// </param>
        /// <param name="updatedAt">
        /// 更新时间（RFC 3339 / ISO 8601，UTC）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageSeatMonthBatch(
            string? id,
            string? redemptionCodeId,
            global::Qoder.Admin.UsageSeatMonthBatchStatus? status,
            string? sourceChannel,
            string? thirdPartyInstanceId,
            string? productCode,
            bool? reportRequired,
            double? totalSeatMonths,
            double? usedSeatMonths,
            double? remainingSeatMonths,
            global::System.DateTime? effectiveAt,
            global::System.DateTime? expiresAt,
            global::System.DateTime? createdAt,
            global::System.DateTime? updatedAt)
        {
            this.Id = id;
            this.RedemptionCodeId = redemptionCodeId;
            this.Status = status;
            this.SourceChannel = sourceChannel;
            this.ThirdPartyInstanceId = thirdPartyInstanceId;
            this.ProductCode = productCode;
            this.ReportRequired = reportRequired;
            this.TotalSeatMonths = totalSeatMonths;
            this.UsedSeatMonths = usedSeatMonths;
            this.RemainingSeatMonths = remainingSeatMonths;
            this.EffectiveAt = effectiveAt;
            this.ExpiresAt = expiresAt;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageSeatMonthBatch" /> class.
        /// </summary>
        public UsageSeatMonthBatch()
        {
        }

    }
}