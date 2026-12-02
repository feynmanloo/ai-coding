
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 计费组。计费组上限和用量均以 Credits 表示。
    /// </summary>
    public sealed partial class BillingGroup
    {
        /// <summary>
        /// 计费组 ID；系统内置组为 `unassigned`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// 组织 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organizationId")]
        public string? OrganizationId { get; set; }

        /// <summary>
        /// 计费组名称；系统内置组始终为 `Unassigned`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 描述；为空时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// 是否为系统内置 `Unassigned` 计费组。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isUnassigned")]
        public bool? IsUnassigned { get; set; }

        /// <summary>
        /// 当前分配到该组的成员数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberCount")]
        public int? MemberCount { get; set; }

        /// <summary>
        /// 统计期间 Credits 上限；`-1` 表示不限额，`0` 表示冻结。为当前配置，非历史快照。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limitAmount")]
        public double? LimitAmount { get; set; }

        /// <summary>
        /// 选中统计期间的 Credits 用量；该值可能超过配置的上限。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("currentUsed")]
        public double? CurrentUsed { get; set; }

        /// <summary>
        /// 选中统计期间用量是否已达到或超过非负上限。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isBlocked")]
        public bool? IsBlocked { get; set; }

        /// <summary>
        /// 创建人用户 ID；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("creatorId")]
        public string? CreatorId { get; set; }

        /// <summary>
        /// 创建时间，ISO 8601 格式；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// 最后更新时间，ISO 8601 格式；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updatedAt")]
        public global::System.DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingGroup" /> class.
        /// </summary>
        /// <param name="id">
        /// 计费组 ID；系统内置组为 `unassigned`。
        /// </param>
        /// <param name="organizationId">
        /// 组织 ID。
        /// </param>
        /// <param name="name">
        /// 计费组名称；系统内置组始终为 `Unassigned`。
        /// </param>
        /// <param name="description">
        /// 描述；为空时省略。
        /// </param>
        /// <param name="isUnassigned">
        /// 是否为系统内置 `Unassigned` 计费组。
        /// </param>
        /// <param name="memberCount">
        /// 当前分配到该组的成员数。
        /// </param>
        /// <param name="limitAmount">
        /// 统计期间 Credits 上限；`-1` 表示不限额，`0` 表示冻结。为当前配置，非历史快照。
        /// </param>
        /// <param name="currentUsed">
        /// 选中统计期间的 Credits 用量；该值可能超过配置的上限。
        /// </param>
        /// <param name="isBlocked">
        /// 选中统计期间用量是否已达到或超过非负上限。
        /// </param>
        /// <param name="creatorId">
        /// 创建人用户 ID；不可用时省略。
        /// </param>
        /// <param name="createdAt">
        /// 创建时间，ISO 8601 格式；不可用时省略。
        /// </param>
        /// <param name="updatedAt">
        /// 最后更新时间，ISO 8601 格式；不可用时省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BillingGroup(
            string? id,
            string? organizationId,
            string? name,
            string? description,
            bool? isUnassigned,
            int? memberCount,
            double? limitAmount,
            double? currentUsed,
            bool? isBlocked,
            string? creatorId,
            global::System.DateTime? createdAt,
            global::System.DateTime? updatedAt)
        {
            this.Id = id;
            this.OrganizationId = organizationId;
            this.Name = name;
            this.Description = description;
            this.IsUnassigned = isUnassigned;
            this.MemberCount = memberCount;
            this.LimitAmount = limitAmount;
            this.CurrentUsed = currentUsed;
            this.IsBlocked = isBlocked;
            this.CreatorId = creatorId;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingGroup" /> class.
        /// </summary>
        public BillingGroup()
        {
        }

    }
}