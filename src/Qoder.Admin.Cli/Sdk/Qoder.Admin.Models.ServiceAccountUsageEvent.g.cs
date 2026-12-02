
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 服务账号用量事件。
    /// </summary>
    public sealed partial class ServiceAccountUsageEvent
    {
        /// <summary>
        /// 用量事件的稳定唯一 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eventId")]
        public string? EventId { get; set; }

        /// <summary>
        /// 事件开始时间，Unix 毫秒时间戳。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestamp")]
        public long? Timestamp { get; set; }

        /// <summary>
        /// 事件运行时长，单位毫秒；结束时间早于开始时间时返回 `0`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("durationMs")]
        public long? DurationMs { get; set; }

        /// <summary>
        /// 固定为 `serviceAccount`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("principalType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.ServiceAccountUsageEventPrincipalTypeJsonConverter))]
        public global::Qoder.Admin.ServiceAccountUsageEventPrincipalType? PrincipalType { get; set; }

        /// <summary>
        /// 服务账号主体的服务账号 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("serviceAccountId")]
        public string? ServiceAccountId { get; set; }

        /// <summary>
        /// 会话 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sessionId")]
        public string? SessionId { get; set; }

        /// <summary>
        /// 用量来源。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        public string? Source { get; set; }

        /// <summary>
        /// 用量操作。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operation")]
        public string? Operation { get; set; }

        /// <summary>
        /// 可选；模型等级。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelTier")]
        public string? ModelTier { get; set; }

        /// <summary>
        /// 本条事件的折后计费 Credits，大于或等于 0。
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
        /// Initializes a new instance of the <see cref="ServiceAccountUsageEvent" /> class.
        /// </summary>
        /// <param name="eventId">
        /// 用量事件的稳定唯一 ID。
        /// </param>
        /// <param name="timestamp">
        /// 事件开始时间，Unix 毫秒时间戳。
        /// </param>
        /// <param name="durationMs">
        /// 事件运行时长，单位毫秒；结束时间早于开始时间时返回 `0`。
        /// </param>
        /// <param name="principalType">
        /// 固定为 `serviceAccount`。
        /// </param>
        /// <param name="serviceAccountId">
        /// 服务账号主体的服务账号 ID。
        /// </param>
        /// <param name="sessionId">
        /// 会话 ID。
        /// </param>
        /// <param name="source">
        /// 用量来源。
        /// </param>
        /// <param name="operation">
        /// 用量操作。
        /// </param>
        /// <param name="modelTier">
        /// 可选；模型等级。
        /// </param>
        /// <param name="credits">
        /// 本条事件的折后计费 Credits，大于或等于 0。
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
        public ServiceAccountUsageEvent(
            string? eventId,
            long? timestamp,
            long? durationMs,
            global::Qoder.Admin.ServiceAccountUsageEventPrincipalType? principalType,
            string? serviceAccountId,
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
            this.DurationMs = durationMs;
            this.PrincipalType = principalType;
            this.ServiceAccountId = serviceAccountId;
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
        /// Initializes a new instance of the <see cref="ServiceAccountUsageEvent" /> class.
        /// </summary>
        public ServiceAccountUsageEvent()
        {
        }

    }
}