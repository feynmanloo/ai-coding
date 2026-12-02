
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// `emails` 与 `user_ids` 至少传入一个（去重后最多 50 个成员）；`basic_quota`、`total_excess_quota`、`trae_model_excess_quota`、<br/>
    /// `custom_model_excess_quota` 至少传入一个；`total_excess_quota` 与 `trae_model_excess_quota` 互斥。
    /// </summary>
    public sealed partial class SetUserUsageQuotaRequest
    {
        /// <summary>
        /// 条件必填。目标成员的邮箱列表，与 `user_ids` 至少传入一个。可通过"获取成员列表"接口获取。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("emails")]
        public global::System.Collections.Generic.IList<string>? Emails { get; set; }

        /// <summary>
        /// 条件必填。目标成员的 ID 列表，与 `emails` 至少传入一个。可通过"获取成员列表"接口获取。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_ids")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 企业当前对 TRAE 内置模型采用的用量计算模式：<br/>
        /// - `token`：按 Token 计，仅对旧企业版套餐有效。<br/>
        /// - `price`：按金额计（单位：元），仅对新企业版套餐有效。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trae_model_quota_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.QuotaTraeModelQuotaTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Trae.Admin.QuotaTraeModelQuotaType TraeModelQuotaType { get; set; }

        /// <summary>
        /// 成员可用的基础会话额度。取值范围 [0, 企业整体限额]，`0` 表示不设置限额。<br/>
        /// 该额度来自共享额度池，仅对旗舰版套餐和 TRAE 内置模型生效；企业未开启共享额度池时传入将返回 60101。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("basic_quota")]
        public long? BasicQuota { get; set; }

        /// <summary>
        /// 成员使用 TRAE 内置模型时可用的全部模型总超额会话额度。取值范围 [0, 9999999998]，`0` 表示不设置限额。<br/>
        /// 仅当 `quota_granularity` 为 `all` 时有效；与 `trae_model_excess_quota` 互斥。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_excess_quota")]
        public long? TotalExcessQuota { get; set; }

        /// <summary>
        /// 成员使用 TRAE 内置模型时，指定单个模型可用的超额会话额度。仅当 `quota_granularity` 为 `per_model` 时有效；<br/>
        /// 与 `total_excess_quota` 互斥；模型名不得重复。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trae_model_excess_quota")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.QuotaTraeModelExcessQuota>? TraeModelExcessQuota { get; set; }

        /// <summary>
        /// 成员使用企业内置模型时可用的额度，生效与否不受 `quota_granularity` 限制；模型名不得重复。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_model_excess_quota")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.QuotaCustomModelExcessQuota>? CustomModelExcessQuota { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SetUserUsageQuotaRequest" /> class.
        /// </summary>
        /// <param name="traeModelQuotaType">
        /// 企业当前对 TRAE 内置模型采用的用量计算模式：<br/>
        /// - `token`：按 Token 计，仅对旧企业版套餐有效。<br/>
        /// - `price`：按金额计（单位：元），仅对新企业版套餐有效。
        /// </param>
        /// <param name="emails">
        /// 条件必填。目标成员的邮箱列表，与 `user_ids` 至少传入一个。可通过"获取成员列表"接口获取。
        /// </param>
        /// <param name="userIds">
        /// 条件必填。目标成员的 ID 列表，与 `emails` 至少传入一个。可通过"获取成员列表"接口获取。
        /// </param>
        /// <param name="basicQuota">
        /// 成员可用的基础会话额度。取值范围 [0, 企业整体限额]，`0` 表示不设置限额。<br/>
        /// 该额度来自共享额度池，仅对旗舰版套餐和 TRAE 内置模型生效；企业未开启共享额度池时传入将返回 60101。
        /// </param>
        /// <param name="totalExcessQuota">
        /// 成员使用 TRAE 内置模型时可用的全部模型总超额会话额度。取值范围 [0, 9999999998]，`0` 表示不设置限额。<br/>
        /// 仅当 `quota_granularity` 为 `all` 时有效；与 `trae_model_excess_quota` 互斥。
        /// </param>
        /// <param name="traeModelExcessQuota">
        /// 成员使用 TRAE 内置模型时，指定单个模型可用的超额会话额度。仅当 `quota_granularity` 为 `per_model` 时有效；<br/>
        /// 与 `total_excess_quota` 互斥；模型名不得重复。
        /// </param>
        /// <param name="customModelExcessQuota">
        /// 成员使用企业内置模型时可用的额度，生效与否不受 `quota_granularity` 限制；模型名不得重复。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SetUserUsageQuotaRequest(
            global::Trae.Admin.QuotaTraeModelQuotaType traeModelQuotaType,
            global::System.Collections.Generic.IList<string>? emails,
            global::System.Collections.Generic.IList<string>? userIds,
            long? basicQuota,
            long? totalExcessQuota,
            global::System.Collections.Generic.IList<global::Trae.Admin.QuotaTraeModelExcessQuota>? traeModelExcessQuota,
            global::System.Collections.Generic.IList<global::Trae.Admin.QuotaCustomModelExcessQuota>? customModelExcessQuota)
        {
            this.Emails = emails;
            this.UserIds = userIds;
            this.TraeModelQuotaType = traeModelQuotaType;
            this.BasicQuota = basicQuota;
            this.TotalExcessQuota = totalExcessQuota;
            this.TraeModelExcessQuota = traeModelExcessQuota;
            this.CustomModelExcessQuota = customModelExcessQuota;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SetUserUsageQuotaRequest" /> class.
        /// </summary>
        public SetUserUsageQuotaRequest()
        {
        }

    }
}