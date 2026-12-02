
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateSessionLogSettingsRequest
    {
        /// <summary>
        /// 是否开启对话日志采集（必填）<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        /// 保留天数，省略则保留原有取值；上限见「查询对话日志设置」的 maxRetentionDays<br/>
        /// Example: 7
        /// </summary>
        /// <example>7</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("retentionDays")]
        public int? RetentionDays { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateSessionLogSettingsRequest" /> class.
        /// </summary>
        /// <param name="enabled">
        /// 是否开启对话日志采集（必填）<br/>
        /// Example: true
        /// </param>
        /// <param name="retentionDays">
        /// 保留天数，省略则保留原有取值；上限见「查询对话日志设置」的 maxRetentionDays<br/>
        /// Example: 7
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateSessionLogSettingsRequest(
            bool enabled,
            int? retentionDays)
        {
            this.Enabled = enabled;
            this.RetentionDays = retentionDays;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateSessionLogSettingsRequest" /> class.
        /// </summary>
        public UpdateSessionLogSettingsRequest()
        {
        }

    }
}