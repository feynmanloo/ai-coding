
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 调整结果
    /// </summary>
    public sealed partial class UpdateUsageMemberQuotaResponseData
    {
        /// <summary>
        /// 实际影响的用户数（0 表示无成员被修改）<br/>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("affectedCount")]
        public int? AffectedCount { get; set; }

        /// <summary>
        /// 无法匹配到本企业成员的 OneID alias ID
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalidOneidAliasIds")]
        public global::System.Collections.Generic.IList<string>? InvalidOneidAliasIds { get; set; }

        /// <summary>
        /// 传 oneidAliasIds 时返回：解析出且未被判为无效的 WorkBuddy 用户 UUID，顺序同入参。与 invalidOneidAliasIds 不会出现同一个人
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsageMemberQuotaResponseData" /> class.
        /// </summary>
        /// <param name="affectedCount">
        /// 实际影响的用户数（0 表示无成员被修改）<br/>
        /// Example: 2
        /// </param>
        /// <param name="invalidOneidAliasIds">
        /// 无法匹配到本企业成员的 OneID alias ID
        /// </param>
        /// <param name="userIds">
        /// 传 oneidAliasIds 时返回：解析出且未被判为无效的 WorkBuddy 用户 UUID，顺序同入参。与 invalidOneidAliasIds 不会出现同一个人
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateUsageMemberQuotaResponseData(
            int? affectedCount,
            global::System.Collections.Generic.IList<string>? invalidOneidAliasIds,
            global::System.Collections.Generic.IList<string>? userIds)
        {
            this.AffectedCount = affectedCount;
            this.InvalidOneidAliasIds = invalidOneidAliasIds;
            this.UserIds = userIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsageMemberQuotaResponseData" /> class.
        /// </summary>
        public UpdateUsageMemberQuotaResponseData()
        {
        }

    }
}