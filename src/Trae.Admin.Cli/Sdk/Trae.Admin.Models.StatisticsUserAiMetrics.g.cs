
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 单个成员的 AI 使用数据。
    /// </summary>
    public sealed partial class StatisticsUserAiMetrics
    {
        /// <summary>
        /// 成员的 ID（数值）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public long? UserId { get; set; }

        /// <summary>
        /// 成员 ID 的字符串形式。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id_str")]
        public string? UserIdStr { get; set; }

        /// <summary>
        /// 成员的邮箱。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 成员的账号类型：`1` 全端账号；`2` Work 专属账号。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("account_type")]
        public int? AccountType { get; set; }

        /// <summary>
        /// 时间范围内的 AI 使用汇总指标（企业、部门、成员接口共用）。比率字段为百分比数值（文档描述为 %，但部门接口示例中出现 0.68 之类的小数，取值尺度以实际返回为准）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metrics")]
        public global::Trae.Admin.StatisticsAiMetrics? Metrics { get; set; }

        /// <summary>
        /// 成员的逐日数据。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("daily_trend")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsAiDailyMetrics>? DailyTrend { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsUserAiMetrics" /> class.
        /// </summary>
        /// <param name="userId">
        /// 成员的 ID（数值）。
        /// </param>
        /// <param name="userIdStr">
        /// 成员 ID 的字符串形式。
        /// </param>
        /// <param name="email">
        /// 成员的邮箱。
        /// </param>
        /// <param name="accountType">
        /// 成员的账号类型：`1` 全端账号；`2` Work 专属账号。
        /// </param>
        /// <param name="metrics">
        /// 时间范围内的 AI 使用汇总指标（企业、部门、成员接口共用）。比率字段为百分比数值（文档描述为 %，但部门接口示例中出现 0.68 之类的小数，取值尺度以实际返回为准）。
        /// </param>
        /// <param name="dailyTrend">
        /// 成员的逐日数据。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public StatisticsUserAiMetrics(
            long? userId,
            string? userIdStr,
            string? email,
            int? accountType,
            global::Trae.Admin.StatisticsAiMetrics? metrics,
            global::System.Collections.Generic.IList<global::Trae.Admin.StatisticsAiDailyMetrics>? dailyTrend)
        {
            this.UserId = userId;
            this.UserIdStr = userIdStr;
            this.Email = email;
            this.AccountType = accountType;
            this.Metrics = metrics;
            this.DailyTrend = dailyTrend;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="StatisticsUserAiMetrics" /> class.
        /// </summary>
        public StatisticsUserAiMetrics()
        {
        }

    }
}