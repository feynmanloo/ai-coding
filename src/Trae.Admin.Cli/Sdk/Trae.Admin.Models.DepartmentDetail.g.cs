
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 单个部门的详细信息（`getDepartment` 返回）。`sort_order`、`ctime`、`mtime`、`version` 仅出现在原文响应示例中，参数表未说明。
    /// </summary>
    public sealed partial class DepartmentDetail
    {
        /// <summary>
        /// 该部门的 ID。<br/>
        /// Example: 10001
        /// </summary>
        /// <example>10001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_id")]
        public string? DepartmentId { get; set; }

        /// <summary>
        /// 该部门直属的父部门的 ID。值为 `"0"` 时表示企业根部门。<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("parent_department_id")]
        public string? ParentDepartmentId { get; set; }

        /// <summary>
        /// 该部门的名称。<br/>
        /// Example: 研发部
        /// </summary>
        /// <example>研发部</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 该部门的完整归属路径，各级部门名称以 `/` 分隔。<br/>
        /// Example: 公司/研发部
        /// </summary>
        /// <example>公司/研发部</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("full_path")]
        public string? FullPath { get; set; }

        /// <summary>
        /// 该部门的层级深度。<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("depth")]
        public int? Depth { get; set; }

        /// <summary>
        /// 排序值（原文仅在示例中出现，未说明含义）。<br/>
        /// Example: 100
        /// </summary>
        /// <example>100</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sort_order")]
        public int? SortOrder { get; set; }

        /// <summary>
        /// 创建时间，Unix 时间戳（推测为秒；原文仅在示例中出现，未说明）。<br/>
        /// Example: 1780000000
        /// </summary>
        /// <example>1780000000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ctime")]
        public long? Ctime { get; set; }

        /// <summary>
        /// 最后修改时间，Unix 时间戳（推测为秒；原文仅在示例中出现，未说明）。<br/>
        /// Example: 1780500000
        /// </summary>
        /// <example>1780500000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("mtime")]
        public long? Mtime { get; set; }

        /// <summary>
        /// 部门数据版本号，用于并发控制（错误码 30107 部门版本冲突时需重新查询获取最新 `version`）。原文仅在示例中出现，未说明。<br/>
        /// Example: 3
        /// </summary>
        /// <example>3</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public long? Version { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DepartmentDetail" /> class.
        /// </summary>
        /// <param name="departmentId">
        /// 该部门的 ID。<br/>
        /// Example: 10001
        /// </param>
        /// <param name="parentDepartmentId">
        /// 该部门直属的父部门的 ID。值为 `"0"` 时表示企业根部门。<br/>
        /// Example: 0
        /// </param>
        /// <param name="name">
        /// 该部门的名称。<br/>
        /// Example: 研发部
        /// </param>
        /// <param name="fullPath">
        /// 该部门的完整归属路径，各级部门名称以 `/` 分隔。<br/>
        /// Example: 公司/研发部
        /// </param>
        /// <param name="depth">
        /// 该部门的层级深度。<br/>
        /// Example: 1
        /// </param>
        /// <param name="sortOrder">
        /// 排序值（原文仅在示例中出现，未说明含义）。<br/>
        /// Example: 100
        /// </param>
        /// <param name="ctime">
        /// 创建时间，Unix 时间戳（推测为秒；原文仅在示例中出现，未说明）。<br/>
        /// Example: 1780000000
        /// </param>
        /// <param name="mtime">
        /// 最后修改时间，Unix 时间戳（推测为秒；原文仅在示例中出现，未说明）。<br/>
        /// Example: 1780500000
        /// </param>
        /// <param name="version">
        /// 部门数据版本号，用于并发控制（错误码 30107 部门版本冲突时需重新查询获取最新 `version`）。原文仅在示例中出现，未说明。<br/>
        /// Example: 3
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DepartmentDetail(
            string? departmentId,
            string? parentDepartmentId,
            string? name,
            string? fullPath,
            int? depth,
            int? sortOrder,
            long? ctime,
            long? mtime,
            long? version)
        {
            this.DepartmentId = departmentId;
            this.ParentDepartmentId = parentDepartmentId;
            this.Name = name;
            this.FullPath = fullPath;
            this.Depth = depth;
            this.SortOrder = sortOrder;
            this.Ctime = ctime;
            this.Mtime = mtime;
            this.Version = version;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DepartmentDetail" /> class.
        /// </summary>
        public DepartmentDetail()
        {
        }

    }
}