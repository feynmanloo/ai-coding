
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 计费组当前成员。
    /// </summary>
    public sealed partial class BillingGroupMember
    {
        /// <summary>
        /// 用户 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 成员名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 成员邮箱；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingGroupMember" /> class.
        /// </summary>
        /// <param name="userId">
        /// 用户 ID。
        /// </param>
        /// <param name="name">
        /// 成员名称。
        /// </param>
        /// <param name="email">
        /// 成员邮箱；不可用时省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BillingGroupMember(
            string? userId,
            string? name,
            string? email)
        {
            this.UserId = userId;
            this.Name = name;
            this.Email = email;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingGroupMember" /> class.
        /// </summary>
        public BillingGroupMember()
        {
        }

    }
}