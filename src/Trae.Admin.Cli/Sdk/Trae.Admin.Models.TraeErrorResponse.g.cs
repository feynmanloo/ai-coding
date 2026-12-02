
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 错误响应信封，`data` 为 null。
    /// </summary>
    public sealed partial class TraeErrorResponse
    {
        /// <summary>
        /// 业务错误码。常见：1001 鉴权失败或 App Key 不存在；1002 访问令牌无效或已过期；2001 服务端内部错误；2003 数据服务异常；<br/>
        /// 4001 请求参数无效；30017 权限不足或套餐不支持；30047 企业不存在有效权益；64290 请求频率超限。完整列表见 docs/trae/raw/error-codes.md。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Code { get; set; }

        /// <summary>
        /// 错误描述。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// 请求唯一标识，用于问题排查。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        /// <summary>
        /// 错误时为 null。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        public object? Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TraeErrorResponse" /> class.
        /// </summary>
        /// <param name="code">
        /// 业务错误码。常见：1001 鉴权失败或 App Key 不存在；1002 访问令牌无效或已过期；2001 服务端内部错误；2003 数据服务异常；<br/>
        /// 4001 请求参数无效；30017 权限不足或套餐不支持；30047 企业不存在有效权益；64290 请求频率超限。完整列表见 docs/trae/raw/error-codes.md。
        /// </param>
        /// <param name="message">
        /// 错误描述。
        /// </param>
        /// <param name="requestId">
        /// 请求唯一标识，用于问题排查。
        /// </param>
        /// <param name="data">
        /// 错误时为 null。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TraeErrorResponse(
            int code,
            string message,
            string? requestId,
            object? data)
        {
            this.Code = code;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.RequestId = requestId;
            this.Data = data;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TraeErrorResponse" /> class.
        /// </summary>
        public TraeErrorResponse()
        {
        }

    }
}