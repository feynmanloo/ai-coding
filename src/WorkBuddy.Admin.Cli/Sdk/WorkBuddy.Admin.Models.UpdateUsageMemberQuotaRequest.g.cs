
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateUsageMemberQuotaRequest
    {
        /// <summary>
        /// 用户 UUID 列表（推荐使用，与 userNames 至少提供一个）<br/>
        /// Example: [9f6fa994-1a55-46bc-8e81-1f0d9b687693]
        /// </summary>
        /// <example>[9f6fa994-1a55-46bc-8e81-1f0d9b687693]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 用户名列表（与 userIds 至少提供一个），单次最多 20 个。 ⚠️ 含特殊符号、空格、中英文混排、全半角差异、Emoji 等字符时可能无法匹配， 导致目标成员额度未被调整且调用方无法感知，优先推荐使用 userIds。<br/>
        /// Example: [user002]
        /// </summary>
        /// <example>[user002]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userNames")]
        public global::System.Collections.Generic.IList<string>? UserNames { get; set; }

        /// <summary>
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </summary>
        /// <example>[2e9ab64edad74b8caa31fa5272d7ab67]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidAliasIds")]
        public global::System.Collections.Generic.IList<string>? OneidAliasIds { get; set; }

        /// <summary>
        /// 限量类型：limited（有限量）、unlimited（不限量）<br/>
        /// Example: limited
        /// </summary>
        /// <example>limited</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("limitType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.UpdateUsageMemberQuotaRequestLimitTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.UpdateUsageMemberQuotaRequestLimitType LimitType { get; set; }

        /// <summary>
        /// 新限量值（Credits），limitType=limited 时必填，取值范围 1 ~ 999999999（如需不限量请设置 limitType=unlimited）<br/>
        /// Example: 5000
        /// </summary>
        /// <example>5000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("newLimit")]
        public long? NewLimit { get; set; }

        /// <summary>
        /// 周期类型，默认 MONTHLY（可不传）<br/>
        /// Example: MONTHLY
        /// </summary>
        /// <example>MONTHLY</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cycleType")]
        public string? CycleType { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsageMemberQuotaRequest" /> class.
        /// </summary>
        /// <param name="limitType">
        /// 限量类型：limited（有限量）、unlimited（不限量）<br/>
        /// Example: limited
        /// </param>
        /// <param name="userIds">
        /// 用户 UUID 列表（推荐使用，与 userNames 至少提供一个）<br/>
        /// Example: [9f6fa994-1a55-46bc-8e81-1f0d9b687693]
        /// </param>
        /// <param name="userNames">
        /// 用户名列表（与 userIds 至少提供一个），单次最多 20 个。 ⚠️ 含特殊符号、空格、中英文混排、全半角差异、Emoji 等字符时可能无法匹配， 导致目标成员额度未被调整且调用方无法感知，优先推荐使用 userIds。<br/>
        /// Example: [user002]
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="newLimit">
        /// 新限量值（Credits），limitType=limited 时必填，取值范围 1 ~ 999999999（如需不限量请设置 limitType=unlimited）<br/>
        /// Example: 5000
        /// </param>
        /// <param name="cycleType">
        /// 周期类型，默认 MONTHLY（可不传）<br/>
        /// Example: MONTHLY
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateUsageMemberQuotaRequest(
            global::WorkBuddy.Admin.UpdateUsageMemberQuotaRequestLimitType limitType,
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? userNames,
            global::System.Collections.Generic.IList<string>? oneidAliasIds,
            long? newLimit,
            string? cycleType)
        {
            this.UserIds = userIds;
            this.UserNames = userNames;
            this.OneidAliasIds = oneidAliasIds;
            this.LimitType = limitType;
            this.NewLimit = newLimit;
            this.CycleType = cycleType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUsageMemberQuotaRequest" /> class.
        /// </summary>
        public UpdateUsageMemberQuotaRequest()
        {
        }

    }
}