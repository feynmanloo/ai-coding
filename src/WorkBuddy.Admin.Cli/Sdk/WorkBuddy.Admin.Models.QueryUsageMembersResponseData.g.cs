
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 批量查询结果
    /// </summary>
    public sealed partial class QueryUsageMembersResponseData
    {
        /// <summary>
        /// 成员额度+用量列表（仅包含有效用户）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMembersResponseDataItem>? Items { get; set; }

        /// <summary>
        /// 有效用户总数（不含 invalid）<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalCount")]
        public long? TotalCount { get; set; }

        /// <summary>
        /// 当前页码<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageNum")]
        public int? PageNum { get; set; }

        /// <summary>
        /// 每页大小<br/>
        /// Example: 20
        /// </summary>
        /// <example>20</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageSize")]
        public int? PageSize { get; set; }

        /// <summary>
        /// 无效用户 UUID 列表（格式正确但用户不存在）<br/>
        /// Example: [00000000-0000-0000-0000-000000000000]
        /// </summary>
        /// <example>[00000000-0000-0000-0000-000000000000]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalidUserIds")]
        public global::System.Collections.Generic.IList<string>? InvalidUserIds { get; set; }

        /// <summary>
        /// 无效用户名列表（无法通过 Organization 服务匹配到用户）<br/>
        /// Example: [nonexistent_user]
        /// </summary>
        /// <example>[nonexistent_user]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalidUserNames")]
        public global::System.Collections.Generic.IList<string>? InvalidUserNames { get; set; }

        /// <summary>
        /// 无法匹配到本企业成员的 OneID alias ID
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalidOneidAliasIds")]
        public global::System.Collections.Generic.IList<string>? InvalidOneidAliasIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMembersResponseData" /> class.
        /// </summary>
        /// <param name="items">
        /// 成员额度+用量列表（仅包含有效用户）
        /// </param>
        /// <param name="totalCount">
        /// 有效用户总数（不含 invalid）<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageNum">
        /// 当前页码<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小<br/>
        /// Example: 20
        /// </param>
        /// <param name="invalidUserIds">
        /// 无效用户 UUID 列表（格式正确但用户不存在）<br/>
        /// Example: [00000000-0000-0000-0000-000000000000]
        /// </param>
        /// <param name="invalidUserNames">
        /// 无效用户名列表（无法通过 Organization 服务匹配到用户）<br/>
        /// Example: [nonexistent_user]
        /// </param>
        /// <param name="invalidOneidAliasIds">
        /// 无法匹配到本企业成员的 OneID alias ID
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryUsageMembersResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMembersResponseDataItem>? items,
            long? totalCount,
            int? pageNum,
            int? pageSize,
            global::System.Collections.Generic.IList<string>? invalidUserIds,
            global::System.Collections.Generic.IList<string>? invalidUserNames,
            global::System.Collections.Generic.IList<string>? invalidOneidAliasIds)
        {
            this.Items = items;
            this.TotalCount = totalCount;
            this.PageNum = pageNum;
            this.PageSize = pageSize;
            this.InvalidUserIds = invalidUserIds;
            this.InvalidUserNames = invalidUserNames;
            this.InvalidOneidAliasIds = invalidOneidAliasIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUsageMembersResponseData" /> class.
        /// </summary>
        public QueryUsageMembersResponseData()
        {
        }

    }
}