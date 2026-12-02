
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateDepartmentData
    {
        /// <summary>
        /// 新创建的部门的 ID。<br/>
        /// Example: 10002
        /// </summary>
        /// <example>10002</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("department_id")]
        public string? DepartmentId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDepartmentData" /> class.
        /// </summary>
        /// <param name="departmentId">
        /// 新创建的部门的 ID。<br/>
        /// Example: 10002
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateDepartmentData(
            string? departmentId)
        {
            this.DepartmentId = departmentId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDepartmentData" /> class.
        /// </summary>
        public CreateDepartmentData()
        {
        }

    }
}