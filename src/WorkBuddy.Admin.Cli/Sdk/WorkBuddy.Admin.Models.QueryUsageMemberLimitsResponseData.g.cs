
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 批量限量配置查询结果
    /// </summary>
    public sealed partial class QueryUsageMemberLimitsResponseData
    {
        /// <summary>
        /// 成员限量配置列表
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMemberLimitsResponseDataItem>? Items { get; set; }

        /// <summary>
        /// 总记录数<br/>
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
        /// 无效用户 UUID 列表（可选）<br/>
        /// Example: []
        /// </summary>
        /// <example>[]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalidUserIds")]
        public global::System.Collections.Generic.IList<string>? InvalidUserIds { get; set; }

        /// <summary>
        /// 无效用户名列表（可选）<br/>
        /// Example: []
        /// </summary>
        /// <example>[]</example>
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
        /// Initializes a new instance of the <see cref="QueryUsageMemberLimitsResponseData" /> class.
        /// </summary>
        /// <param name="items">
        /// 成员限量配置列表
        /// </param>
        /// <param name="totalCount">
        /// 总记录数<br/>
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
        /// 无效用户 UUID 列表（可选）<br/>
        /// Example: []
        /// </param>
        /// <param name="invalidUserNames">
        /// 无效用户名列表（可选）<br/>
        /// Example: []
        /// </param>
        /// <param name="invalidOneidAliasIds">
        /// 无法匹配到本企业成员的 OneID alias ID
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryUsageMemberLimitsResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryUsageMemberLimitsResponseDataItem>? items,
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
        /// Initializes a new instance of the <see cref="QueryUsageMemberLimitsResponseData" /> class.
        /// </summary>
        public QueryUsageMemberLimitsResponseData()
        {
        }

    }
}