
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SetUserUsageQuotaResponse
    {
        /// <summary>
        /// 业务状态码。0 为全部成功；60110 为部分成功。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public int? Code { get; set; }

        /// <summary>
        /// 请求结果的描述信息。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// 请求的唯一标识。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        /// <summary>
        /// 全部成员更新成功时为 null；仅部分成员更新成功（`code` 60110）时返回以下字段。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::Trae.Admin.SetUserUsageQuotaData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SetUserUsageQuotaResponse" /> class.
        /// </summary>
        /// <param name="code">
        /// 业务状态码。0 为全部成功；60110 为部分成功。
        /// </param>
        /// <param name="message">
        /// 请求结果的描述信息。
        /// </param>
        /// <param name="requestId">
        /// 请求的唯一标识。
        /// </param>
        /// <param name="data">
        /// 全部成员更新成功时为 null；仅部分成员更新成功（`code` 60110）时返回以下字段。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SetUserUsageQuotaResponse(
            int? code,
            string? message,
            string? requestId,
            global::Trae.Admin.SetUserUsageQuotaData? data)
        {
            this.Code = code;
            this.Message = message;
            this.RequestId = requestId;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SetUserUsageQuotaResponse" /> class.
        /// </summary>
        public SetUserUsageQuotaResponse()
        {
        }

    }
}