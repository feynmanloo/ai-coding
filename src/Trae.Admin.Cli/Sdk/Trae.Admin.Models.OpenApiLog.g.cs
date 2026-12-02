
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// OpenAPI 调用日志。
    /// </summary>
    public sealed partial class OpenApiLog
    {
        /// <summary>
        /// 日志 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("log_id")]
        public string? LogId { get; set; }

        /// <summary>
        /// 脱敏后的应用 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("app_id")]
        public string? AppId { get; set; }

        /// <summary>
        /// 请求路径。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_path")]
        public string? ApiPath { get; set; }

        /// <summary>
        /// HTTP 方法。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("http_method")]
        public string? HttpMethod { get; set; }

        /// <summary>
        /// 来源 IP。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_ip")]
        public string? SourceIp { get; set; }

        /// <summary>
        /// HTTP 响应状态码。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status_code")]
        public int? StatusCode { get; set; }

        /// <summary>
        /// 调用时间，Unix 秒级时间戳。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operation_time")]
        public long? OperationTime { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenApiLog" /> class.
        /// </summary>
        /// <param name="logId">
        /// 日志 ID。
        /// </param>
        /// <param name="appId">
        /// 脱敏后的应用 ID。
        /// </param>
        /// <param name="apiPath">
        /// 请求路径。
        /// </param>
        /// <param name="httpMethod">
        /// HTTP 方法。
        /// </param>
        /// <param name="sourceIp">
        /// 来源 IP。
        /// </param>
        /// <param name="statusCode">
        /// HTTP 响应状态码。
        /// </param>
        /// <param name="operationTime">
        /// 调用时间，Unix 秒级时间戳。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public OpenApiLog(
            string? logId,
            string? appId,
            string? apiPath,
            string? httpMethod,
            string? sourceIp,
            int? statusCode,
            long? operationTime)
        {
            this.LogId = logId;
            this.AppId = appId;
            this.ApiPath = apiPath;
            this.HttpMethod = httpMethod;
            this.SourceIp = sourceIp;
            this.StatusCode = statusCode;
            this.OperationTime = operationTime;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenApiLog" /> class.
        /// </summary>
        public OpenApiLog()
        {
        }

    }
}