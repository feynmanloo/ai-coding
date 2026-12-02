
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ReorderExpertCategoriesRequest
    {
        /// <summary>
        /// Example: [3, 1, 2]
        /// </summary>
        /// <example>[3, 1, 2]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("orderedIds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<long> OrderedIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReorderExpertCategoriesRequest" /> class.
        /// </summary>
        /// <param name="orderedIds">
        /// Example: [3, 1, 2]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReorderExpertCategoriesRequest(
            global::System.Collections.Generic.IList<long> orderedIds)
        {
            this.OrderedIds = orderedIds ?? throw new global::System.ArgumentNullException(nameof(orderedIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReorderExpertCategoriesRequest" /> class.
        /// </summary>
        public ReorderExpertCategoriesRequest()
        {
        }

    }
}