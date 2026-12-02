
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListEnterpriseUsersResponseData
    {
        /// <summary>
        /// 总数<br/>
        /// Example: 100
        /// </summary>
        /// <example>100</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalCount")]
        public int? TotalCount { get; set; }

        /// <summary>
        /// 总页数<br/>
        /// Example: 10
        /// </summary>
        /// <example>10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalPage")]
        public int? TotalPage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("users")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListEnterpriseUsersResponseDataUser>? Users { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListEnterpriseUsersResponseData" /> class.
        /// </summary>
        /// <param name="totalCount">
        /// 总数<br/>
        /// Example: 100
        /// </param>
        /// <param name="totalPage">
        /// 总页数<br/>
        /// Example: 10
        /// </param>
        /// <param name="users"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListEnterpriseUsersResponseData(
            int? totalCount,
            int? totalPage,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.ListEnterpriseUsersResponseDataUser>? users)
        {
            this.TotalCount = totalCount;
            this.TotalPage = totalPage;
            this.Users = users;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListEnterpriseUsersResponseData" /> class.
        /// </summary>
        public ListEnterpriseUsersResponseData()
        {
        }

    }
}