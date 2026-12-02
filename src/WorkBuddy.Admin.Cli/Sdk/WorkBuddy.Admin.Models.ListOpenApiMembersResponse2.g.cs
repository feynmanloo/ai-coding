
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListOpenApiMembersResponse2
    {
        /// <summary>
        /// 成员列表响应
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.ListOpenApiMembersResponseData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOpenApiMembersResponse2" /> class.
        /// </summary>
        /// <param name="data">
        /// 成员列表响应
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListOpenApiMembersResponse2(
            global::WorkBuddy.Admin.ListOpenApiMembersResponseData? data)
        {
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOpenApiMembersResponse2" /> class.
        /// </summary>
        public ListOpenApiMembersResponse2()
        {
        }

    }
}