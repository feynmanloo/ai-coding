
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryDashboardMemberDataRequest
    {
        /// <summary>
        /// 时间范围筛选
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeRange")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.TimeRange TimeRange { get; set; }

        /// <summary>
        /// 成员筛选
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberFilter")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.MemberFilter MemberFilter { get; set; }

        /// <summary>
        /// 客户端筛选
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientFilter")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.ClientFilter ClientFilter { get; set; }

        /// <summary>
        /// 插件版本筛选
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pluginFilter")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.PluginFilter PluginFilter { get; set; }

        /// <summary>
        /// 分页参数
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pagination")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.QueryDashboardMemberDataRequestPagination Pagination { get; set; }

        /// <summary>
        /// 成员数据模块特定筛选条件
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberOptions")]
        public global::WorkBuddy.Admin.QueryDashboardMemberDataRequestMemberOptions? MemberOptions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardMemberDataRequest" /> class.
        /// </summary>
        /// <param name="timeRange">
        /// 时间范围筛选
        /// </param>
        /// <param name="memberFilter">
        /// 成员筛选
        /// </param>
        /// <param name="clientFilter">
        /// 客户端筛选
        /// </param>
        /// <param name="pluginFilter">
        /// 插件版本筛选
        /// </param>
        /// <param name="pagination">
        /// 分页参数
        /// </param>
        /// <param name="memberOptions">
        /// 成员数据模块特定筛选条件
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardMemberDataRequest(
            global::WorkBuddy.Admin.TimeRange timeRange,
            global::WorkBuddy.Admin.MemberFilter memberFilter,
            global::WorkBuddy.Admin.ClientFilter clientFilter,
            global::WorkBuddy.Admin.PluginFilter pluginFilter,
            global::WorkBuddy.Admin.QueryDashboardMemberDataRequestPagination pagination,
            global::WorkBuddy.Admin.QueryDashboardMemberDataRequestMemberOptions? memberOptions)
        {
            this.TimeRange = timeRange ?? throw new global::System.ArgumentNullException(nameof(timeRange));
            this.MemberFilter = memberFilter ?? throw new global::System.ArgumentNullException(nameof(memberFilter));
            this.ClientFilter = clientFilter ?? throw new global::System.ArgumentNullException(nameof(clientFilter));
            this.PluginFilter = pluginFilter ?? throw new global::System.ArgumentNullException(nameof(pluginFilter));
            this.Pagination = pagination ?? throw new global::System.ArgumentNullException(nameof(pagination));
            this.MemberOptions = memberOptions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardMemberDataRequest" /> class.
        /// </summary>
        public QueryDashboardMemberDataRequest()
        {
        }

    }
}