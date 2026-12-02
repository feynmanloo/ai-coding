
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 服务账号。供应用和服务调用 Qoder，不对应组织成员，也不占用成员席位。
    /// </summary>
    public sealed partial class ServiceAccount
    {
        /// <summary>
        /// 服务账号 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 所属组织 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organizationId")]
        public string? OrganizationId { get; set; }

        /// <summary>
        /// 服务账号名称（当前值）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 描述；为空时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// 账号状态：`active` 或 `archived`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.ServiceAccountStatusJsonConverter))]
        public global::Qoder.Admin.ServiceAccountStatus? Status { get; set; }

        /// <summary>
        /// Token 生效边界，UTC RFC 3339；为空时不返回。归档后为归档时间。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tokenValidAfter")]
        public global::System.DateTime? TokenValidAfter { get; set; }

        /// <summary>
        /// 创建操作主体 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdBy")]
        public string? CreatedBy { get; set; }

        /// <summary>
        /// 创建时间，UTC RFC 3339。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// 更新时间，UTC RFC 3339。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// 当前有效且未过期的长期 Key 数量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("activeKeyCount")]
        public int? ActiveKeyCount { get; set; }

        /// <summary>
        /// 最近一次成功使用时间；从未使用时不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastUsedAt")]
        public global::System.DateTime? LastUsedAt { get; set; }

        /// <summary>
        /// 当前组织账期的 Credits 用量上限（列表接口中为所选账期的上限，历史限额缺失时返回 `-1`）；`-1` 不设置独立上限，`0` 冻结新增 Credits 消耗，大于 `0` 为当前账期最多可使用的 Credits。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limitAmount")]
        public double? LimitAmount { get; set; }

        /// <summary>
        /// 当前组织账期已累计使用的 Credits（列表接口中为所选账期；没有用量时为 `0`）。可能超过所设上限。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usedAmount")]
        public double? UsedAmount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccount" /> class.
        /// </summary>
        /// <param name="id">
        /// 服务账号 ID。
        /// </param>
        /// <param name="organizationId">
        /// 所属组织 ID。
        /// </param>
        /// <param name="name">
        /// 服务账号名称（当前值）。
        /// </param>
        /// <param name="description">
        /// 描述；为空时不返回。
        /// </param>
        /// <param name="status">
        /// 账号状态：`active` 或 `archived`。
        /// </param>
        /// <param name="tokenValidAfter">
        /// Token 生效边界，UTC RFC 3339；为空时不返回。归档后为归档时间。
        /// </param>
        /// <param name="createdBy">
        /// 创建操作主体 ID。
        /// </param>
        /// <param name="createdAt">
        /// 创建时间，UTC RFC 3339。
        /// </param>
        /// <param name="updatedAt">
        /// 更新时间，UTC RFC 3339。
        /// </param>
        /// <param name="activeKeyCount">
        /// 当前有效且未过期的长期 Key 数量。
        /// </param>
        /// <param name="lastUsedAt">
        /// 最近一次成功使用时间；从未使用时不返回。
        /// </param>
        /// <param name="limitAmount">
        /// 当前组织账期的 Credits 用量上限（列表接口中为所选账期的上限，历史限额缺失时返回 `-1`）；`-1` 不设置独立上限，`0` 冻结新增 Credits 消耗，大于 `0` 为当前账期最多可使用的 Credits。
        /// </param>
        /// <param name="usedAmount">
        /// 当前组织账期已累计使用的 Credits（列表接口中为所选账期；没有用量时为 `0`）。可能超过所设上限。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ServiceAccount(
            string? id,
            string? organizationId,
            string? name,
            string? description,
            global::Qoder.Admin.ServiceAccountStatus? status,
            global::System.DateTime? tokenValidAfter,
            string? createdBy,
            global::System.DateTime? createdAt,
            global::System.DateTime? updatedAt,
            int? activeKeyCount,
            global::System.DateTime? lastUsedAt,
            double? limitAmount,
            double? usedAmount)
        {
            this.Id = id;
            this.OrganizationId = organizationId;
            this.Name = name;
            this.Description = description;
            this.Status = status;
            this.TokenValidAfter = tokenValidAfter;
            this.CreatedBy = createdBy;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.ActiveKeyCount = activeKeyCount;
            this.LastUsedAt = lastUsedAt;
            this.LimitAmount = limitAmount;
            this.UsedAmount = usedAmount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAccount" /> class.
        /// </summary>
        public ServiceAccount()
        {
        }

    }
}