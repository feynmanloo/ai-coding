
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetUserModelUsageData
    {
        /// <summary>
        /// 成员维度的结果列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.UsageUserModelUsageItem>? Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUserModelUsageData" /> class.
        /// </summary>
        /// <param name="items">
        /// 成员维度的结果列表。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetUserModelUsageData(
            global::System.Collections.Generic.IList<global::Trae.Admin.UsageUserModelUsageItem>? items)
        {
            this.Items = items;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUserModelUsageData" /> class.
        /// </summary>
        public GetUserModelUsageData()
        {
        }

    }
}