
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 某场景下的档位与新模型策略。
    /// </summary>
    public sealed partial class ModelScenario
    {
        /// <summary>
        /// 场景类型。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenarioType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.ModelScenarioTypeJsonConverter))]
        public global::Qoder.Admin.ModelScenarioType? ScenarioType { get; set; }

        /// <summary>
        /// 档位列表，按目录顺序；无档位时为 `[]`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("levels")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.ModelPolicy>? Levels { get; set; }

        /// <summary>
        /// 新模型列表；无新模型时为 `[]`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("newModels")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.ModelPolicy>? NewModels { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelScenario" /> class.
        /// </summary>
        /// <param name="scenarioType">
        /// 场景类型。
        /// </param>
        /// <param name="levels">
        /// 档位列表，按目录顺序；无档位时为 `[]`。
        /// </param>
        /// <param name="newModels">
        /// 新模型列表；无新模型时为 `[]`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelScenario(
            global::Qoder.Admin.ModelScenarioType? scenarioType,
            global::System.Collections.Generic.IList<global::Qoder.Admin.ModelPolicy>? levels,
            global::System.Collections.Generic.IList<global::Qoder.Admin.ModelPolicy>? newModels)
        {
            this.ScenarioType = scenarioType;
            this.Levels = levels;
            this.NewModels = newModels;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelScenario" /> class.
        /// </summary>
        public ModelScenario()
        {
        }

    }
}