
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RevokeLicenseMembersResponseData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("successList")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataSuccessListItem>? SuccessList { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failedList")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataFailedListItem>? FailedList { get; set; }

        /// <summary>
        /// Example: 18
        /// </summary>
        /// <example>18</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("remainingLicense")]
        public long? RemainingLicense { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RevokeLicenseMembersResponseData" /> class.
        /// </summary>
        /// <param name="successList"></param>
        /// <param name="failedList"></param>
        /// <param name="remainingLicense">
        /// Example: 18
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RevokeLicenseMembersResponseData(
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataSuccessListItem>? successList,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataFailedListItem>? failedList,
            long? remainingLicense)
        {
            this.SuccessList = successList;
            this.FailedList = failedList;
            this.RemainingLicense = remainingLicense;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RevokeLicenseMembersResponseData" /> class.
        /// </summary>
        public RevokeLicenseMembersResponseData()
        {
        }

    }
}