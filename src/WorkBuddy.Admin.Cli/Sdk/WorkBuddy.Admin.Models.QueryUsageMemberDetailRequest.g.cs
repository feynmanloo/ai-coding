
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryUsageMemberDetailRequest
    {
        /// <summary>
        /// 查询时间范围（必填）。支持 RFC3339 / DateTime / DateOnly 三种格式。version=2 时：startTime 不可早于今天往前 90 天，且 startTime~endTime 跨度不超过 31 个日历日。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timeRange")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.QueryUsageMemberDetailRequestTimeRange TimeRange { get; set; }

        /// <summary>
        /// Example: [dept-001]
        /// </summary>
        /// <example>[dept-001]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("departmentIds")]
        public global::System.Collections.Generic.IList<string>? DepartmentIds { get; set; }

        /// <summary>
        /// Example: [8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c]
        /// </summary>
        /// <example>[8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </summary>
        /// <example>[2e9ab64edad74b8caa31fa5272d7ab67]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidAliasIds")]
        public global::System.Collections.Generic.IList<string>? OneidAliasIds { get; set; }

        /// <summary>
        /// Example: [chat.completion, inline.completion]
        /// </summary>
        /// <example>[chat.completion, inline.completion]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("eventTypes")]
        public global::System.Collections.Generic.IList<string>? EventTypes { get; set; }

        /// <summary>
        /// 仅旧分页模式 version=0/1 支持；version=2 不支持，传入会返回 400<br/>
        /// Example: [user]
        /// </summary>
        /// <example>[user]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("principalTypes")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType>? PrincipalTypes { get; set; }

        /// <summary>
        /// 【V1 专用】页码，从 1 开始；version=2 时忽略<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageNum")]
        public int? PageNum { get; set; }

        /// <summary>
        /// 每页大小，最大 1000，超出返回 400（BATCH_SIZE_EXCEEDED）；V1/V2 均生效<br/>
        /// Default Value: 100<br/>
        /// Example: 100
        /// </summary>
        /// <example>100</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageSize")]
        public int? PageSize { get; set; }

        /// <summary>
        /// 按用户组过滤（可选）<br/>
        /// Example: g-7f6a8b
        /// </summary>
        /// <example>g-7f6a8b</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupId")]
        public string? GroupId { get; set; }

        /// <summary>
        /// 分页模式：0/1=兼容模式（pageNum/pageSize 翻页）；2=游标模式（pageToken/nextPageToken 翻页，可拉全量）<br/>
        /// Default Value: 0<br/>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public int? Version { get; set; }

        /// <summary>
        /// 【V2 专用】游标。首页留空；后续请求填上一页响应返回的 nextPageToken
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageToken")]
        public string? PageToken { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMemberDetailRequest" /> class.
        /// </summary>
        /// <param name="timeRange">
        /// 查询时间范围（必填）。支持 RFC3339 / DateTime / DateOnly 三种格式。version=2 时：startTime 不可早于今天往前 90 天，且 startTime~endTime 跨度不超过 31 个日历日。
        /// </param>
        /// <param name="departmentIds">
        /// Example: [dept-001]
        /// </param>
        /// <param name="userIds">
        /// Example: [8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c]
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="eventTypes">
        /// Example: [chat.completion, inline.completion]
        /// </param>
        /// <param name="principalTypes">
        /// 仅旧分页模式 version=0/1 支持；version=2 不支持，传入会返回 400<br/>
        /// Example: [user]
        /// </param>
        /// <param name="pageNum">
        /// 【V1 专用】页码，从 1 开始；version=2 时忽略<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小，最大 1000，超出返回 400（BATCH_SIZE_EXCEEDED）；V1/V2 均生效<br/>
        /// Default Value: 100<br/>
        /// Example: 100
        /// </param>
        /// <param name="groupId">
        /// 按用户组过滤（可选）<br/>
        /// Example: g-7f6a8b
        /// </param>
        /// <param name="version">
        /// 分页模式：0/1=兼容模式（pageNum/pageSize 翻页）；2=游标模式（pageToken/nextPageToken 翻页，可拉全量）<br/>
        /// Default Value: 0<br/>
        /// Example: 2
        /// </param>
        /// <param name="pageToken">
        /// 【V2 专用】游标。首页留空；后续请求填上一页响应返回的 nextPageToken
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryUsageMemberDetailRequest(
            global::WorkBuddy.Admin.QueryUsageMemberDetailRequestTimeRange timeRange,
            global::System.Collections.Generic.IList<string>? departmentIds,
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? oneidAliasIds,
            global::System.Collections.Generic.IList<string>? eventTypes,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType>? principalTypes,
            int? pageNum,
            int? pageSize,
            string? groupId,
            int? version,
            string? pageToken)
        {
            this.TimeRange = timeRange ?? throw new global::System.ArgumentNullException(nameof(timeRange));
            this.DepartmentIds = departmentIds;
            this.UserIds = userIds;
            this.OneidAliasIds = oneidAliasIds;
            this.EventTypes = eventTypes;
            this.PrincipalTypes = principalTypes;
            this.PageNum = pageNum;
            this.PageSize = pageSize;
            this.GroupId = groupId;
            this.Version = version;
            this.PageToken = pageToken;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMemberDetailRequest" /> class.
        /// </summary>
        public QueryUsageMemberDetailRequest()
        {
        }

    }
}