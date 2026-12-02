
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 用户授权状态响应
    /// </summary>
    public sealed partial class QueryLicenseMembersResponseData
    {
        /// <summary>
        /// 成员授权状态列表
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryLicenseMembersResponseDataItem>? Items { get; set; }

        /// <summary>
        /// 无效的用户 ID 列表（UUID 格式正确但用户不存在或不属于该企业，已跳过）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalidUserIds")]
        public global::System.Collections.Generic.IList<string>? InvalidUserIds { get; set; }

        /// <summary>
        /// 无效的用户名列表（无法匹配到用户，已跳过）
        /// </summary>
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
        /// Initializes a new instance of the <see cref="QueryLicenseMembersResponseData" /> class.
        /// </summary>
        /// <param name="items">
        /// 成员授权状态列表
        /// </param>
        /// <param name="invalidUserIds">
        /// 无效的用户 ID 列表（UUID 格式正确但用户不存在或不属于该企业，已跳过）
        /// </param>
        /// <param name="invalidUserNames">
        /// 无效的用户名列表（无法匹配到用户，已跳过）
        /// </param>
        /// <param name="invalidOneidAliasIds">
        /// 无法匹配到本企业成员的 OneID alias ID
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryLicenseMembersResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryLicenseMembersResponseDataItem>? items,
            global::System.Collections.Generic.IList<string>? invalidUserIds,
            global::System.Collections.Generic.IList<string>? invalidUserNames,
            global::System.Collections.Generic.IList<string>? invalidOneidAliasIds)
        {
            this.Items = items;
            this.InvalidUserIds = invalidUserIds;
            this.InvalidUserNames = invalidUserNames;
            this.InvalidOneidAliasIds = invalidOneidAliasIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryLicenseMembersResponseData" /> class.
        /// </summary>
        public QueryLicenseMembersResponseData()
        {
        }

    }
}