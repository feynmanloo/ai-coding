
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryUsageMembersRequest
    {
        /// <summary>
        /// 用户 UUID 列表（推荐使用，与 userNames 至少提供一个），必须为标准 UUID 格式<br/>
        /// Example: [9f6fa994-1a55-46bc-8e81-1f0d9b687693]
        /// </summary>
        /// <example>[9f6fa994-1a55-46bc-8e81-1f0d9b687693]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 用户名列表（与 userIds 至少提供一个），单次最多 20 个。 ⚠️ 含特殊符号、空格、中英文混排、全半角差异、Emoji 等字符时可能无法匹配， 优先推荐使用 userIds。<br/>
        /// Example: [user001, user002]
        /// </summary>
        /// <example>[user001, user002]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userNames")]
        public global::System.Collections.Generic.IList<string>? UserNames { get; set; }

        /// <summary>
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </summary>
        /// <example>[2e9ab64edad74b8caa31fa5272d7ab67]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidAliasIds")]
        public global::System.Collections.Generic.IList<string>? OneidAliasIds { get; set; }

        /// <summary>
        /// 页码，从 1 开始，默认 1<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageNum")]
        public int? PageNum { get; set; }

        /// <summary>
        /// 每页大小，默认 20，最大 500<br/>
        /// Example: 20
        /// </summary>
        /// <example>20</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageSize")]
        public int? PageSize { get; set; }

        /// <summary>
        /// 用量统计开始时间（ISO 8601，含时区），可选<br/>
        /// Example: 2025-01-01T00:00:00+08:00
        /// </summary>
        /// <example>2025-01-01T00:00:00+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("startTime")]
        public global::System.DateTime? StartTime { get; set; }

        /// <summary>
        /// 用量统计结束时间（ISO 8601，含时区），可选<br/>
        /// Example: 2025-01-31T23:59:59+08:00
        /// </summary>
        /// <example>2025-01-31T23:59:59+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("endTime")]
        public global::System.DateTime? EndTime { get; set; }

        /// <summary>
        /// 客户端授权状态筛选，可选。空串或不传表示全部（默认）； authorized 仅返回已授权成员，unauthorized 仅返回未授权成员。 授权状态严格指成员是否持有客户端授权，与账号启用状态、成员审核状态无关。 过滤在分页之前执行：不满足条件的成员不会占用分页位置。 传入其它值返回 400。<br/>
        /// Example: unauthorized
        /// </summary>
        /// <example>unauthorized</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("authStatus")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.QueryUsageMembersRequestAuthStatusJsonConverter))]
        public global::WorkBuddy.Admin.QueryUsageMembersRequestAuthStatus? AuthStatus { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMembersRequest" /> class.
        /// </summary>
        /// <param name="userIds">
        /// 用户 UUID 列表（推荐使用，与 userNames 至少提供一个），必须为标准 UUID 格式<br/>
        /// Example: [9f6fa994-1a55-46bc-8e81-1f0d9b687693]
        /// </param>
        /// <param name="userNames">
        /// 用户名列表（与 userIds 至少提供一个），单次最多 20 个。 ⚠️ 含特殊符号、空格、中英文混排、全半角差异、Emoji 等字符时可能无法匹配， 优先推荐使用 userIds。<br/>
        /// Example: [user001, user002]
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="pageNum">
        /// 页码，从 1 开始，默认 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小，默认 20，最大 500<br/>
        /// Example: 20
        /// </param>
        /// <param name="startTime">
        /// 用量统计开始时间（ISO 8601，含时区），可选<br/>
        /// Example: 2025-01-01T00:00:00+08:00
        /// </param>
        /// <param name="endTime">
        /// 用量统计结束时间（ISO 8601，含时区），可选<br/>
        /// Example: 2025-01-31T23:59:59+08:00
        /// </param>
        /// <param name="authStatus">
        /// 客户端授权状态筛选，可选。空串或不传表示全部（默认）； authorized 仅返回已授权成员，unauthorized 仅返回未授权成员。 授权状态严格指成员是否持有客户端授权，与账号启用状态、成员审核状态无关。 过滤在分页之前执行：不满足条件的成员不会占用分页位置。 传入其它值返回 400。<br/>
        /// Example: unauthorized
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryUsageMembersRequest(
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? userNames,
            global::System.Collections.Generic.IList<string>? oneidAliasIds,
            int? pageNum,
            int? pageSize,
            global::System.DateTime? startTime,
            global::System.DateTime? endTime,
            global::WorkBuddy.Admin.QueryUsageMembersRequestAuthStatus? authStatus)
        {
            this.UserIds = userIds;
            this.UserNames = userNames;
            this.OneidAliasIds = oneidAliasIds;
            this.PageNum = pageNum;
            this.PageSize = pageSize;
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.AuthStatus = authStatus;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMembersRequest" /> class.
        /// </summary>
        public QueryUsageMembersRequest()
        {
        }

    }
}