
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 内容变更日志。
    /// </summary>
    public sealed partial class MarketExtensionChangelog
    {
        /// <summary>
        /// 日志ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 变更动作，例如 created、updated、scope_changed、status_changed、archived。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        public string? Action { get; set; }

        /// <summary>
        /// 变更记录中的版本。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// 变更记录中的下发范围。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        public string? Scope { get; set; }

        /// <summary>
        /// 变更记录中的状态。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string? Status { get; set; }

        /// <summary>
        /// 变更说明。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("changeNote")]
        public string? ChangeNote { get; set; }

        /// <summary>
        /// 变更操作者。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operator")]
        public global::Qoder.Admin.MarketChangelogOperator? Operator { get; set; }

        /// <summary>
        /// 创建时间，RFC3339 格式；未提供时可能为空字符串。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public string? CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtensionChangelog" /> class.
        /// </summary>
        /// <param name="id">
        /// 日志ID。
        /// </param>
        /// <param name="action">
        /// 变更动作，例如 created、updated、scope_changed、status_changed、archived。
        /// </param>
        /// <param name="version">
        /// 变更记录中的版本。
        /// </param>
        /// <param name="scope">
        /// 变更记录中的下发范围。
        /// </param>
        /// <param name="status">
        /// 变更记录中的状态。
        /// </param>
        /// <param name="changeNote">
        /// 变更说明。
        /// </param>
        /// <param name="operator">
        /// 变更操作者。
        /// </param>
        /// <param name="createdAt">
        /// 创建时间，RFC3339 格式；未提供时可能为空字符串。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketExtensionChangelog(
            string? id,
            string? action,
            string? version,
            string? scope,
            string? status,
            string? changeNote,
            global::Qoder.Admin.MarketChangelogOperator? @operator,
            string? createdAt)
        {
            this.Id = id;
            this.Action = action;
            this.Version = version;
            this.Scope = scope;
            this.Status = status;
            this.ChangeNote = changeNote;
            this.Operator = @operator;
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketExtensionChangelog" /> class.
        /// </summary>
        public MarketExtensionChangelog()
        {
        }

    }
}