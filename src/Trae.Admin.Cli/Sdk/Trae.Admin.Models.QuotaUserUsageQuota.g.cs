
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 单个成员的个人用量限额配置。字段含义同"设置成员的个人用量限额"接口的请求参数。
    /// </summary>
    public sealed partial class QuotaUserUsageQuota
    {
        /// <summary>
        /// 成员的邮箱。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 成员的用户 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        /// 成员可用的基础会话额度（来自共享额度池）。`0` 表示不设置限额。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("basic_quota")]
        public long? BasicQuota { get; set; }

        /// <summary>
        /// 成员使用 TRAE 内置模型时的全部模型总超额会话额度（`quota_granularity` 为 `all` 时有效）。`0` 表示不设置限额。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_excess_quota")]
        public long? TotalExcessQuota { get; set; }

        /// <summary>
        /// 各 TRAE 内置模型的超额会话额度（`quota_granularity` 为 `per_model` 时有效）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trae_model_excess_quota")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.QuotaTraeModelExcessQuota>? TraeModelExcessQuota { get; set; }

        /// <summary>
        /// 各企业内置模型的额度（单位 Token）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_model_excess_quota")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.QuotaCustomModelExcessQuota>? CustomModelExcessQuota { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QuotaUserUsageQuota" /> class.
        /// </summary>
        /// <param name="email">
        /// 成员的邮箱。
        /// </param>
        /// <param name="userId">
        /// 成员的用户 ID。
        /// </param>
        /// <param name="basicQuota">
        /// 成员可用的基础会话额度（来自共享额度池）。`0` 表示不设置限额。
        /// </param>
        /// <param name="totalExcessQuota">
        /// 成员使用 TRAE 内置模型时的全部模型总超额会话额度（`quota_granularity` 为 `all` 时有效）。`0` 表示不设置限额。
        /// </param>
        /// <param name="traeModelExcessQuota">
        /// 各 TRAE 内置模型的超额会话额度（`quota_granularity` 为 `per_model` 时有效）。
        /// </param>
        /// <param name="customModelExcessQuota">
        /// 各企业内置模型的额度（单位 Token）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QuotaUserUsageQuota(
            string? email,
            string? userId,
            long? basicQuota,
            long? totalExcessQuota,
            global::System.Collections.Generic.IList<global::Trae.Admin.QuotaTraeModelExcessQuota>? traeModelExcessQuota,
            global::System.Collections.Generic.IList<global::Trae.Admin.QuotaCustomModelExcessQuota>? customModelExcessQuota)
        {
            this.Email = email;
            this.UserId = userId;
            this.BasicQuota = basicQuota;
            this.TotalExcessQuota = totalExcessQuota;
            this.TraeModelExcessQuota = traeModelExcessQuota;
            this.CustomModelExcessQuota = customModelExcessQuota;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuotaUserUsageQuota" /> class.
        /// </summary>
        public QuotaUserUsageQuota()
        {
        }

    }
}