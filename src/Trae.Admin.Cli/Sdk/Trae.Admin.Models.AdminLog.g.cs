
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 管理员操作日志。
    /// </summary>
    public sealed partial class AdminLog
    {
        /// <summary>
        /// 日志 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("log_id")]
        public string? LogId { get; set; }

        /// <summary>
        /// 操作者的信息。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operator")]
        public global::Trae.Admin.AdminLogOperator? Operator { get; set; }

        /// <summary>
        /// 操作类型 ID，取值见「获取管理员操作日志」接口描述中的操作类型参考表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operation_type")]
        public int? OperationType { get; set; }

        /// <summary>
        /// 操作类型的名称（如 `add_member`）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operation_name")]
        public string? OperationName { get; set; }

        /// <summary>
        /// 操作详情。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("content")]
        public string? Content { get; set; }

        /// <summary>
        /// 操作时间，Unix 秒级时间戳。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("operation_time")]
        public long? OperationTime { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminLog" /> class.
        /// </summary>
        /// <param name="logId">
        /// 日志 ID。
        /// </param>
        /// <param name="operator">
        /// 操作者的信息。
        /// </param>
        /// <param name="operationType">
        /// 操作类型 ID，取值见「获取管理员操作日志」接口描述中的操作类型参考表。
        /// </param>
        /// <param name="operationName">
        /// 操作类型的名称（如 `add_member`）。
        /// </param>
        /// <param name="content">
        /// 操作详情。
        /// </param>
        /// <param name="operationTime">
        /// 操作时间，Unix 秒级时间戳。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AdminLog(
            string? logId,
            global::Trae.Admin.AdminLogOperator? @operator,
            int? operationType,
            string? operationName,
            string? content,
            long? operationTime)
        {
            this.LogId = logId;
            this.Operator = @operator;
            this.OperationType = operationType;
            this.OperationName = operationName;
            this.Content = content;
            this.OperationTime = operationTime;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminLog" /> class.
        /// </summary>
        public AdminLog()
        {
        }

    }
}