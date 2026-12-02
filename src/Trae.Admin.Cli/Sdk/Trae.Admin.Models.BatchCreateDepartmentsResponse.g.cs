
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchCreateDepartmentsResponse
    {
        /// <summary>
        /// 业务状态码。0 仅表示请求处理完成，不代表所有部门均创建成功。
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
        /// 逐项结果。顶层 `code=0` 不代表所有项均成功，需检查 `failed_items`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::Trae.Admin.BatchCreateDepartmentsData? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchCreateDepartmentsResponse" /> class.
        /// </summary>
        /// <param name="code">
        /// 业务状态码。0 仅表示请求处理完成，不代表所有部门均创建成功。
        /// </param>
        /// <param name="message">
        /// 请求结果的描述信息。
        /// </param>
        /// <param name="requestId">
        /// 请求的唯一标识。
        /// </param>
        /// <param name="data">
        /// 逐项结果。顶层 `code=0` 不代表所有项均成功，需检查 `failed_items`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchCreateDepartmentsResponse(
            int? code,
            string? message,
            string? requestId,
            global::Trae.Admin.BatchCreateDepartmentsData? data)
        {
            this.Code = code;
            this.Message = message;
            this.RequestId = requestId;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchCreateDepartmentsResponse" /> class.
        /// </summary>
        public BatchCreateDepartmentsResponse()
        {
        }

    }
}