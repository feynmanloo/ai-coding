
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AddOpenApiMembersResponseData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("successList")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.AddOpenApiMembersResponseDataSuccessListItem>? SuccessList { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failedList")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.AddOpenApiMembersResponseDataFailedListItem>? FailedList { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AddOpenApiMembersResponseData" /> class.
        /// </summary>
        /// <param name="successList"></param>
        /// <param name="failedList"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AddOpenApiMembersResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.AddOpenApiMembersResponseDataSuccessListItem>? successList,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.AddOpenApiMembersResponseDataFailedListItem>? failedList)
        {
            this.SuccessList = successList;
            this.FailedList = failedList;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddOpenApiMembersResponseData" /> class.
        /// </summary>
        public AddOpenApiMembersResponseData()
        {
        }

    }
}