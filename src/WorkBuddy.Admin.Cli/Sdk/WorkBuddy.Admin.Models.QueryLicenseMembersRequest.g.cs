
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryLicenseMembersRequest
    {
        /// <summary>
        /// 用户 UUID 列表（与 userNames 二选一必填，单次最多 200 个）<br/>
        /// Example: [b1c2d3e4-f5a6-7890-bcde-f01234567890]
        /// </summary>
        /// <example>[b1c2d3e4-f5a6-7890-bcde-f01234567890]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 用户名列表（与 userIds 二选一必填）<br/>
        /// Example: [zhangsan]
        /// </summary>
        /// <example>[zhangsan]</example>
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
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryLicenseMembersRequest" /> class.
        /// </summary>
        /// <param name="userIds">
        /// 用户 UUID 列表（与 userNames 二选一必填，单次最多 200 个）<br/>
        /// Example: [b1c2d3e4-f5a6-7890-bcde-f01234567890]
        /// </param>
        /// <param name="userNames">
        /// 用户名列表（与 userIds 二选一必填）<br/>
        /// Example: [zhangsan]
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryLicenseMembersRequest(
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? userNames,
            global::System.Collections.Generic.IList<string>? oneidAliasIds)
        {
            this.UserIds = userIds;
            this.UserNames = userNames;
            this.OneidAliasIds = oneidAliasIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryLicenseMembersRequest" /> class.
        /// </summary>
        public QueryLicenseMembersRequest()
        {
        }

    }
}