
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ReplaceGroupMembersResponseData
    {
        /// <summary>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("addedCount")]
        public int? AddedCount { get; set; }

        /// <summary>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("removedCount")]
        public int? RemovedCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failedItems")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ReplaceGroupMembersResponseDataFailedItem>? FailedItems { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ReplaceGroupMembersResponseData" /> class.
        /// </summary>
        /// <param name="addedCount">
        /// Example: 1
        /// </param>
        /// <param name="removedCount">
        /// Example: 2
        /// </param>
        /// <param name="failedItems"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ReplaceGroupMembersResponseData(
            int? addedCount,
            int? removedCount,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ReplaceGroupMembersResponseDataFailedItem>? failedItems)
        {
            this.AddedCount = addedCount;
            this.RemovedCount = removedCount;
            this.FailedItems = failedItems;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReplaceGroupMembersResponseData" /> class.
        /// </summary>
        public ReplaceGroupMembersResponseData()
        {
        }

    }
}