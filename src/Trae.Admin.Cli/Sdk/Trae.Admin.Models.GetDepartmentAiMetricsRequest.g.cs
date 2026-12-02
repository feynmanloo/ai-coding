
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// Example: {"start_date":"2026-08-01","end_date":"2026-08-15","department_ids":["20001"],"include_subtree":false}
    /// </summary>
    public sealed partial class GetDepartmentAiMetricsRequest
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
        /// Example: 2026-08-15
        /// </summary>
        /// <example>2026-08-15</example>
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
        /// 目标部门的 ID 列表，1 至 100 个。部门 ID 可通过「获取单个父部门下的子部门」或「按关键字搜索部门」接口获取。<br/>
        /// Example: [20001]
        /// </summary>
        /// <example>[20001]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> DepartmentIds { get; set; }

        /// <summary>
        /// 是否包含目标部门所有后代部门的数据：`true` / `null` / 省略 表示包含所有后代部门；`false` 仅包含目标部门。<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_subtree")]
        public bool? IncludeSubtree { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentAiMetricsRequest" /> class.
        /// </summary>
        /// <param name="startDate">
        /// 开始日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-01
        /// </param>
        /// <param name="endDate">
        /// 结束日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-15
        /// </param>
        /// <param name="departmentIds">
        /// 目标部门的 ID 列表，1 至 100 个。部门 ID 可通过「获取单个父部门下的子部门」或「按关键字搜索部门」接口获取。<br/>
        /// Example: [20001]
        /// </param>
        /// <param name="timezone">
        /// 时区，需使用 IANA 时区名称（如 `Asia/Shanghai`）。<br/>
        /// Default Value: Asia/Shanghai<br/>
        /// Example: Asia/Shanghai
        /// </param>
        /// <param name="includeSubtree">
        /// 是否包含目标部门所有后代部门的数据：`true` / `null` / 省略 表示包含所有后代部门；`false` 仅包含目标部门。<br/>
        /// Default Value: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDepartmentAiMetricsRequest(
            string startDate,
            string endDate,
            global::System.Collections.Generic.IList<string> departmentIds,
            string? timezone,
            bool? includeSubtree)
        {
            this.StartDate = startDate ?? throw new global::System.ArgumentNullException(nameof(startDate));
            this.EndDate = endDate ?? throw new global::System.ArgumentNullException(nameof(endDate));
            this.Timezone = timezone;
            this.DepartmentIds = departmentIds ?? throw new global::System.ArgumentNullException(nameof(departmentIds));
            this.IncludeSubtree = includeSubtree;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentAiMetricsRequest" /> class.
        /// </summary>
        public GetDepartmentAiMetricsRequest()
        {
        }

    }
}