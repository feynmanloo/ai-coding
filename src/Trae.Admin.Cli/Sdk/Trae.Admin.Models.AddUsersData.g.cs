
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AddUsersData
    {
        /// <summary>
        /// 成功添加的成员数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("success_count")]
        public int? SuccessCount { get; set; }

        /// <summary>
        /// 添加失败的成员条目。全部添加成功时返回 `[]`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed_items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.AddUsersFailedItem>? FailedItems { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AddUsersData" /> class.
        /// </summary>
        /// <param name="successCount">
        /// 成功添加的成员数量。
        /// </param>
        /// <param name="failedItems">
        /// 添加失败的成员条目。全部添加成功时返回 `[]`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AddUsersData(
            int? successCount,
            global::System.Collections.Generic.IList<global::Trae.Admin.AddUsersFailedItem>? failedItems)
        {
            this.SuccessCount = successCount;
            this.FailedItems = failedItems;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddUsersData" /> class.
        /// </summary>
        public AddUsersData()
        {
        }

    }
}