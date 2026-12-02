
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// `user_ids` 与 `emails` 至少传入一个。<br/>
    /// Example: {"start_date":"2026-08-01","end_date":"2026-08-02","user_ids":["123456"],"use_git_ai":true}
    /// </summary>
    public sealed partial class GetUserAiMetricsRequest
    {
        /// <summary>
        /// 开始日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-01
        /// </summary>
        /// <example>2026-08-01</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_date")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string StartDate { get; set; }

        /// <summary>
        /// 结束日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-02
        /// </summary>
        /// <example>2026-08-02</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_date")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EndDate { get; set; }

        /// <summary>
        /// 时区，需使用 IANA 时区名称（如 `Asia/Shanghai`）。<br/>
        /// Default Value: Asia/Shanghai<br/>
        /// Example: Asia/Shanghai
        /// </summary>
        /// <example>Asia/Shanghai</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        /// <summary>
        /// 目标成员的 ID 列表。条件必填：与 `emails` 至少传一个；去重后 `user_ids` 与 `emails` 元素总数不超过 100。成员 ID 可通过「获取成员列表」接口获取。<br/>
        /// Example: [123456]
        /// </summary>
        /// <example>[123456]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_ids")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 目标成员的邮箱列表。条件必填：与 `user_ids` 至少传一个；去重后 `user_ids` 与 `emails` 元素总数不超过 100。成员邮箱可通过「获取成员列表」接口获取。<br/>
        /// Example: [alice@example.com]
        /// </summary>
        /// <example>[alice@example.com]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("emails")]
        public global::System.Collections.Generic.IList<string>? Emails { get; set; }

        /// <summary>
        /// 是否按 Git AI 统计口径返回代码贡献数据：`true` 按 Git AI 统计口径；`false` 按原有统计口径。<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("use_git_ai")]
        public bool? UseGitAi { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUserAiMetricsRequest" /> class.
        /// </summary>
        /// <param name="startDate">
        /// 开始日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-01
        /// </param>
        /// <param name="endDate">
        /// 结束日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-02
        /// </param>
        /// <param name="timezone">
        /// 时区，需使用 IANA 时区名称（如 `Asia/Shanghai`）。<br/>
        /// Default Value: Asia/Shanghai<br/>
        /// Example: Asia/Shanghai
        /// </param>
        /// <param name="userIds">
        /// 目标成员的 ID 列表。条件必填：与 `emails` 至少传一个；去重后 `user_ids` 与 `emails` 元素总数不超过 100。成员 ID 可通过「获取成员列表」接口获取。<br/>
        /// Example: [123456]
        /// </param>
        /// <param name="emails">
        /// 目标成员的邮箱列表。条件必填：与 `user_ids` 至少传一个；去重后 `user_ids` 与 `emails` 元素总数不超过 100。成员邮箱可通过「获取成员列表」接口获取。<br/>
        /// Example: [alice@example.com]
        /// </param>
        /// <param name="useGitAi">
        /// 是否按 Git AI 统计口径返回代码贡献数据：`true` 按 Git AI 统计口径；`false` 按原有统计口径。<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetUserAiMetricsRequest(
            string startDate,
            string endDate,
            string? timezone,
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? emails,
            bool? useGitAi)
        {
            this.StartDate = startDate ?? throw new global::System.ArgumentNullException(nameof(startDate));
            this.EndDate = endDate ?? throw new global::System.ArgumentNullException(nameof(endDate));
            this.Timezone = timezone;
            this.UserIds = userIds;
            this.Emails = emails;
            this.UseGitAi = useGitAi;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUserAiMetricsRequest" /> class.
        /// </summary>
        public GetUserAiMetricsRequest()
        {
        }

    }
}