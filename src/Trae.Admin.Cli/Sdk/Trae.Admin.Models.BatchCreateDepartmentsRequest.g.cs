
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchCreateDepartmentsRequest
    {
        /// <summary>
        /// 待创建部门，1 至 100 个。条目之间相互独立，不能互为父子。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("departments")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Trae.Admin.BatchCreateDepartmentsItem> Departments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchCreateDepartmentsRequest" /> class.
        /// </summary>
        /// <param name="departments">
        /// 待创建部门，1 至 100 个。条目之间相互独立，不能互为父子。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchCreateDepartmentsRequest(
            global::System.Collections.Generic.IList<global::Trae.Admin.BatchCreateDepartmentsItem> departments)
        {
            this.Departments = departments ?? throw new global::System.ArgumentNullException(nameof(departments));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchCreateDepartmentsRequest" /> class.
        /// </summary>
        public BatchCreateDepartmentsRequest()
        {
        }

    }
}