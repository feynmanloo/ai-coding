
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// Example: {"name":"Engineering","sortOrder":10}
    /// </summary>
    public sealed partial class CreateExtensionCategoryRequest
    {
        /// <summary>
        /// 名称，不可为空，最多 128 个 UTF-8 字节。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 排序值（int32）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sortOrder")]
        public int? SortOrder { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateExtensionCategoryRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// 名称，不可为空，最多 128 个 UTF-8 字节。
        /// </param>
        /// <param name="sortOrder">
        /// 排序值（int32）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateExtensionCategoryRequest(
            string name,
            int? sortOrder)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.SortOrder = sortOrder;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateExtensionCategoryRequest" /> class.
        /// </summary>
        public CreateExtensionCategoryRequest()
        {
        }

    }
}