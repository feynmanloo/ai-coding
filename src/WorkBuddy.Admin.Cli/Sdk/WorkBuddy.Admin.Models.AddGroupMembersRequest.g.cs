
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AddGroupMembersRequest
    {
        /// <summary>
        /// Example: [8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c, 7b2e0d1a-8b4c-3d09-8e6a-0d0e1c2b3a4d]
        /// </summary>
        /// <example>[8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c, 7b2e0d1a-8b4c-3d09-8e6a-0d0e1c2b3a4d]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </summary>
        /// <example>[2e9ab64edad74b8caa31fa5272d7ab67]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidAliasIds")]
        public global::System.Collections.Generic.IList<string>? OneidAliasIds { get; set; }

        /// <summary>
        /// Example: [org-001, org-002]
        /// </summary>
        /// <example>[org-001, org-002]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("orgNodeIds")]
        public global::System.Collections.Generic.IList<string>? OrgNodeIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AddGroupMembersRequest" /> class.
        /// </summary>
        /// <param name="userIds">
        /// Example: [8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c, 7b2e0d1a-8b4c-3d09-8e6a-0d0e1c2b3a4d]
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="orgNodeIds">
        /// Example: [org-001, org-002]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AddGroupMembersRequest(
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? oneidAliasIds,
            global::System.Collections.Generic.IList<string>? orgNodeIds)
        {
            this.UserIds = userIds;
            this.OneidAliasIds = oneidAliasIds;
            this.OrgNodeIds = orgNodeIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AddGroupMembersRequest" /> class.
        /// </summary>
        public AddGroupMembersRequest()
        {
        }

    }
}