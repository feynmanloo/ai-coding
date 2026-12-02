
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 单个目标的模型策略（请求项与响应项共用）。`level` 与 `modelKey` 二选一。
    /// </summary>
    public sealed partial class ModelPolicyUpdate
    {
        /// <summary>
        /// 场景类型。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scenarioType")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.ModelScenarioTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qoder.Admin.ModelScenarioType ScenarioType { get; set; }

        /// <summary>
        /// 档位标识；与 `modelKey` 二选一。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("level")]
        public string? Level { get; set; }

        /// <summary>
        /// 新模型标识；与 `level` 二选一。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelKey")]
        public string? ModelKey { get; set; }

        /// <summary>
        /// 可见范围：<br/>
        /// - `all`：全组织可见，`groupIds` 必须为空；<br/>
        /// - `group`：仅名单内群组成员可见，`groupIds` 至少 1 项；<br/>
        /// - `exclude_group`：名单内群组成员不可见、其他成员可见，`groupIds` 至少 1 项；<br/>
        /// - `none`：全组织不可见，`groupIds` 必须为空。<br/>
        /// 用户属于名单中任一群组即视为命中名单。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.ModelVisibilityScopeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qoder.Admin.ModelVisibilityScope Scope { get; set; }

        /// <summary>
        /// 群组 ID 列表。`group`、`exclude_group` 时至少 1 项；`all`、`none` 时省略或传 `[]`。会丢弃空字符串并去重；响应中为去重后的列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupIds")]
        public global::System.Collections.Generic.IList<string>? GroupIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelPolicyUpdate" /> class.
        /// </summary>
        /// <param name="scenarioType">
        /// 场景类型。
        /// </param>
        /// <param name="scope">
        /// 可见范围：<br/>
        /// - `all`：全组织可见，`groupIds` 必须为空；<br/>
        /// - `group`：仅名单内群组成员可见，`groupIds` 至少 1 项；<br/>
        /// - `exclude_group`：名单内群组成员不可见、其他成员可见，`groupIds` 至少 1 项；<br/>
        /// - `none`：全组织不可见，`groupIds` 必须为空。<br/>
        /// 用户属于名单中任一群组即视为命中名单。
        /// </param>
        /// <param name="level">
        /// 档位标识；与 `modelKey` 二选一。
        /// </param>
        /// <param name="modelKey">
        /// 新模型标识；与 `level` 二选一。
        /// </param>
        /// <param name="groupIds">
        /// 群组 ID 列表。`group`、`exclude_group` 时至少 1 项；`all`、`none` 时省略或传 `[]`。会丢弃空字符串并去重；响应中为去重后的列表。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelPolicyUpdate(
            global::Qoder.Admin.ModelScenarioType scenarioType,
            global::Qoder.Admin.ModelVisibilityScope scope,
            string? level,
            string? modelKey,
            global::System.Collections.Generic.IList<string>? groupIds)
        {
            this.ScenarioType = scenarioType;
            this.Level = level;
            this.ModelKey = modelKey;
            this.Scope = scope;
            this.GroupIds = groupIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelPolicyUpdate" /> class.
        /// </summary>
        public ModelPolicyUpdate()
        {
        }

    }
}