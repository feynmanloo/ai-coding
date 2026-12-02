
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 全部成员更新成功时为 null；仅部分成员更新成功（`code` 60110）时返回以下字段。
    /// </summary>
    public sealed partial class SetUserUsageQuotaData
    {
        /// <summary>
        /// 个人用量限额更新成功的成员的用户 ID 列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("succeeded_users")]
        public global::System.Collections.Generic.IList<string>? SucceededUsers { get; set; }

        /// <summary>
        /// 个人用量限额更新失败的成员的用户 ID 列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failed_users")]
        public global::System.Collections.Generic.IList<string>? FailedUsers { get; set; }

        /// <summary>
        /// 错误说明。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_detail")]
        public string? ErrorDetail { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SetUserUsageQuotaData" /> class.
        /// </summary>
        /// <param name="succeededUsers">
        /// 个人用量限额更新成功的成员的用户 ID 列表。
        /// </param>
        /// <param name="failedUsers">
        /// 个人用量限额更新失败的成员的用户 ID 列表。
        /// </param>
        /// <param name="errorDetail">
        /// 错误说明。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SetUserUsageQuotaData(
            global::System.Collections.Generic.IList<string>? succeededUsers,
            global::System.Collections.Generic.IList<string>? failedUsers,
            string? errorDetail)
        {
            this.SucceededUsers = succeededUsers;
            this.FailedUsers = failedUsers;
            this.ErrorDetail = errorDetail;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SetUserUsageQuotaData" /> class.
        /// </summary>
        public SetUserUsageQuotaData()
        {
        }

    }
}