
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 邀请链接设置。
    /// </summary>
    public sealed partial class InvitationLinkSettings
    {
        /// <summary>
        /// 邀请链接是否启用；未配置时为 `false`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InvitationLinkSettings" /> class.
        /// </summary>
        /// <param name="enabled">
        /// 邀请链接是否启用；未配置时为 `false`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InvitationLinkSettings(
            bool? enabled)
        {
            this.Enabled = enabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InvitationLinkSettings" /> class.
        /// </summary>
        public InvitationLinkSettings()
        {
        }

    }
}