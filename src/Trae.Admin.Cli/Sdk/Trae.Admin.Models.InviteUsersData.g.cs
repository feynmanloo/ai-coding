
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InviteUsersData
    {
        /// <summary>
        /// 成功邀请的成员数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("success_count")]
        public int? SuccessCount { get; set; }

        /// <summary>
        /// 邀请失败的成员列表。全部成功时返回 `[]`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed_items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.InviteUsersFailedItem>? FailedItems { get; set; }

        /// <summary>
        /// 非致命问题的提示信息，例如成功邀请但缺少成员名称时可能返回 `user_name_missing`。无提示时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warnings")]
        public global::System.Collections.Generic.IList<string>? Warnings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InviteUsersData" /> class.
        /// </summary>
        /// <param name="successCount">
        /// 成功邀请的成员数量。
        /// </param>
        /// <param name="failedItems">
        /// 邀请失败的成员列表。全部成功时返回 `[]`。
        /// </param>
        /// <param name="warnings">
        /// 非致命问题的提示信息，例如成功邀请但缺少成员名称时可能返回 `user_name_missing`。无提示时省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InviteUsersData(
            int? successCount,
            global::System.Collections.Generic.IList<global::Trae.Admin.InviteUsersFailedItem>? failedItems,
            global::System.Collections.Generic.IList<string>? warnings)
        {
            this.SuccessCount = successCount;
            this.FailedItems = failedItems;
            this.Warnings = warnings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InviteUsersData" /> class.
        /// </summary>
        public InviteUsersData()
        {
        }

    }
}