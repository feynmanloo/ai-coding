
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateUsersData
    {
        /// <summary>
        /// 更新成功的成员数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("success_count")]
        public int? SuccessCount { get; set; }

        /// <summary>
        /// 更新失败的成员列表。全部成功时返回 `[]`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed_items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.UpdateUsersFailedItem>? FailedItems { get; set; }

        /// <summary>
        /// 非致命问题的提示信息；无提示时省略。原文类型为 array，未说明元素类型，按字符串建模（与邀请成员接口一致）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warnings")]
        public global::System.Collections.Generic.IList<string>? Warnings { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsersData" /> class.
        /// </summary>
        /// <param name="successCount">
        /// 更新成功的成员数量。
        /// </param>
        /// <param name="failedItems">
        /// 更新失败的成员列表。全部成功时返回 `[]`。
        /// </param>
        /// <param name="warnings">
        /// 非致命问题的提示信息；无提示时省略。原文类型为 array，未说明元素类型，按字符串建模（与邀请成员接口一致）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateUsersData(
            int? successCount,
            global::System.Collections.Generic.IList<global::Trae.Admin.UpdateUsersFailedItem>? failedItems,
            global::System.Collections.Generic.IList<string>? warnings)
        {
            this.SuccessCount = successCount;
            this.FailedItems = failedItems;
            this.Warnings = warnings;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsersData" /> class.
        /// </summary>
        public UpdateUsersData()
        {
        }

    }
}