
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// `user_ids` 与 `emails` 只需提供其中一个；同时传入时 `user_ids` 优先，`emails` 被忽略。
    /// </summary>
    public sealed partial class DeleteUsersRequest
    {
        /// <summary>
        /// 条件必填（与 `emails` 二选一）。待删除成员的 ID，最多 100 个。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_ids")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 条件必填（与 `user_ids` 二选一）。待删除成员的邮箱，最多 100 个。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("emails")]
        public global::System.Collections.Generic.IList<string>? Emails { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUsersRequest" /> class.
        /// </summary>
        /// <param name="userIds">
        /// 条件必填（与 `emails` 二选一）。待删除成员的 ID，最多 100 个。
        /// </param>
        /// <param name="emails">
        /// 条件必填（与 `user_ids` 二选一）。待删除成员的邮箱，最多 100 个。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeleteUsersRequest(
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? emails)
        {
            this.UserIds = userIds;
            this.Emails = emails;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUsersRequest" /> class.
        /// </summary>
        public DeleteUsersRequest()
        {
        }

    }
}