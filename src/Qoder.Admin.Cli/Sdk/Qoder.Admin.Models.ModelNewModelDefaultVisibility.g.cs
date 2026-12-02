
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 新模型默认可见性。
    /// </summary>
    public sealed partial class ModelNewModelDefaultVisibility
    {
        /// <summary>
        /// 新发布目标是否默认可见；组织从未设置时为 `true`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defaultVisible")]
        public bool? DefaultVisible { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelNewModelDefaultVisibility" /> class.
        /// </summary>
        /// <param name="defaultVisible">
        /// 新发布目标是否默认可见；组织从未设置时为 `true`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelNewModelDefaultVisibility(
            bool? defaultVisible)
        {
            this.DefaultVisible = defaultVisible;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelNewModelDefaultVisibility" /> class.
        /// </summary>
        public ModelNewModelDefaultVisibility()
        {
        }

    }
}