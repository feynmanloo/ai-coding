
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 模型场景列表。
    /// </summary>
    public sealed partial class ListOfficialModelsResponse
    {
        /// <summary>
        /// 场景列表；省略 `scenarioType` 时固定按 `general`、`experts`、`qoderwork` 顺序返回三项。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenarios")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.ModelScenario>? Scenarios { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOfficialModelsResponse" /> class.
        /// </summary>
        /// <param name="scenarios">
        /// 场景列表；省略 `scenarioType` 时固定按 `general`、`experts`、`qoderwork` 顺序返回三项。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListOfficialModelsResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.ModelScenario>? scenarios)
        {
            this.Scenarios = scenarios;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListOfficialModelsResponse" /> class.
        /// </summary>
        public ListOfficialModelsResponse()
        {
        }

    }
}