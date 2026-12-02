
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetActiveUserCountData
    {
        /// <summary>
        /// 所有客户端去重后的活跃成员总数。同一成员在多个客户端上活跃只计算一次。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_active_users")]
        public long? TotalActiveUsers { get; set; }

        /// <summary>
        /// TRAE 中的活跃成员数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ide_active_users")]
        public long? IdeActiveUsers { get; set; }

        /// <summary>
        /// TRAE Plugin 中的活跃成员数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("plugin_active_users")]
        public long? PluginActiveUsers { get; set; }

        /// <summary>
        /// TRAE CLI 中的活跃成员数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cli_active_users")]
        public long? CliActiveUsers { get; set; }

        /// <summary>
        /// TraeWork 桌面版 Code 模式中的活跃成员数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("solo_desktop_code_active_users")]
        public long? SoloDesktopCodeActiveUsers { get; set; }

        /// <summary>
        /// TraeWork 桌面版 Work 模式中的活跃成员数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("solo_desktop_work_active_users")]
        public long? SoloDesktopWorkActiveUsers { get; set; }

        /// <summary>
        /// TraeWork 网页版 Code 模式中的活跃成员数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("solo_web_code_active_users")]
        public long? SoloWebCodeActiveUsers { get; set; }

        /// <summary>
        /// TraeWork 网页版 Work 模式中的活跃成员数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("solo_web_work_active_users")]
        public long? SoloWebWorkActiveUsers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetActiveUserCountData" /> class.
        /// </summary>
        /// <param name="totalActiveUsers">
        /// 所有客户端去重后的活跃成员总数。同一成员在多个客户端上活跃只计算一次。
        /// </param>
        /// <param name="ideActiveUsers">
        /// TRAE 中的活跃成员数。
        /// </param>
        /// <param name="pluginActiveUsers">
        /// TRAE Plugin 中的活跃成员数。
        /// </param>
        /// <param name="cliActiveUsers">
        /// TRAE CLI 中的活跃成员数。
        /// </param>
        /// <param name="soloDesktopCodeActiveUsers">
        /// TraeWork 桌面版 Code 模式中的活跃成员数。
        /// </param>
        /// <param name="soloDesktopWorkActiveUsers">
        /// TraeWork 桌面版 Work 模式中的活跃成员数。
        /// </param>
        /// <param name="soloWebCodeActiveUsers">
        /// TraeWork 网页版 Code 模式中的活跃成员数。
        /// </param>
        /// <param name="soloWebWorkActiveUsers">
        /// TraeWork 网页版 Work 模式中的活跃成员数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetActiveUserCountData(
            long? totalActiveUsers,
            long? ideActiveUsers,
            long? pluginActiveUsers,
            long? cliActiveUsers,
            long? soloDesktopCodeActiveUsers,
            long? soloDesktopWorkActiveUsers,
            long? soloWebCodeActiveUsers,
            long? soloWebWorkActiveUsers)
        {
            this.TotalActiveUsers = totalActiveUsers;
            this.IdeActiveUsers = ideActiveUsers;
            this.PluginActiveUsers = pluginActiveUsers;
            this.CliActiveUsers = cliActiveUsers;
            this.SoloDesktopCodeActiveUsers = soloDesktopCodeActiveUsers;
            this.SoloDesktopWorkActiveUsers = soloDesktopWorkActiveUsers;
            this.SoloWebCodeActiveUsers = soloWebCodeActiveUsers;
            this.SoloWebWorkActiveUsers = soloWebWorkActiveUsers;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetActiveUserCountData" /> class.
        /// </summary>
        public GetActiveUserCountData()
        {
        }

    }
}