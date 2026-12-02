
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DeleteSkillCategoryResponseData
    {
        /// <summary>
        /// &gt;0 表示分类下仍有资源未迁移<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("boundCount")]
        public long? BoundCount { get; set; }

        /// <summary>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("deleted")]
        public bool? Deleted { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteSkillCategoryResponseData" /> class.
        /// </summary>
        /// <param name="boundCount">
        /// &gt;0 表示分类下仍有资源未迁移<br/>
        /// Example: 0
        /// </param>
        /// <param name="deleted">
        /// Example: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeleteSkillCategoryResponseData(
            long? boundCount,
            bool? deleted)
        {
            this.BoundCount = boundCount;
            this.Deleted = deleted;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteSkillCategoryResponseData" /> class.
        /// </summary>
        public DeleteSkillCategoryResponseData()
        {
        }

    }
}