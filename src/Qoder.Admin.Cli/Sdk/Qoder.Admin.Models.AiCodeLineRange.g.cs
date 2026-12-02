
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 行范围。
    /// </summary>
    public sealed partial class AiCodeLineRange
    {
        /// <summary>
        /// 起始行号。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start")]
        public int? Start { get; set; }

        /// <summary>
        /// 结束行号。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end")]
        public int? End { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeLineRange" /> class.
        /// </summary>
        /// <param name="start">
        /// 起始行号。
        /// </param>
        /// <param name="end">
        /// 结束行号。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeLineRange(
            int? start,
            int? end)
        {
            this.Start = start;
            this.End = end;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeLineRange" /> class.
        /// </summary>
        public AiCodeLineRange()
        {
        }

    }
}