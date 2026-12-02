
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 折算后的实际扣费金额。仅统计 TRAE 内置模型的金额；企业自定义模型的金额字段返回 `0.000000`。<br/>
    /// 金额均为十进制字符串，固定保留 6 位小数，例如 `1.500000`。
    /// </summary>
    public sealed partial class UsageAmount
    {
        /// <summary>
        /// 折算后，所使用的基础会话额度对应的金额消耗。<br/>
        /// Example: 1.500000
        /// </summary>
        /// <example>1.500000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("basic_amount")]
        public string? BasicAmount { get; set; }

        /// <summary>
        /// 折算后的按量计费消耗金额。<br/>
        /// Example: 1.500000
        /// </summary>
        /// <example>1.500000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pay_go_amount")]
        public string? PayGoAmount { get; set; }

        /// <summary>
        /// 折算后的总消耗金额，即 `basic_amount` 与 `pay_go_amount` 之和。<br/>
        /// Example: 3.000000
        /// </summary>
        /// <example>3.000000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_amount")]
        public string? TotalAmount { get; set; }

        /// <summary>
        /// 扣费金额的币种：<br/>
        /// - `CNY`：人民币<br/>
        /// - `USD`：美金
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("currency")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.UsageCurrencyJsonConverter))]
        public global::Trae.Admin.UsageCurrency? Currency { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageAmount" /> class.
        /// </summary>
        /// <param name="basicAmount">
        /// 折算后，所使用的基础会话额度对应的金额消耗。<br/>
        /// Example: 1.500000
        /// </param>
        /// <param name="payGoAmount">
        /// 折算后的按量计费消耗金额。<br/>
        /// Example: 1.500000
        /// </param>
        /// <param name="totalAmount">
        /// 折算后的总消耗金额，即 `basic_amount` 与 `pay_go_amount` 之和。<br/>
        /// Example: 3.000000
        /// </param>
        /// <param name="currency">
        /// 扣费金额的币种：<br/>
        /// - `CNY`：人民币<br/>
        /// - `USD`：美金
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageAmount(
            string? basicAmount,
            string? payGoAmount,
            string? totalAmount,
            global::Trae.Admin.UsageCurrency? currency)
        {
            this.BasicAmount = basicAmount;
            this.PayGoAmount = payGoAmount;
            this.TotalAmount = totalAmount;
            this.Currency = currency;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageAmount" /> class.
        /// </summary>
        public UsageAmount()
        {
        }

    }
}