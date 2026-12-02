
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetResourcesOverviewResponseDataItemUpcomingSource
    {
        /// <summary>
        /// 来源类型，取值同 sources[].sourceType<br/>
        /// Example: additionalPackage
        /// </summary>
        /// <example>additionalPackage</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sourceType")]
        public string? SourceType { get; set; }

        /// <summary>
        /// 该待生效包的容量<br/>
        /// Example: 200000
        /// </summary>
        /// <example>200000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        public long? Total { get; set; }

        /// <summary>
        /// 生效时间（RFC3339）<br/>
        /// Example: 2026-10-01T00:00:00+08:00
        /// </summary>
        /// <example>2026-10-01T00:00:00+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("effectiveAt")]
        public string? EffectiveAt { get; set; }

        /// <summary>
        /// 到期时间（RFC3339）<br/>
        /// Example: 2027-04-01T00:00:00+08:00
        /// </summary>
        /// <example>2027-04-01T00:00:00+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public string? ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetResourcesOverviewResponseDataItemUpcomingSource" /> class.
        /// </summary>
        /// <param name="sourceType">
        /// 来源类型，取值同 sources[].sourceType<br/>
        /// Example: additionalPackage
        /// </param>
        /// <param name="total">
        /// 该待生效包的容量<br/>
        /// Example: 200000
        /// </param>
        /// <param name="effectiveAt">
        /// 生效时间（RFC3339）<br/>
        /// Example: 2026-10-01T00:00:00+08:00
        /// </param>
        /// <param name="expiresAt">
        /// 到期时间（RFC3339）<br/>
        /// Example: 2027-04-01T00:00:00+08:00
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetResourcesOverviewResponseDataItemUpcomingSource(
            string? sourceType,
            long? total,
            string? effectiveAt,
            string? expiresAt)
        {
            this.SourceType = sourceType;
            this.Total = total;
            this.EffectiveAt = effectiveAt;
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetResourcesOverviewResponseDataItemUpcomingSource" /> class.
        /// </summary>
        public GetResourcesOverviewResponseDataItemUpcomingSource()
        {
        }

    }
}