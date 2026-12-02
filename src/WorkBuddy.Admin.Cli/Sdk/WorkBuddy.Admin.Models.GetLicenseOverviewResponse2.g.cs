
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetLicenseOverviewResponse2
    {
        /// <summary>
        /// License 概览
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.GetLicenseOverviewResponseData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetLicenseOverviewResponse2" /> class.
        /// </summary>
        /// <param name="data">
        /// License 概览
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetLicenseOverviewResponse2(
            global::WorkBuddy.Admin.GetLicenseOverviewResponseData? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetLicenseOverviewResponse2" /> class.
        /// </summary>
        public GetLicenseOverviewResponse2()
        {
        }

    }
}