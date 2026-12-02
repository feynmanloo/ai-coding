
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListConnectorsResponseData
    {
        /// <summary>
        /// Example: 12
        /// </summary>
        /// <example>12</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("total")]
        public int? Total { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListConnectorsResponseDataItem>? Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListConnectorsResponseData" /> class.
        /// </summary>
        /// <param name="total">
        /// Example: 12
        /// </param>
        /// <param name="items"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListConnectorsResponseData(
            int? total,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListConnectorsResponseDataItem>? items)
        {
            this.Total = total;
            this.Items = items;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListConnectorsResponseData" /> class.
        /// </summary>
        public ListConnectorsResponseData()
        {
        }

    }
}