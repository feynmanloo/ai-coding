
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryLicenseMembersResponse2
    {
        /// <summary>
        /// 用户授权状态响应
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.QueryLicenseMembersResponseData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryLicenseMembersResponse2" /> class.
        /// </summary>
        /// <param name="data">
        /// 用户授权状态响应
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryLicenseMembersResponse2(
            global::WorkBuddy.Admin.QueryLicenseMembersResponseData? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryLicenseMembersResponse2" /> class.
        /// </summary>
        public QueryLicenseMembersResponse2()
        {
        }

    }
}