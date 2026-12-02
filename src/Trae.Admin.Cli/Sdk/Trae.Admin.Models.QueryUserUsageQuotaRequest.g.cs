
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// `emails` 与 `user_ids` 至少传入一个；去重后单次最多 50 个成员。
    /// </summary>
    public sealed partial class QueryUserUsageQuotaRequest
    {
        /// <summary>
        /// 条件必填。目标成员的邮箱列表，与 `user_ids` 至少传入一个。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("emails")]
        public global::System.Collections.Generic.IList<string>? Emails { get; set; }

        /// <summary>
        /// 条件必填。目标成员的 ID 列表，与 `emails` 至少传入一个。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_ids")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUserUsageQuotaRequest" /> class.
        /// </summary>
        /// <param name="emails">
        /// 条件必填。目标成员的邮箱列表，与 `user_ids` 至少传入一个。
        /// </param>
        /// <param name="userIds">
        /// 条件必填。目标成员的 ID 列表，与 `emails` 至少传入一个。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryUserUsageQuotaRequest(
            global::System.Collections.Generic.IList<string>? emails,
            global::System.Collections.Generic.IList<string>? userIds)
        {
            this.Emails = emails;
            this.UserIds = userIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUserUsageQuotaRequest" /> class.
        /// </summary>
        public QueryUserUsageQuotaRequest()
        {
        }

    }
}