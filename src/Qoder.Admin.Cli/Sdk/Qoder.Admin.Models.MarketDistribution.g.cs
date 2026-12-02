
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 内容的下发范围和客户端启用策略。新上传或注册时省略则默认 scope=none、clientPolicy=configurable。
    /// </summary>
    public sealed partial class MarketDistribution
    {
        /// <summary>
        /// none：不下发；all：全员；group：指定群组。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MarketDistributionScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qoder.Admin.MarketDistributionScope Scope { get; set; }

        /// <summary>
        /// 仅 scope=group 时必填且非空，最多 1000 个本组织群组ID，不得重复；其他 scope 省略或传 []。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("targetGroupIds")]
        public global::System.Collections.Generic.IList<string>? TargetGroupIds { get; set; }

        /// <summary>
        /// configurable：允许用户配置启停；force_enabled：可见且强制启用；silent_enabled：静默启用。scope 非 none 时请求必填。历史内容无法映射到上述策略时，响应可为 null。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientPolicy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MarketDistributionClientPolicyJsonConverter))]
        public global::Qoder.Admin.MarketDistributionClientPolicy? ClientPolicy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketDistribution" /> class.
        /// </summary>
        /// <param name="scope">
        /// none：不下发；all：全员；group：指定群组。
        /// </param>
        /// <param name="targetGroupIds">
        /// 仅 scope=group 时必填且非空，最多 1000 个本组织群组ID，不得重复；其他 scope 省略或传 []。
        /// </param>
        /// <param name="clientPolicy">
        /// configurable：允许用户配置启停；force_enabled：可见且强制启用；silent_enabled：静默启用。scope 非 none 时请求必填。历史内容无法映射到上述策略时，响应可为 null。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketDistribution(
            global::Qoder.Admin.MarketDistributionScope scope,
            global::System.Collections.Generic.IList<string>? targetGroupIds,
            global::Qoder.Admin.MarketDistributionClientPolicy? clientPolicy)
        {
            this.Scope = scope;
            this.TargetGroupIds = targetGroupIds;
            this.ClientPolicy = clientPolicy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketDistribution" /> class.
        /// </summary>
        public MarketDistribution()
        {
        }

    }
}