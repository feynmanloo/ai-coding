
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetDepartmentModelUsageRequest
    {
        /// <summary>
        /// 开始时间，Unix 秒级时间戳。时间跨度最长 180 天。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_time")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long StartTime { get; set; }

        /// <summary>
        /// 结束时间，Unix 秒级时间戳。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_time")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long EndTime { get; set; }

        /// <summary>
        /// 目标部门的 ID 列表，1 到 100 个。可通过"获取单个父部门的子部门"或"按关键词搜索部门"接口获取。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> DepartmentIds { get; set; }

        /// <summary>
        /// 是否包含目标部门所有后代部门的数据。`true` / `null` / 省略：包含；`false`：仅目标部门。<br/>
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
        /// Initializes a new instance of the <see cref="GetDepartmentModelUsageRequest" /> class.
        /// </summary>
        /// <param name="startTime">
        /// 开始时间，Unix 秒级时间戳。时间跨度最长 180 天。
        /// </param>
        /// <param name="endTime">
        /// 结束时间，Unix 秒级时间戳。
        /// </param>
        /// <param name="departmentIds">
        /// 目标部门的 ID 列表，1 到 100 个。可通过"获取单个父部门的子部门"或"按关键词搜索部门"接口获取。
        /// </param>
        /// <param name="includeSubtree">
        /// 是否包含目标部门所有后代部门的数据。`true` / `null` / 省略：包含；`false`：仅目标部门。<br/>
        /// Default Value: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDepartmentModelUsageRequest(
            long startTime,
            long endTime,
            global::System.Collections.Generic.IList<string> departmentIds,
            bool? includeSubtree)
        {
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.DepartmentIds = departmentIds ?? throw new global::System.ArgumentNullException(nameof(departmentIds));
            this.IncludeSubtree = includeSubtree;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentModelUsageRequest" /> class.
        /// </summary>
        public GetDepartmentModelUsageRequest()
        {
        }

    }
}