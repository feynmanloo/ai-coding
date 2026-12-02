
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 未传字段保持不变。
    /// </summary>
    public sealed partial class UpdateGroupRequest
    {
        /// <summary>
        /// 新群组名称；去除首尾空格后不能为空。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// 新描述；空字符串表示清空。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateGroupRequest" /> class.
        /// </summary>
        /// <param name="displayName">
        /// 新群组名称；去除首尾空格后不能为空。
        /// </param>
        /// <param name="description">
        /// 新描述；空字符串表示清空。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateGroupRequest(
            string? displayName,
            string? description)
        {
            this.DisplayName = displayName;
            this.Description = description;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateGroupRequest" /> class.
        /// </summary>
        public UpdateGroupRequest()
        {
        }

    }
}