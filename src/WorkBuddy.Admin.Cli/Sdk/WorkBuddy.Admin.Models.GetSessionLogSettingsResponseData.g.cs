
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetSessionLogSettingsResponseData
    {
        /// <summary>
        /// 是否已开启对话日志采集<br/>
        /// Example: true
        /// </summary>
        /// <example>true</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// 当前保留天数；从未开启过时为 0<br/>
        /// Example: 7
        /// </summary>
        /// <example>7</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("retentionDays")]
        public int? RetentionDays { get; set; }

        /// <summary>
        /// 允许设置的保留天数上限（来自服务端配置，默认 7）<br/>
        /// Example: 7
        /// </summary>
        /// <example>7</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("maxRetentionDays")]
        public int? MaxRetentionDays { get; set; }

        /// <summary>
        /// 最近一次开启采集的时间；从未开启时该字段不返回<br/>
        /// Example: 2026-06-30T11:40:30+08:00
        /// </summary>
        /// <example>2026-06-30T11:40:30+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabledAt")]
        public string? EnabledAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSessionLogSettingsResponseData" /> class.
        /// </summary>
        /// <param name="enabled">
        /// 是否已开启对话日志采集<br/>
        /// Example: true
        /// </param>
        /// <param name="retentionDays">
        /// 当前保留天数；从未开启过时为 0<br/>
        /// Example: 7
        /// </param>
        /// <param name="maxRetentionDays">
        /// 允许设置的保留天数上限（来自服务端配置，默认 7）<br/>
        /// Example: 7
        /// </param>
        /// <param name="enabledAt">
        /// 最近一次开启采集的时间；从未开启时该字段不返回<br/>
        /// Example: 2026-06-30T11:40:30+08:00
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetSessionLogSettingsResponseData(
            bool? enabled,
            int? retentionDays,
            int? maxRetentionDays,
            string? enabledAt)
        {
            this.Enabled = enabled;
            this.RetentionDays = retentionDays;
            this.MaxRetentionDays = maxRetentionDays;
            this.EnabledAt = enabledAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSessionLogSettingsResponseData" /> class.
        /// </summary>
        public GetSessionLogSettingsResponseData()
        {
        }

    }
}