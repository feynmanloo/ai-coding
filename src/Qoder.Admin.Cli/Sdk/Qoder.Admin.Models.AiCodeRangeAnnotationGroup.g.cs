
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// AI 会话贡献分组。
    /// </summary>
    public sealed partial class AiCodeRangeAnnotationGroup
    {
        /// <summary>
        /// AI 会话 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conversationId")]
        public string? ConversationId { get; set; }

        /// <summary>
        /// AI 使用场景（大写）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.AiCodeSourceJsonConverter))]
        public global::Qoder.Admin.AiCodeSource? Source { get; set; }

        /// <summary>
        /// 产品类型（小写，如 `ide`）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("productType")]
        public string? ProductType { get; set; }

        /// <summary>
        /// 类型：`added`（新增）、`deleted`（删除）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.AiCodeRangeAnnotationGroupTypeJsonConverter))]
        public global::Qoder.Admin.AiCodeRangeAnnotationGroupType? Type { get; set; }

        /// <summary>
        /// 行范围列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ranges")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeLineRange>? Ranges { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeRangeAnnotationGroup" /> class.
        /// </summary>
        /// <param name="conversationId">
        /// AI 会话 ID。
        /// </param>
        /// <param name="source">
        /// AI 使用场景（大写）。
        /// </param>
        /// <param name="productType">
        /// 产品类型（小写，如 `ide`）。
        /// </param>
        /// <param name="type">
        /// 类型：`added`（新增）、`deleted`（删除）。
        /// </param>
        /// <param name="ranges">
        /// 行范围列表。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeRangeAnnotationGroup(
            string? conversationId,
            global::Qoder.Admin.AiCodeSource? source,
            string? productType,
            global::Qoder.Admin.AiCodeRangeAnnotationGroupType? type,
            global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeLineRange>? ranges)
        {
            this.ConversationId = conversationId;
            this.Source = source;
            this.ProductType = productType;
            this.Type = type;
            this.Ranges = ranges;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeRangeAnnotationGroup" /> class.
        /// </summary>
        public AiCodeRangeAnnotationGroup()
        {
        }

    }
}