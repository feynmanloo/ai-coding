
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 组织共享资源包。
    /// </summary>
    public sealed partial class UsageResourcePackage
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
        /// 来源：`purchased` 购买；`bonus` 运营赠送；`trial` 试用；`carryOver` 版本结转；`refund` 退款补偿发放（资源包来源，不是退款状态）；`dev` 开发用途；`sales` 销售用途；`unknown` 无法识别的来源。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.UsageResourcePackageSourceJsonConverter))]
        public global::Qoder.Admin.UsageResourcePackageSource? Source { get; set; }

        /// <summary>
        /// 状态：`active` 生效中（仍需结合到期时间及其他消费条件判断）；`exhausted` 额度已用完；`expired` 已过期；`suspended` 已暂停；`unknown` 无法识别的状态。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.UsageResourcePackageStatusJsonConverter))]
        public global::Qoder.Admin.UsageResourcePackageStatus? Status { get; set; }

        /// <summary>
        /// 激活时间；没有激活时间时不返回该字段。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("activatedAt")]
        public global::System.DateTime? ActivatedAt { get; set; }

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
        /// 资源包账面剩余额度。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("remainingValue")]
        public double? RemainingValue { get; set; }

        /// <summary>
        /// 额度单位，例如 `credits`；以实际返回值为准。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        public string? Unit { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageResourcePackage" /> class.
        /// </summary>
        /// <param name="id">
        /// 资源包唯一标识。
        /// </param>
        /// <param name="name">
        /// 资源包名称。
        /// </param>
        /// <param name="source">
        /// 来源：`purchased` 购买；`bonus` 运营赠送；`trial` 试用；`carryOver` 版本结转；`refund` 退款补偿发放（资源包来源，不是退款状态）；`dev` 开发用途；`sales` 销售用途；`unknown` 无法识别的来源。
        /// </param>
        /// <param name="status">
        /// 状态：`active` 生效中（仍需结合到期时间及其他消费条件判断）；`exhausted` 额度已用完；`expired` 已过期；`suspended` 已暂停；`unknown` 无法识别的状态。
        /// </param>
        /// <param name="activatedAt">
        /// 激活时间；没有激活时间时不返回该字段。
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
        /// 资源包账面剩余额度。
        /// </param>
        /// <param name="unit">
        /// 额度单位，例如 `credits`；以实际返回值为准。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageResourcePackage(
            string? id,
            string? name,
            global::Qoder.Admin.UsageResourcePackageSource? source,
            global::Qoder.Admin.UsageResourcePackageStatus? status,
            global::System.DateTime? activatedAt,
            global::System.DateTime? expiresAt,
            double? limitValue,
            double? usedValue,
            double? remainingValue,
            string? unit)
        {
            this.Id = id;
            this.Name = name;
            this.Source = source;
            this.Status = status;
            this.ActivatedAt = activatedAt;
            this.ExpiresAt = expiresAt;
            this.LimitValue = limitValue;
            this.UsedValue = usedValue;
            this.RemainingValue = remainingValue;
            this.Unit = unit;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageResourcePackage" /> class.
        /// </summary>
        public UsageResourcePackage()
        {
        }

    }
}