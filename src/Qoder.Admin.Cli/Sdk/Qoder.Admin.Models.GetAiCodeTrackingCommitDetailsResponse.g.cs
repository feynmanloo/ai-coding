
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 提交 AI 归因详情响应。
    /// </summary>
    public sealed partial class GetAiCodeTrackingCommitDetailsResponse
    {
        /// <summary>
        /// 请求是否成功。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("success")]
        public bool? Success { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::Qoder.Admin.AiCodeCommitDetailList? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAiCodeTrackingCommitDetailsResponse" /> class.
        /// </summary>
        /// <param name="success">
        /// 请求是否成功。
        /// </param>
        /// <param name="data"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAiCodeTrackingCommitDetailsResponse(
            bool? success,
            global::Qoder.Admin.AiCodeCommitDetailList? data)
        {
            this.Success = success;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAiCodeTrackingCommitDetailsResponse" /> class.
        /// </summary>
        public GetAiCodeTrackingCommitDetailsResponse()
        {
        }

    }
}