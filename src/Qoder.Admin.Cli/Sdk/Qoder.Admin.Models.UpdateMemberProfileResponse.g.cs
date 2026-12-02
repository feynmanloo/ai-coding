
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateMemberProfileResponse
    {
        /// <summary>
        /// 本次修改的组织成员 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberId")]
        public string? MemberId { get; set; }

        /// <summary>
        /// 该成员关联的用户 ID。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 修改后的显示名称，已去除首尾空白。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMemberProfileResponse" /> class.
        /// </summary>
        /// <param name="memberId">
        /// 本次修改的组织成员 ID。
        /// </param>
        /// <param name="userId">
        /// 该成员关联的用户 ID。
        /// </param>
        /// <param name="name">
        /// 修改后的显示名称，已去除首尾空白。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateMemberProfileResponse(
            string? memberId,
            string? userId,
            string? name)
        {
            this.MemberId = memberId;
            this.UserId = userId;
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMemberProfileResponse" /> class.
        /// </summary>
        public UpdateMemberProfileResponse()
        {
        }

    }
}