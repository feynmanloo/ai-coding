
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 获取部门的 AI 使用数据的响应。
    /// </summary>
    public sealed partial class GetDepartmentAiMetricsResponse
    {
        /// <summary>
        /// 业务状态码，0 表示成功。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public int? Code { get; set; }

        /// <summary>
        /// 请求结果的描述信息。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// 请求的唯一标识，用于问题排查与日志追踪。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::Trae.Admin.GetDepartmentAiMetricsData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentAiMetricsResponse" /> class.
        /// </summary>
        /// <param name="code">
        /// 业务状态码，0 表示成功。
        /// </param>
        /// <param name="message">
        /// 请求结果的描述信息。
        /// </param>
        /// <param name="requestId">
        /// 请求的唯一标识，用于问题排查与日志追踪。
        /// </param>
        /// <param name="data"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDepartmentAiMetricsResponse(
            int? code,
            string? message,
            string? requestId,
            global::Trae.Admin.GetDepartmentAiMetricsData? data)
        {
            this.Code = code;
            this.Message = message;
            this.RequestId = requestId;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentAiMetricsResponse" /> class.
        /// </summary>
        public GetDepartmentAiMetricsResponse()
        {
        }

    }
}