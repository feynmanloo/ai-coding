
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 成员在单个 TRAE 内置模型中的超额会话额度。
    /// </summary>
    public sealed partial class QuotaTraeModelExcessQuota
    {
        /// <summary>
        /// TRAE 内置模型的展示名，区分大小写，须与模型列表中的名称完全一致。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 成员在该 TRAE 内置模型中可用的超额会话额度。旧企业版套餐单位为 Token，新企业版套餐单位为元。<br/>
        /// 取值范围 [0, 9999999998]，`0` 表示不设置限额（不限制）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quota")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long Quota { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QuotaTraeModelExcessQuota" /> class.
        /// </summary>
        /// <param name="name">
        /// TRAE 内置模型的展示名，区分大小写，须与模型列表中的名称完全一致。
        /// </param>
        /// <param name="quota">
        /// 成员在该 TRAE 内置模型中可用的超额会话额度。旧企业版套餐单位为 Token，新企业版套餐单位为元。<br/>
        /// 取值范围 [0, 9999999998]，`0` 表示不设置限额（不限制）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QuotaTraeModelExcessQuota(
            string name,
            long quota)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Quota = quota;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuotaTraeModelExcessQuota" /> class.
        /// </summary>
        public QuotaTraeModelExcessQuota()
        {
        }

    }
}