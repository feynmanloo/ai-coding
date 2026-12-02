
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateGroupRequest
    {
        /// <summary>
        /// 群组名称；会去除首尾空格，且不能为空。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        /// 群组描述。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// 创建群组时同时加入的用户 UUID（用户 ID，非组织成员 ID），单次最多 100 项；重复 ID 自动去重。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateGroupRequest" /> class.
        /// </summary>
        /// <param name="displayName">
        /// 群组名称；会去除首尾空格，且不能为空。
        /// </param>
        /// <param name="description">
        /// 群组描述。
        /// </param>
        /// <param name="userIds">
        /// 创建群组时同时加入的用户 UUID（用户 ID，非组织成员 ID），单次最多 100 项；重复 ID 自动去重。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateGroupRequest(
            string displayName,
            string? description,
            global::System.Collections.Generic.IList<string>? userIds)
        {
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.Description = description;
            this.UserIds = userIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateGroupRequest" /> class.
        /// </summary>
        public CreateGroupRequest()
        {
        }

    }
}