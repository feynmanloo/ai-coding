
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// Change 明细列表响应。
    /// </summary>
    public sealed partial class ListAiCodeTrackingChangesResponse
    {
        /// <summary>
        /// `true` 表示请求成功。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("success")]
        public bool? Success { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::Qoder.Admin.AiCodeTrackingChangeList? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAiCodeTrackingChangesResponse" /> class.
        /// </summary>
        /// <param name="success">
        /// `true` 表示请求成功。
        /// </param>
        /// <param name="data"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListAiCodeTrackingChangesResponse(
            bool? success,
            global::Qoder.Admin.AiCodeTrackingChangeList? data)
        {
            this.Success = success;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListAiCodeTrackingChangesResponse" /> class.
        /// </summary>
        public ListAiCodeTrackingChangesResponse()
        {
        }

    }
}