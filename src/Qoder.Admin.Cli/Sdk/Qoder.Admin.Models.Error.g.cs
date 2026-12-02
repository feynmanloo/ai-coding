
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 错误响应体。
    /// </summary>
    public sealed partial class Error
    {
        /// <summary>
        /// 请求追踪 ID，排错时请提供给支持方。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requestId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RequestId { get; set; }

        /// <summary>
        /// 稳定错误码，供程序分支处理，例如 BadRequest、Unauthorized、Forbidden、NotFound、AlreadyExists、InternalError。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Code { get; set; }

        /// <summary>
        /// 人类可读说明。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// 附加信息；无内容时可省略。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("details")]
        public global::System.Collections.Generic.IList<string>? Details { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Error" /> class.
        /// </summary>
        /// <param name="requestId">
        /// 请求追踪 ID，排错时请提供给支持方。
        /// </param>
        /// <param name="code">
        /// 稳定错误码，供程序分支处理，例如 BadRequest、Unauthorized、Forbidden、NotFound、AlreadyExists、InternalError。
        /// </param>
        /// <param name="message">
        /// 人类可读说明。
        /// </param>
        /// <param name="details">
        /// 附加信息；无内容时可省略。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Error(
            string requestId,
            string code,
            string message,
            global::System.Collections.Generic.IList<string>? details)
        {
            this.RequestId = requestId ?? throw new global::System.ArgumentNullException(nameof(requestId));
            this.Code = code ?? throw new global::System.ArgumentNullException(nameof(code));
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Details = details;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Error" /> class.
        /// </summary>
        public Error()
        {
        }

    }
}