
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListExpertCategoriesResponseDataItem
    {
        /// <summary>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public long? Id { get; set; }

        /// <summary>
        /// Example: 研发
        /// </summary>
        /// <example>研发</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sortOrder")]
        public int? SortOrder { get; set; }

        /// <summary>
        /// Example: 3
        /// </summary>
        /// <example>3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("relatedCount")]
        public long? RelatedCount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListExpertCategoriesResponseDataItem" /> class.
        /// </summary>
        /// <param name="id">
        /// Example: 10
        /// </param>
        /// <param name="name">
        /// Example: 研发
        /// </param>
        /// <param name="description"></param>
        /// <param name="sortOrder">
        /// Example: 1
        /// </param>
        /// <param name="relatedCount">
        /// Example: 3
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListExpertCategoriesResponseDataItem(
            long? id,
            string? name,
            string? description,
            int? sortOrder,
            long? relatedCount)
        {
            this.Id = id;
            this.Name = name;
            this.Description = description;
            this.SortOrder = sortOrder;
            this.RelatedCount = relatedCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListExpertCategoriesResponseDataItem" /> class.
        /// </summary>
        public ListExpertCategoriesResponseDataItem()
        {
        }

    }
}