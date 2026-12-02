
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateUsageDepartmentQuotaRequest
    {
        /// <summary>
        /// 限量类型：limited（有限量）、unlimited（不限量）<br/>
        /// Example: limited
        /// </summary>
        /// <example>limited</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("limitType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.UpdateUsageDepartmentQuotaRequestLimitTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaRequestLimitType LimitType { get; set; }

        /// <summary>
        /// 新限量值（Credits），limitType=limited 时必填，取值范围 1 ~ 999999999（如需不限量请设置 limitType=unlimited）<br/>
        /// Example: 3000
        /// </summary>
        /// <example>3000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("newLimit")]
        public long? NewLimit { get; set; }

        /// <summary>
        /// 周期类型，默认 MONTHLY（可不传）<br/>
        /// Example: MONTHLY
        /// </summary>
        /// <example>MONTHLY</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cycleType")]
        public string? CycleType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsageDepartmentQuotaRequest" /> class.
        /// </summary>
        /// <param name="limitType">
        /// 限量类型：limited（有限量）、unlimited（不限量）<br/>
        /// Example: limited
        /// </param>
        /// <param name="newLimit">
        /// 新限量值（Credits），limitType=limited 时必填，取值范围 1 ~ 999999999（如需不限量请设置 limitType=unlimited）<br/>
        /// Example: 3000
        /// </param>
        /// <param name="cycleType">
        /// 周期类型，默认 MONTHLY（可不传）<br/>
        /// Example: MONTHLY
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateUsageDepartmentQuotaRequest(
            global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaRequestLimitType limitType,
            long? newLimit,
            string? cycleType)
        {
            this.LimitType = limitType;
            this.NewLimit = newLimit;
            this.CycleType = cycleType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsageDepartmentQuotaRequest" /> class.
        /// </summary>
        public UpdateUsageDepartmentQuotaRequest()
        {
        }

    }
}