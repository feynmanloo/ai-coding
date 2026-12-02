
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 变更操作者。
    /// </summary>
    public sealed partial class MarketChangelogOperator
    {
        /// <summary>
        /// user 或 apiKey。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MarketChangelogOperatorTypeJsonConverter))]
        public global::Qoder.Admin.MarketChangelogOperatorType? Type { get; set; }

        /// <summary>
        /// 用户ID或组织 API Key ID，不是 API Key 密钥本身。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 用户邮箱；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketChangelogOperator" /> class.
        /// </summary>
        /// <param name="type">
        /// user 或 apiKey。
        /// </param>
        /// <param name="id">
        /// 用户ID或组织 API Key ID，不是 API Key 密钥本身。
        /// </param>
        /// <param name="email">
        /// 用户邮箱；不可用时省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketChangelogOperator(
            global::Qoder.Admin.MarketChangelogOperatorType? type,
            string? id,
            string? email)
        {
            this.Type = type;
            this.Id = id;
            this.Email = email;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketChangelogOperator" /> class.
        /// </summary>
        public MarketChangelogOperator()
        {
        }

    }
}