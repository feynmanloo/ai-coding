
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 集合的市场可见范围。
    /// </summary>
    public sealed partial class MarketVisibility
    {
        /// <summary>
        /// none：全员不可见；all：全员可见；group：指定群组可见。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MarketVisibilityScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qoder.Admin.MarketVisibilityScope Scope { get; set; }

        /// <summary>
        /// 仅 scope=group 时必填且非空，最多 1000 个本组织群组ID（群组 API 返回的 `id`），不得重复；其他 scope 省略或传 []。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targetGroupIds")]
        public global::System.Collections.Generic.IList<string>? TargetGroupIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketVisibility" /> class.
        /// </summary>
        /// <param name="scope">
        /// none：全员不可见；all：全员可见；group：指定群组可见。
        /// </param>
        /// <param name="targetGroupIds">
        /// 仅 scope=group 时必填且非空，最多 1000 个本组织群组ID（群组 API 返回的 `id`），不得重复；其他 scope 省略或传 []。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketVisibility(
            global::Qoder.Admin.MarketVisibilityScope scope,
            global::System.Collections.Generic.IList<string>? targetGroupIds)
        {
            this.Scope = scope;
            this.TargetGroupIds = targetGroupIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketVisibility" /> class.
        /// </summary>
        public MarketVisibility()
        {
        }

    }
}