
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 资源额度概览
    /// </summary>
    public sealed partial class GetResourcesOverviewResponseData
    {
        /// <summary>
        /// 企业 ID<br/>
        /// Example: enterpriseID
        /// </summary>
        /// <example>enterpriseID</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enterpriseId")]
        public string? EnterpriseId { get; set; }

        /// <summary>
        /// 资源项列表；不适用的资源类型不返回
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItem>? Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetResourcesOverviewResponseData" /> class.
        /// </summary>
        /// <param name="enterpriseId">
        /// 企业 ID<br/>
        /// Example: enterpriseID
        /// </param>
        /// <param name="items">
        /// 资源项列表；不适用的资源类型不返回
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetResourcesOverviewResponseData(
            string? enterpriseId,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.GetResourcesOverviewResponseDataItem>? items)
        {
            this.EnterpriseId = enterpriseId;
            this.Items = items;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetResourcesOverviewResponseData" /> class.
        /// </summary>
        public GetResourcesOverviewResponseData()
        {
        }

    }
}