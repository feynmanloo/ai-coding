
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryUserUsageQuotaData
    {
        /// <summary>
        /// 企业当前对 TRAE 内置模型采用的用量计算模式：<br/>
        /// - `token`：按 Token 计，仅对旧企业版套餐有效。<br/>
        /// - `price`：按金额计（单位：元），仅对新企业版套餐有效。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trae_model_quota_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.QuotaTraeModelQuotaTypeJsonConverter))]
        public global::Trae.Admin.QuotaTraeModelQuotaType? TraeModelQuotaType { get; set; }

        /// <summary>
        /// 企业当前是否已启用"共享额度池（池化）"功能。该功能仅对新旗舰版套餐和 TRAE 内置模型生效。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pooling_enabled")]
        public bool? PoolingEnabled { get; set; }

        /// <summary>
        /// 企业当前的额度配置粒度：<br/>
        /// - `all`：为全部模型设置一个总额度。<br/>
        /// - `per_model`：为每个模型单独设置额度。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quota_granularity")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.QuotaGranularityJsonConverter))]
        public global::Trae.Admin.QuotaGranularity? QuotaGranularity { get; set; }

        /// <summary>
        /// 已查询到的成员用量限额信息。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("users")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.QuotaUserUsageQuota>? Users { get; set; }

        /// <summary>
        /// 未查询到或不属于当前企业的成员标识（邮箱或用户 ID，按传入值返回）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("not_found_users")]
        public global::System.Collections.Generic.IList<string>? NotFoundUsers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUserUsageQuotaData" /> class.
        /// </summary>
        /// <param name="traeModelQuotaType">
        /// 企业当前对 TRAE 内置模型采用的用量计算模式：<br/>
        /// - `token`：按 Token 计，仅对旧企业版套餐有效。<br/>
        /// - `price`：按金额计（单位：元），仅对新企业版套餐有效。
        /// </param>
        /// <param name="poolingEnabled">
        /// 企业当前是否已启用"共享额度池（池化）"功能。该功能仅对新旗舰版套餐和 TRAE 内置模型生效。
        /// </param>
        /// <param name="quotaGranularity">
        /// 企业当前的额度配置粒度：<br/>
        /// - `all`：为全部模型设置一个总额度。<br/>
        /// - `per_model`：为每个模型单独设置额度。
        /// </param>
        /// <param name="users">
        /// 已查询到的成员用量限额信息。
        /// </param>
        /// <param name="notFoundUsers">
        /// 未查询到或不属于当前企业的成员标识（邮箱或用户 ID，按传入值返回）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryUserUsageQuotaData(
            global::Trae.Admin.QuotaTraeModelQuotaType? traeModelQuotaType,
            bool? poolingEnabled,
            global::Trae.Admin.QuotaGranularity? quotaGranularity,
            global::System.Collections.Generic.IList<global::Trae.Admin.QuotaUserUsageQuota>? users,
            global::System.Collections.Generic.IList<string>? notFoundUsers)
        {
            this.TraeModelQuotaType = traeModelQuotaType;
            this.PoolingEnabled = poolingEnabled;
            this.QuotaGranularity = quotaGranularity;
            this.Users = users;
            this.NotFoundUsers = notFoundUsers;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryUserUsageQuotaData" /> class.
        /// </summary>
        public QueryUserUsageQuotaData()
        {
        }

    }
}