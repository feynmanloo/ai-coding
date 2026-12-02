
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// Example: {"start_date":"2026-08-01","end_date":"2026-08-02","department_ids":["20001"]}
    /// </summary>
    public sealed partial class GetDepartmentMcpRankingRequest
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
        /// 返回使用量排行前 `top_n` 的 MCP。取值范围：[1, 100]。<br/>
        /// Default Value: 20
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("top_n")]
        public int? TopN { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentMcpRankingRequest" /> class.
        /// </summary>
        /// <param name="startDate">
        /// 开始日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-01
        /// </param>
        /// <param name="endDate">
        /// 结束日期。格式：YYYY-MM-DD。<br/>
        /// Example: 2026-08-02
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
        /// <param name="topN">
        /// 返回使用量排行前 `top_n` 的 MCP。取值范围：[1, 100]。<br/>
        /// Default Value: 20
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDepartmentMcpRankingRequest(
            string startDate,
            string endDate,
            global::System.Collections.Generic.IList<string> departmentIds,
            string? timezone,
            bool? includeSubtree,
            int? topN)
        {
            this.StartDate = startDate ?? throw new global::System.ArgumentNullException(nameof(startDate));
            this.EndDate = endDate ?? throw new global::System.ArgumentNullException(nameof(endDate));
            this.Timezone = timezone;
            this.DepartmentIds = departmentIds ?? throw new global::System.ArgumentNullException(nameof(departmentIds));
            this.IncludeSubtree = includeSubtree;
            this.TopN = topN;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentMcpRankingRequest" /> class.
        /// </summary>
        public GetDepartmentMcpRankingRequest()
        {
        }

    }
}