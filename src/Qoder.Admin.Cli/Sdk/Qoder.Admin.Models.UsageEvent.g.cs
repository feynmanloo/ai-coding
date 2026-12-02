
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 聚合 Credits 用量记录（成员或组织维度）。
    /// </summary>
    public sealed partial class UsageEvent
    {
        /// <summary>
        /// 聚合用量记录的稳定唯一 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eventId")]
        public string? EventId { get; set; }

        /// <summary>
        /// 开始时间（Unix 毫秒时间戳）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestamp")]
        public long? Timestamp { get; set; }

        /// <summary>
        /// 用量事件开始时间，UTC RFC 3339 格式并保留毫秒精度，与 `timestamp` 表示同一时刻；不随后续上报变化。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("beginAt")]
        public global::System.DateTime? BeginAt { get; set; }

        /// <summary>
        /// 最新上报的用量事件结束时间，UTC RFC 3339 格式并保留毫秒精度；不可用时不返回该字段。会随同一事件的新用量上报而更新。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finishAt")]
        public global::System.DateTime? FinishAt { get; set; }

        /// <summary>
        /// 用户 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 组织成员 ID；无法补充成员信息时可能不返回。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberId")]
        public string? MemberId { get; set; }

        /// <summary>
        /// 用户邮箱（可能为空或不返回）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userEmail")]
        public string? UserEmail { get; set; }

        /// <summary>
        /// 会话 ID（可能为空）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sessionId")]
        public string? SessionId { get; set; }

        /// <summary>
        /// 来源：`IDE`、`CLI`、`JetBrains Plugin`、`Web`、`QoderWork`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public string? Source { get; set; }

        /// <summary>
        /// 操作：`Inline Chat`、`Ask`、`Agent`、`Repo Wiki`、`Quest`、`Plan Mode`、`Code Review`、`Optimize Input`、`Voice Input`、`Experts`、`Image`（文档示例中还出现 `Completion`，故不做严格枚举）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operation")]
        public string? Operation { get; set; }

        /// <summary>
        /// 模型等级（可能为空或不返回）：`Auto`、`Performance`、`Efficient`、`Lite`、`Ultimate`、`Vision`、`Qwen-Coder-Qoder-1.0`、`Kimi-K2.5`、`GLM-5`、`MiniMax-M2.5`、`DeepSeek-V4.0`、`Qwen3.5-Plus`、`Standard`、`Premium`、`Enterprise`。`Lite` 仅表示历史用量。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelTier")]
        public string? ModelTier { get; set; }

        /// <summary>
        /// 折后计费 Credits；组织维度可能出现退款、冲正等负值。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credits")]
        public double? Credits { get; set; }

        /// <summary>
        /// 折后应付金额（USD）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost")]
        public double? Cost { get; set; }

        /// <summary>
        /// 原价应付金额（USD）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("originalCost")]
        public double? OriginalCost { get; set; }

        /// <summary>
        /// 原价计费 Credits。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("originalCredits")]
        public double? OriginalCredits { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageEvent" /> class.
        /// </summary>
        /// <param name="eventId">
        /// 聚合用量记录的稳定唯一 ID。
        /// </param>
        /// <param name="timestamp">
        /// 开始时间（Unix 毫秒时间戳）。
        /// </param>
        /// <param name="beginAt">
        /// 用量事件开始时间，UTC RFC 3339 格式并保留毫秒精度，与 `timestamp` 表示同一时刻；不随后续上报变化。
        /// </param>
        /// <param name="finishAt">
        /// 最新上报的用量事件结束时间，UTC RFC 3339 格式并保留毫秒精度；不可用时不返回该字段。会随同一事件的新用量上报而更新。
        /// </param>
        /// <param name="userId">
        /// 用户 ID。
        /// </param>
        /// <param name="memberId">
        /// 组织成员 ID；无法补充成员信息时可能不返回。
        /// </param>
        /// <param name="userEmail">
        /// 用户邮箱（可能为空或不返回）。
        /// </param>
        /// <param name="sessionId">
        /// 会话 ID（可能为空）。
        /// </param>
        /// <param name="source">
        /// 来源：`IDE`、`CLI`、`JetBrains Plugin`、`Web`、`QoderWork`。
        /// </param>
        /// <param name="operation">
        /// 操作：`Inline Chat`、`Ask`、`Agent`、`Repo Wiki`、`Quest`、`Plan Mode`、`Code Review`、`Optimize Input`、`Voice Input`、`Experts`、`Image`（文档示例中还出现 `Completion`，故不做严格枚举）。
        /// </param>
        /// <param name="modelTier">
        /// 模型等级（可能为空或不返回）：`Auto`、`Performance`、`Efficient`、`Lite`、`Ultimate`、`Vision`、`Qwen-Coder-Qoder-1.0`、`Kimi-K2.5`、`GLM-5`、`MiniMax-M2.5`、`DeepSeek-V4.0`、`Qwen3.5-Plus`、`Standard`、`Premium`、`Enterprise`。`Lite` 仅表示历史用量。
        /// </param>
        /// <param name="credits">
        /// 折后计费 Credits；组织维度可能出现退款、冲正等负值。
        /// </param>
        /// <param name="cost">
        /// 折后应付金额（USD）。
        /// </param>
        /// <param name="originalCost">
        /// 原价应付金额（USD）。
        /// </param>
        /// <param name="originalCredits">
        /// 原价计费 Credits。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageEvent(
            string? eventId,
            long? timestamp,
            global::System.DateTime? beginAt,
            global::System.DateTime? finishAt,
            string? userId,
            string? memberId,
            string? userEmail,
            string? sessionId,
            string? source,
            string? operation,
            string? modelTier,
            double? credits,
            double? cost,
            double? originalCost,
            double? originalCredits)
        {
            this.EventId = eventId;
            this.Timestamp = timestamp;
            this.BeginAt = beginAt;
            this.FinishAt = finishAt;
            this.UserId = userId;
            this.MemberId = memberId;
            this.UserEmail = userEmail;
            this.SessionId = sessionId;
            this.Source = source;
            this.Operation = operation;
            this.ModelTier = modelTier;
            this.Credits = credits;
            this.Cost = cost;
            this.OriginalCost = originalCost;
            this.OriginalCredits = originalCredits;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageEvent" /> class.
        /// </summary>
        public UsageEvent()
        {
        }

    }
}