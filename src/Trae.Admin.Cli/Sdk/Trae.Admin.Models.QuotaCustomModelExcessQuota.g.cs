
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 成员在单个企业内置（自定义）模型中的可用额度。
    /// </summary>
    public sealed partial class QuotaCustomModelExcessQuota
    {
        /// <summary>
        /// 企业内置模型的展示名，区分大小写，须与模型列表中的名称完全一致。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 成员在该企业内置模型中可用的额度，单位为 Token。取值范围 [0, 9999999998]，`0` 表示不设置限额（不限制）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_quota")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long TokenQuota { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QuotaCustomModelExcessQuota" /> class.
        /// </summary>
        /// <param name="name">
        /// 企业内置模型的展示名，区分大小写，须与模型列表中的名称完全一致。
        /// </param>
        /// <param name="tokenQuota">
        /// 成员在该企业内置模型中可用的额度，单位为 Token。取值范围 [0, 9999999998]，`0` 表示不设置限额（不限制）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QuotaCustomModelExcessQuota(
            string name,
            long tokenQuota)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.TokenQuota = tokenQuota;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuotaCustomModelExcessQuota" /> class.
        /// </summary>
        public QuotaCustomModelExcessQuota()
        {
        }

    }
}