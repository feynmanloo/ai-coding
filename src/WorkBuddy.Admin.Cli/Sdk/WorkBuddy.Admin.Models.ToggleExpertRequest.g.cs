
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ToggleExpertRequest
    {
        /// <summary>
        /// true=启用，false=禁用<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        /// 禁用时必填<br/>
        /// Example: 下线整改
        /// </summary>
        /// <example>下线整改</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabledReason")]
        public string? DisabledReason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ToggleExpertRequest" /> class.
        /// </summary>
        /// <param name="enabled">
        /// true=启用，false=禁用<br/>
        /// Example: false
        /// </param>
        /// <param name="disabledReason">
        /// 禁用时必填<br/>
        /// Example: 下线整改
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ToggleExpertRequest(
            bool enabled,
            string? disabledReason)
        {
            this.Enabled = enabled;
            this.DisabledReason = disabledReason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ToggleExpertRequest" /> class.
        /// </summary>
        public ToggleExpertRequest()
        {
        }

    }
}