
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// `user_ids` 与 `emails` 至少传入一个；分别去重后两个数组的元素总数不得超过 100。
    /// </summary>
    public sealed partial class BatchGetUsersRequest
    {
        /// <summary>
        /// 条件必填（与 `emails` 至少传一个）。目标成员的 ID 列表。原文允许每项为十进制字符串或无小数整数，<br/>
        /// 建议使用字符串以避免大整数精度损失（本规范按字符串建模）。字符串 ID 在查询前会去除首尾空白。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_ids")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 条件必填（与 `user_ids` 至少传一个）。目标成员的邮箱列表。查询前去除首尾空白，并按不区分大小写的方式查询。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("emails")]
        public global::System.Collections.Generic.IList<string>? Emails { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchGetUsersRequest" /> class.
        /// </summary>
        /// <param name="userIds">
        /// 条件必填（与 `emails` 至少传一个）。目标成员的 ID 列表。原文允许每项为十进制字符串或无小数整数，<br/>
        /// 建议使用字符串以避免大整数精度损失（本规范按字符串建模）。字符串 ID 在查询前会去除首尾空白。
        /// </param>
        /// <param name="emails">
        /// 条件必填（与 `user_ids` 至少传一个）。目标成员的邮箱列表。查询前去除首尾空白，并按不区分大小写的方式查询。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchGetUsersRequest(
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? emails)
        {
            this.UserIds = userIds;
            this.Emails = emails;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchGetUsersRequest" /> class.
        /// </summary>
        public BatchGetUsersRequest()
        {
        }

    }
}