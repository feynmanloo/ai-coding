
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryConnectorPolicyPermissionResponseData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userName")]
        public string? UserName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("departmentIds")]
        public global::System.Collections.Generic.IList<string>? DepartmentIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hasAllow")]
        public bool? HasAllow { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowKeys")]
        public global::System.Collections.Generic.IList<string>? AllowKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("denyKeys")]
        public global::System.Collections.Generic.IList<string>? DenyKeys { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("matchedPolicy")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryConnectorPolicyPermissionResponseDataMatchedPolicyItem>? MatchedPolicy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryConnectorPolicyPermissionResponseData" /> class.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="userName"></param>
        /// <param name="departmentIds"></param>
        /// <param name="hasAllow"></param>
        /// <param name="allowKeys"></param>
        /// <param name="denyKeys"></param>
        /// <param name="matchedPolicy"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryConnectorPolicyPermissionResponseData(
            string? userId,
            string? userName,
            global::System.Collections.Generic.IList<string>? departmentIds,
            bool? hasAllow,
            global::System.Collections.Generic.IList<string>? allowKeys,
            global::System.Collections.Generic.IList<string>? denyKeys,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryConnectorPolicyPermissionResponseDataMatchedPolicyItem>? matchedPolicy)
        {
            this.UserId = userId;
            this.UserName = userName;
            this.DepartmentIds = departmentIds;
            this.HasAllow = hasAllow;
            this.AllowKeys = allowKeys;
            this.DenyKeys = denyKeys;
            this.MatchedPolicy = matchedPolicy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryConnectorPolicyPermissionResponseData" /> class.
        /// </summary>
        public QueryConnectorPolicyPermissionResponseData()
        {
        }

    }
}