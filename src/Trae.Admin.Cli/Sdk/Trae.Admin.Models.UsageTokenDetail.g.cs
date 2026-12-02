
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// Token 用量明细。
    /// </summary>
    public sealed partial class UsageTokenDetail
    {
        /// <summary>
        /// 输入 Token 消耗数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_tokens")]
        public long? PromptTokens { get; set; }

        /// <summary>
        /// 输出 Token 消耗数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("completion_tokens")]
        public long? CompletionTokens { get; set; }

        /// <summary>
        /// Token 消耗总数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_tokens")]
        public long? TotalTokens { get; set; }

        /// <summary>
        /// 缓存创建输入 Token 数，可为 0。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_creation_input_tokens")]
        public long? CacheCreationInputTokens { get; set; }

        /// <summary>
        /// 缓存读取输入 Token 数，可为 0。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_read_input_tokens")]
        public long? CacheReadInputTokens { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageTokenDetail" /> class.
        /// </summary>
        /// <param name="promptTokens">
        /// 输入 Token 消耗数量。
        /// </param>
        /// <param name="completionTokens">
        /// 输出 Token 消耗数量。
        /// </param>
        /// <param name="totalTokens">
        /// Token 消耗总数。
        /// </param>
        /// <param name="cacheCreationInputTokens">
        /// 缓存创建输入 Token 数，可为 0。
        /// </param>
        /// <param name="cacheReadInputTokens">
        /// 缓存读取输入 Token 数，可为 0。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageTokenDetail(
            long? promptTokens,
            long? completionTokens,
            long? totalTokens,
            long? cacheCreationInputTokens,
            long? cacheReadInputTokens)
        {
            this.PromptTokens = promptTokens;
            this.CompletionTokens = completionTokens;
            this.TotalTokens = totalTokens;
            this.CacheCreationInputTokens = cacheCreationInputTokens;
            this.CacheReadInputTokens = cacheReadInputTokens;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageTokenDetail" /> class.
        /// </summary>
        public UsageTokenDetail()
        {
        }

    }
}