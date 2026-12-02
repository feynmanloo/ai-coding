
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 企业额度控制周期信息
    /// </summary>
    public sealed partial class GetUsageQuotaCycleResponseData
    {
        /// <summary>
        /// 额度控制周期类型（限量档位标签，不决定周期切分口径）<br/>
        /// Example: MONTHLY
        /// </summary>
        /// <example>MONTHLY</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cycleType")]
        public string? CycleType { get; set; }

        /// <summary>
        /// 周期切分模式。default=按订阅生效日切片，natural_month=自然月切片<br/>
        /// Example: default
        /// </summary>
        /// <example>default</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cycleMode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.GetUsageQuotaCycleResponseDataCycleModeJsonConverter))]
        public global::WorkBuddy.Admin.GetUsageQuotaCycleResponseDataCycleMode? CycleMode { get; set; }

        /// <summary>
        /// 当前周期起点（含），RFC3339；无有效订阅时为空串<br/>
        /// Example: 2026-08-12T00:00:00+08:00
        /// </summary>
        /// <example>2026-08-12T00:00:00+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cycleStart")]
        public global::System.DateTime? CycleStart { get; set; }

        /// <summary>
        /// 当前周期终点（含，周期最后一秒），RFC3339；无有效订阅时为空串<br/>
        /// Example: 2026-09-11T23:59:59+08:00
        /// </summary>
        /// <example>2026-09-11T23:59:59+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("cycleEnd")]
        public global::System.DateTime? CycleEnd { get; set; }

        /// <summary>
        /// 下一周期起点，RFC3339，等于 cycleEnd + 1 秒；无有效订阅时为空串<br/>
        /// Example: 2026-09-12T00:00:00+08:00
        /// </summary>
        /// <example>2026-09-12T00:00:00+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextCycleStart")]
        public global::System.DateTime? NextCycleStart { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUsageQuotaCycleResponseData" /> class.
        /// </summary>
        /// <param name="cycleType">
        /// 额度控制周期类型（限量档位标签，不决定周期切分口径）<br/>
        /// Example: MONTHLY
        /// </param>
        /// <param name="cycleMode">
        /// 周期切分模式。default=按订阅生效日切片，natural_month=自然月切片<br/>
        /// Example: default
        /// </param>
        /// <param name="cycleStart">
        /// 当前周期起点（含），RFC3339；无有效订阅时为空串<br/>
        /// Example: 2026-08-12T00:00:00+08:00
        /// </param>
        /// <param name="cycleEnd">
        /// 当前周期终点（含，周期最后一秒），RFC3339；无有效订阅时为空串<br/>
        /// Example: 2026-09-11T23:59:59+08:00
        /// </param>
        /// <param name="nextCycleStart">
        /// 下一周期起点，RFC3339，等于 cycleEnd + 1 秒；无有效订阅时为空串<br/>
        /// Example: 2026-09-12T00:00:00+08:00
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetUsageQuotaCycleResponseData(
            string? cycleType,
            global::WorkBuddy.Admin.GetUsageQuotaCycleResponseDataCycleMode? cycleMode,
            global::System.DateTime? cycleStart,
            global::System.DateTime? cycleEnd,
            global::System.DateTime? nextCycleStart)
        {
            this.CycleType = cycleType;
            this.CycleMode = cycleMode;
            this.CycleStart = cycleStart;
            this.CycleEnd = cycleEnd;
            this.NextCycleStart = nextCycleStart;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUsageQuotaCycleResponseData" /> class.
        /// </summary>
        public GetUsageQuotaCycleResponseData()
        {
        }

    }
}