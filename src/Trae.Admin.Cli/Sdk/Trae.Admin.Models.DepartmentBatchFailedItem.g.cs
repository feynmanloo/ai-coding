
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 批量操作中失败的单项。
    /// </summary>
    public sealed partial class DepartmentBatchFailedItem
    {
        /// <summary>
        /// 该项在请求数组中的下标，从 0 开始。<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("index")]
        public int? Index { get; set; }

        /// <summary>
        /// 该项的错误码（如 30101 名称重复）。<br/>
        /// Example: 30101
        /// </summary>
        /// <example>30101</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        public int? Code { get; set; }

        /// <summary>
        /// 失败原因。<br/>
        /// Example: department name duplicate
        /// </summary>
        /// <example>department name duplicate</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DepartmentBatchFailedItem" /> class.
        /// </summary>
        /// <param name="index">
        /// 该项在请求数组中的下标，从 0 开始。<br/>
        /// Example: 1
        /// </param>
        /// <param name="code">
        /// 该项的错误码（如 30101 名称重复）。<br/>
        /// Example: 30101
        /// </param>
        /// <param name="message">
        /// 失败原因。<br/>
        /// Example: department name duplicate
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DepartmentBatchFailedItem(
            int? index,
            int? code,
            string? message)
        {
            this.Index = index;
            this.Code = code;
            this.Message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DepartmentBatchFailedItem" /> class.
        /// </summary>
        public DepartmentBatchFailedItem()
        {
        }

    }
}