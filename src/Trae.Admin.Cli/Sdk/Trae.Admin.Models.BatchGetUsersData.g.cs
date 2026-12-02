
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchGetUsersData
    {
        /// <summary>
        /// 成功查询到的成员列表。先按 `user_ids` 首次出现顺序，再按 `emails` 首次出现顺序返回；同一成员只返回一次。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.User>? Items { get; set; }

        /// <summary>
        /// 未找到、已注销或不属于当前企业的成员 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("not_found_user_ids")]
        public global::System.Collections.Generic.IList<string>? NotFoundUserIds { get; set; }

        /// <summary>
        /// 未找到、已注销或不属于当前企业的邮箱。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("not_found_emails")]
        public global::System.Collections.Generic.IList<string>? NotFoundEmails { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchGetUsersData" /> class.
        /// </summary>
        /// <param name="items">
        /// 成功查询到的成员列表。先按 `user_ids` 首次出现顺序，再按 `emails` 首次出现顺序返回；同一成员只返回一次。
        /// </param>
        /// <param name="notFoundUserIds">
        /// 未找到、已注销或不属于当前企业的成员 ID。
        /// </param>
        /// <param name="notFoundEmails">
        /// 未找到、已注销或不属于当前企业的邮箱。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchGetUsersData(
            global::System.Collections.Generic.IList<global::Trae.Admin.User>? items,
            global::System.Collections.Generic.IList<string>? notFoundUserIds,
            global::System.Collections.Generic.IList<string>? notFoundEmails)
        {
            this.Items = items;
            this.NotFoundUserIds = notFoundUserIds;
            this.NotFoundEmails = notFoundEmails;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchGetUsersData" /> class.
        /// </summary>
        public BatchGetUsersData()
        {
        }

    }
}