
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateEnterpriseUserPasswordRequest
    {
        /// <summary>
        /// 密码<br/>
        /// Example: Password123
        /// </summary>
        /// <example>Password123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("password")]
        public string? Password { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEnterpriseUserPasswordRequest" /> class.
        /// </summary>
        /// <param name="password">
        /// 密码<br/>
        /// Example: Password123
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateEnterpriseUserPasswordRequest(
            string? password)
        {
            this.Password = password;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateEnterpriseUserPasswordRequest" /> class.
        /// </summary>
        public UpdateEnterpriseUserPasswordRequest()
        {
        }

    }
}