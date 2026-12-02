
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListEnterpriseUsersResponse
    {
        /// <summary>
        /// 返回码<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public int? Code { get; set; }

        /// <summary>
        /// 返回信息<br/>
        /// Example: OK
        /// </summary>
        /// <example>OK</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("msg")]
        public string? Msg { get; set; }

        /// <summary>
        /// 请求 id<br/>
        /// Example: xxxx-xxxx-xxxx-xxxx
        /// </summary>
        /// <example>xxxx-xxxx-xxxx-xxxx</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("requestId")]
        public string? RequestId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::WorkBuddy.Admin.ListEnterpriseUsersResponseData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListEnterpriseUsersResponse" /> class.
        /// </summary>
        /// <param name="code">
        /// 返回码<br/>
        /// Example: 0
        /// </param>
        /// <param name="msg">
        /// 返回信息<br/>
        /// Example: OK
        /// </param>
        /// <param name="requestId">
        /// 请求 id<br/>
        /// Example: xxxx-xxxx-xxxx-xxxx
        /// </param>
        /// <param name="data"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListEnterpriseUsersResponse(
            int? code,
            string? msg,
            string? requestId,
            global::WorkBuddy.Admin.ListEnterpriseUsersResponseData? data)
        {
            this.Code = code;
            this.Msg = msg;
            this.RequestId = requestId;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListEnterpriseUsersResponse" /> class.
        /// </summary>
        public ListEnterpriseUsersResponse()
        {
        }

    }
}