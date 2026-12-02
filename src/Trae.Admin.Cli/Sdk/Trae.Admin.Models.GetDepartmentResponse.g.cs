
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetDepartmentResponse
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
        /// 请求的唯一标识。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        /// <summary>
        /// 单个部门的详细信息（`getDepartment` 返回）。`sort_order`、`ctime`、`mtime`、`version` 仅出现在原文响应示例中，参数表未说明。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public global::Trae.Admin.DepartmentDetail? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentResponse" /> class.
        /// </summary>
        /// <param name="code">
        /// 业务状态码，0 表示成功。
        /// </param>
        /// <param name="message">
        /// 请求结果的描述信息。
        /// </param>
        /// <param name="requestId">
        /// 请求的唯一标识。
        /// </param>
        /// <param name="data">
        /// 单个部门的详细信息（`getDepartment` 返回）。`sort_order`、`ctime`、`mtime`、`version` 仅出现在原文响应示例中，参数表未说明。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetDepartmentResponse(
            int? code,
            string? message,
            string? requestId,
            global::Trae.Admin.DepartmentDetail? data)
        {
            this.Code = code;
            this.Message = message;
            this.RequestId = requestId;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetDepartmentResponse" /> class.
        /// </summary>
        public GetDepartmentResponse()
        {
        }

    }
}