
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// `user_ids` 与 `emails` 至少传入一个；去重后两数组元素总数不超过 100。时间跨度最长 180 天。
    /// </summary>
    public sealed partial class GetUserModelUsageRequest
    {
        /// <summary>
        /// 查询开始时间，Unix 秒时间戳。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_time")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long StartTime { get; set; }

        /// <summary>
        /// 查询结束时间，Unix 秒时间戳。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_time")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long EndTime { get; set; }

        /// <summary>
        /// 条件必填。目标成员的 ID 列表，与 `emails` 至少传一个。文档类型为"string[] 或 int[]"，此处按字符串建模。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_ids")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 条件必填。目标成员的邮箱列表，与 `user_ids` 至少传一个。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("emails")]
        public global::System.Collections.Generic.IList<string>? Emails { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUserModelUsageRequest" /> class.
        /// </summary>
        /// <param name="startTime">
        /// 查询开始时间，Unix 秒时间戳。
        /// </param>
        /// <param name="endTime">
        /// 查询结束时间，Unix 秒时间戳。
        /// </param>
        /// <param name="userIds">
        /// 条件必填。目标成员的 ID 列表，与 `emails` 至少传一个。文档类型为"string[] 或 int[]"，此处按字符串建模。
        /// </param>
        /// <param name="emails">
        /// 条件必填。目标成员的邮箱列表，与 `user_ids` 至少传一个。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetUserModelUsageRequest(
            long startTime,
            long endTime,
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? emails)
        {
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.UserIds = userIds;
            this.Emails = emails;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetUserModelUsageRequest" /> class.
        /// </summary>
        public GetUserModelUsageRequest()
        {
        }

    }
}