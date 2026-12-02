
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SetBuiltinModelVisibilityRequest
    {
        /// <summary>
        /// 可见范围：all=全员可见，specified=指定白名单<br/>
        /// Example: specified
        /// </summary>
        /// <example>specified</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.SetBuiltinModelVisibilityRequestScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.SetBuiltinModelVisibilityRequestScope Scope { get; set; }

        /// <summary>
        /// 可见用户 UUID 列表（Scope=specified 时建议提供；单次最多 1000 条）
        /// </summary>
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
        /// 可见部门 ID 列表（Scope=specified 时建议提供；单次最多 1000 条）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupIds")]
        public global::System.Collections.Generic.IList<string>? GroupIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SetBuiltinModelVisibilityRequest" /> class.
        /// </summary>
        /// <param name="scope">
        /// 可见范围：all=全员可见，specified=指定白名单<br/>
        /// Example: specified
        /// </param>
        /// <param name="userIds">
        /// 可见用户 UUID 列表（Scope=specified 时建议提供；单次最多 1000 条）
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="groupIds">
        /// 可见部门 ID 列表（Scope=specified 时建议提供；单次最多 1000 条）
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SetBuiltinModelVisibilityRequest(
            global::WorkBuddy.Admin.SetBuiltinModelVisibilityRequestScope scope,
            global::System.Collections.Generic.IList<string>? userIds,
            global::System.Collections.Generic.IList<string>? oneidAliasIds,
            global::System.Collections.Generic.IList<string>? groupIds)
        {
            this.Scope = scope;
            this.UserIds = userIds;
            this.OneidAliasIds = oneidAliasIds;
            this.GroupIds = groupIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SetBuiltinModelVisibilityRequest" /> class.
        /// </summary>
        public SetBuiltinModelVisibilityRequest()
        {
        }

    }
}