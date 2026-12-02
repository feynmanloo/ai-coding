
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 配额汇总。
    /// </summary>
    public sealed partial class MemberQuotaSummary
    {
        /// <summary>
        /// 已使用量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usedValue")]
        public double? UsedValue { get; set; }

        /// <summary>
        /// 配额上限（共享额度中 `-1` 表示不限制）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limitValue")]
        public double? LimitValue { get; set; }

        /// <summary>
        /// 单位（如 `credits`）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        public string? Unit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberQuotaSummary" /> class.
        /// </summary>
        /// <param name="usedValue">
        /// 已使用量。
        /// </param>
        /// <param name="limitValue">
        /// 配额上限（共享额度中 `-1` 表示不限制）。
        /// </param>
        /// <param name="unit">
        /// 单位（如 `credits`）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MemberQuotaSummary(
            double? usedValue,
            double? limitValue,
            string? unit)
        {
            this.UsedValue = usedValue;
            this.LimitValue = limitValue;
            this.Unit = unit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MemberQuotaSummary" /> class.
        /// </summary>
        public MemberQuotaSummary()
        {
        }

    }
}