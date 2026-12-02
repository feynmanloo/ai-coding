
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 档位或新模型的可见范围策略条目（不含 `scenarioType`，场景以所在的 ModelScenario 为准）。
    /// </summary>
    public sealed partial class ModelPolicy
    {
        /// <summary>
        /// 档位标识；仅出现在 `levels` 条目中。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("level")]
        public string? Level { get; set; }

        /// <summary>
        /// 新模型标识；仅出现在 `newModels` 条目中。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelKey")]
        public string? ModelKey { get; set; }

        /// <summary>
        /// 展示名，仅用于展示；可能与客户端模型列表中的名称不同。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("displayName")]
        public string? DisplayName { get; set; }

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
        public global::Qoder.Admin.ModelVisibilityScope? Scope { get; set; }

        /// <summary>
        /// 名单群组 ID，顺序不保证；`all`、`none` 时为 `[]`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupIds")]
        public global::System.Collections.Generic.IList<string>? GroupIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelPolicy" /> class.
        /// </summary>
        /// <param name="level">
        /// 档位标识；仅出现在 `levels` 条目中。
        /// </param>
        /// <param name="modelKey">
        /// 新模型标识；仅出现在 `newModels` 条目中。
        /// </param>
        /// <param name="displayName">
        /// 展示名，仅用于展示；可能与客户端模型列表中的名称不同。
        /// </param>
        /// <param name="scope">
        /// 可见范围：<br/>
        /// - `all`：全组织可见，`groupIds` 必须为空；<br/>
        /// - `group`：仅名单内群组成员可见，`groupIds` 至少 1 项；<br/>
        /// - `exclude_group`：名单内群组成员不可见、其他成员可见，`groupIds` 至少 1 项；<br/>
        /// - `none`：全组织不可见，`groupIds` 必须为空。<br/>
        /// 用户属于名单中任一群组即视为命中名单。
        /// </param>
        /// <param name="groupIds">
        /// 名单群组 ID，顺序不保证；`all`、`none` 时为 `[]`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelPolicy(
            string? level,
            string? modelKey,
            string? displayName,
            global::Qoder.Admin.ModelVisibilityScope? scope,
            global::System.Collections.Generic.IList<string>? groupIds)
        {
            this.Level = level;
            this.ModelKey = modelKey;
            this.DisplayName = displayName;
            this.Scope = scope;
            this.GroupIds = groupIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelPolicy" /> class.
        /// </summary>
        public ModelPolicy()
        {
        }

    }
}