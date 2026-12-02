
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 成员列表响应
    /// </summary>
    public sealed partial class ListOpenApiMembersResponseData
    {
        /// <summary>
        /// 成员列表
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListOpenApiMembersResponseDataItem>? Items { get; set; }

        /// <summary>
        /// 符合条件的成员总数<br/>
        /// Example: 128
        /// </summary>
        /// <example>128</example>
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
        /// 无法匹配到本企业成员的 OneID alias ID。全部未命中时 items 为空。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalidOneidAliasIds")]
        public global::System.Collections.Generic.IList<string>? InvalidOneidAliasIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOpenApiMembersResponseData" /> class.
        /// </summary>
        /// <param name="items">
        /// 成员列表
        /// </param>
        /// <param name="totalCount">
        /// 符合条件的成员总数<br/>
        /// Example: 128
        /// </param>
        /// <param name="pageNum">
        /// 当前页码<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小<br/>
        /// Example: 20
        /// </param>
        /// <param name="invalidOneidAliasIds">
        /// 无法匹配到本企业成员的 OneID alias ID。全部未命中时 items 为空。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListOpenApiMembersResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListOpenApiMembersResponseDataItem>? items,
            long? totalCount,
            int? pageNum,
            int? pageSize,
            global::System.Collections.Generic.IList<string>? invalidOneidAliasIds)
        {
            this.Items = items;
            this.TotalCount = totalCount;
            this.PageNum = pageNum;
            this.PageSize = pageSize;
            this.InvalidOneidAliasIds = invalidOneidAliasIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOpenApiMembersResponseData" /> class.
        /// </summary>
        public ListOpenApiMembersResponseData()
        {
        }

    }
}