
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateNewModelDefaultVisibilityRequest
    {
        /// <summary>
        /// 新发布目标是否默认可见。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("defaultVisible")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool DefaultVisible { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateNewModelDefaultVisibilityRequest" /> class.
        /// </summary>
        /// <param name="defaultVisible">
        /// 新发布目标是否默认可见。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateNewModelDefaultVisibilityRequest(
            bool defaultVisible)
        {
            this.DefaultVisible = defaultVisible;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateNewModelDefaultVisibilityRequest" /> class.
        /// </summary>
        public UpdateNewModelDefaultVisibilityRequest()
        {
        }

    }
}