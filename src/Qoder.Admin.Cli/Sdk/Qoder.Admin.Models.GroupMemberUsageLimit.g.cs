
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 当前个人用量上限；不可用时省略。
    /// </summary>
    public sealed partial class GroupMemberUsageLimit
    {
        /// <summary>
        /// 配额标识。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quotaKey")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string QuotaKey { get; set; }

        /// <summary>
        /// 上限值；`-1` 表示不限额。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limitValue")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double LimitValue { get; set; }

        /// <summary>
        /// 当前统计期间已用量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usedValue")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double UsedValue { get; set; }

        /// <summary>
        /// 重置周期；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resetCycle")]
        public string? ResetCycle { get; set; }

        /// <summary>
        /// 该上限是否生效。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isActive")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsActive { get; set; }

        /// <summary>
        /// 上次重置时间；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastResetAt")]
        public global::System.DateTime? LastResetAt { get; set; }

        /// <summary>
        /// 下次重置时间；不可用时省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextResetAt")]
        public global::System.DateTime? NextResetAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupMemberUsageLimit" /> class.
        /// </summary>
        /// <param name="quotaKey">
        /// 配额标识。
        /// </param>
        /// <param name="limitValue">
        /// 上限值；`-1` 表示不限额。
        /// </param>
        /// <param name="usedValue">
        /// 当前统计期间已用量。
        /// </param>
        /// <param name="isActive">
        /// 该上限是否生效。
        /// </param>
        /// <param name="resetCycle">
        /// 重置周期；不可用时省略。
        /// </param>
        /// <param name="lastResetAt">
        /// 上次重置时间；不可用时省略。
        /// </param>
        /// <param name="nextResetAt">
        /// 下次重置时间；不可用时省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GroupMemberUsageLimit(
            string quotaKey,
            double limitValue,
            double usedValue,
            bool isActive,
            string? resetCycle,
            global::System.DateTime? lastResetAt,
            global::System.DateTime? nextResetAt)
        {
            this.QuotaKey = quotaKey ?? throw new global::System.ArgumentNullException(nameof(quotaKey));
            this.LimitValue = limitValue;
            this.UsedValue = usedValue;
            this.ResetCycle = resetCycle;
            this.IsActive = isActive;
            this.LastResetAt = lastResetAt;
            this.NextResetAt = nextResetAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupMemberUsageLimit" /> class.
        /// </summary>
        public GroupMemberUsageLimit()
        {
        }

    }
}