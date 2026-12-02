
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetDepartmentModelUsageData
    {
        /// <summary>
        /// 部门维度的结果列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.UsageDepartmentModelUsageItem>? Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentModelUsageData" /> class.
        /// </summary>
        /// <param name="items">
        /// 部门维度的结果列表。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDepartmentModelUsageData(
            global::System.Collections.Generic.IList<global::Trae.Admin.UsageDepartmentModelUsageItem>? items)
        {
            this.Items = items;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentModelUsageData" /> class.
        /// </summary>
        public GetDepartmentModelUsageData()
        {
        }

    }
}