
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// IDE 内 AI 代码编辑事件（尚未 git commit）。
    /// </summary>
    public sealed partial class AiCodeTrackingChange
    {
        /// <summary>
        /// 变更事件唯一标识。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("changeId")]
        public string? ChangeId { get; set; }

        /// <summary>
        /// 用户 UUID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 用户邮箱（可能为空）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userEmail")]
        public string? UserEmail { get; set; }

        /// <summary>
        /// AI 使用场景（大写）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.AiCodeSourceJsonConverter))]
        public global::Qoder.Admin.AiCodeSource? Source { get; set; }

        /// <summary>
        /// 模型级别：`lite`、`efficient`、`auto`（可能为空）。`lite` 仅用于表示历史用量，不代表当前可选模型档位。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public string? Model { get; set; }

        /// <summary>
        /// 总新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalLinesAdded")]
        public long? TotalLinesAdded { get; set; }

        /// <summary>
        /// 总删除行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalLinesDeleted")]
        public long? TotalLinesDeleted { get; set; }

        /// <summary>
        /// 文件级别变更明细（可能为空）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeTrackingChangeFile>? Metadata { get; set; }

        /// <summary>
        /// 事件时间（ISO 8601）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeTrackingChange" /> class.
        /// </summary>
        /// <param name="changeId">
        /// 变更事件唯一标识。
        /// </param>
        /// <param name="userId">
        /// 用户 UUID。
        /// </param>
        /// <param name="userEmail">
        /// 用户邮箱（可能为空）。
        /// </param>
        /// <param name="source">
        /// AI 使用场景（大写）。
        /// </param>
        /// <param name="model">
        /// 模型级别：`lite`、`efficient`、`auto`（可能为空）。`lite` 仅用于表示历史用量，不代表当前可选模型档位。
        /// </param>
        /// <param name="totalLinesAdded">
        /// 总新增行数。
        /// </param>
        /// <param name="totalLinesDeleted">
        /// 总删除行数。
        /// </param>
        /// <param name="metadata">
        /// 文件级别变更明细（可能为空）。
        /// </param>
        /// <param name="createdAt">
        /// 事件时间（ISO 8601）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeTrackingChange(
            string? changeId,
            string? userId,
            string? userEmail,
            global::Qoder.Admin.AiCodeSource? source,
            string? model,
            long? totalLinesAdded,
            long? totalLinesDeleted,
            global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeTrackingChangeFile>? metadata,
            global::System.DateTime? createdAt)
        {
            this.ChangeId = changeId;
            this.UserId = userId;
            this.UserEmail = userEmail;
            this.Source = source;
            this.Model = model;
            this.TotalLinesAdded = totalLinesAdded;
            this.TotalLinesDeleted = totalLinesDeleted;
            this.Metadata = metadata;
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeTrackingChange" /> class.
        /// </summary>
        public AiCodeTrackingChange()
        {
        }

    }
}