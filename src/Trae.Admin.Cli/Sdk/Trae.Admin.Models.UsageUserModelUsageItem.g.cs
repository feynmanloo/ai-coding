
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 成员维度的模型用量汇总。
    /// </summary>
    public sealed partial class UsageUserModelUsageItem
    {
        /// <summary>
        /// 成员的用户 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        /// 成员的邮箱。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 成员的账号类型：<br/>
        /// - `1`：全端账号<br/>
        /// - `2`：Work 专属账号
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("account_type")]
        public int? AccountType { get; set; }

        /// <summary>
        /// 成员的用量信息，按模型汇总。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_usage")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.UsageModelUsage>? ModelUsage { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageUserModelUsageItem" /> class.
        /// </summary>
        /// <param name="userId">
        /// 成员的用户 ID。
        /// </param>
        /// <param name="email">
        /// 成员的邮箱。
        /// </param>
        /// <param name="accountType">
        /// 成员的账号类型：<br/>
        /// - `1`：全端账号<br/>
        /// - `2`：Work 专属账号
        /// </param>
        /// <param name="modelUsage">
        /// 成员的用量信息，按模型汇总。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageUserModelUsageItem(
            string? userId,
            string? email,
            int? accountType,
            global::System.Collections.Generic.IList<global::Trae.Admin.UsageModelUsage>? modelUsage)
        {
            this.UserId = userId;
            this.Email = email;
            this.AccountType = accountType;
            this.ModelUsage = modelUsage;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageUserModelUsageItem" /> class.
        /// </summary>
        public UsageUserModelUsageItem()
        {
        }

    }
}