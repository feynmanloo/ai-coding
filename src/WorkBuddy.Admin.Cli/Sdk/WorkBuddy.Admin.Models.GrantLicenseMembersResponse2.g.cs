
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GrantLicenseMembersResponse2
    {
        /// <summary>
        /// 批量授权响应
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.GrantLicenseMembersResponseData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GrantLicenseMembersResponse2" /> class.
        /// </summary>
        /// <param name="data">
        /// 批量授权响应
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GrantLicenseMembersResponse2(
            global::WorkBuddy.Admin.GrantLicenseMembersResponseData? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GrantLicenseMembersResponse2" /> class.
        /// </summary>
        public GrantLicenseMembersResponse2()
        {
        }

    }
}