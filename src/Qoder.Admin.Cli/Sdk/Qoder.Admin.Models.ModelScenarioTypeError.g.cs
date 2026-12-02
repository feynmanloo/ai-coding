
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// `scenarioType` 无效时的特殊 400 响应体（不含 `requestId` 和 `code`）。
    /// </summary>
    public sealed partial class ModelScenarioTypeError
    {
        /// <summary>
        /// 错误说明。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public string? Error { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelScenarioTypeError" /> class.
        /// </summary>
        /// <param name="error">
        /// 错误说明。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelScenarioTypeError(
            string? error)
        {
            this.Error = error;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelScenarioTypeError" /> class.
        /// </summary>
        public ModelScenarioTypeError()
        {
        }

    }
}