
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 提交级 AI 代码统计（含「产品 x 场景」交叉拆解）。
    /// </summary>
    public sealed partial class AiCodeTrackingCommit
    {
        /// <summary>
        /// Git commit SHA。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commitHash")]
        public string? CommitHash { get; set; }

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
        /// 仓库名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repoName")]
        public string? RepoName { get; set; }

        /// <summary>
        /// 分支名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("branchName")]
        public string? BranchName { get; set; }

        /// <summary>
        /// 是否为主分支。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isPrimaryBranch")]
        public bool? IsPrimaryBranch { get; set; }

        /// <summary>
        /// Commit 的产生方式：`amend`、`squash`、`fixup`、`pick`、`normal`、`cherry-pick` 或 `""`（空字符串）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rebaseType")]
        public string? RebaseType { get; set; }

        /// <summary>
        /// 被本次提交替换的原始 commit hash 列表，用于调用方关联去重；原始 commit 不可追溯时不返回该字段。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("originalCommitIds")]
        public global::System.Collections.Generic.IList<string>? OriginalCommitIds { get; set; }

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
        /// IDE Tab 补全新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ideNextLinesAdded")]
        public long? IdeNextLinesAdded { get; set; }

        /// <summary>
        /// IDE Tab 补全删除行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ideNextLinesDeleted")]
        public long? IdeNextLinesDeleted { get; set; }

        /// <summary>
        /// JetBrains 插件 Tab 补全新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pluginNextLinesAdded")]
        public long? PluginNextLinesAdded { get; set; }

        /// <summary>
        /// JetBrains 插件 Tab 补全删除行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pluginNextLinesDeleted")]
        public long? PluginNextLinesDeleted { get; set; }

        /// <summary>
        /// IDE Agent 新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ideAgentLinesAdded")]
        public long? IdeAgentLinesAdded { get; set; }

        /// <summary>
        /// IDE Agent 删除行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ideAgentLinesDeleted")]
        public long? IdeAgentLinesDeleted { get; set; }

        /// <summary>
        /// JetBrains 插件 Agent 新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pluginAgentLinesAdded")]
        public long? PluginAgentLinesAdded { get; set; }

        /// <summary>
        /// JetBrains 插件 Agent 删除行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pluginAgentLinesDeleted")]
        public long? PluginAgentLinesDeleted { get; set; }

        /// <summary>
        /// CLI Agent 新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cliAgentLinesAdded")]
        public long? CliAgentLinesAdded { get; set; }

        /// <summary>
        /// CLI Agent 删除行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cliAgentLinesDeleted")]
        public long? CliAgentLinesDeleted { get; set; }

        /// <summary>
        /// IDE Quest 新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ideQuestLinesAdded")]
        public long? IdeQuestLinesAdded { get; set; }

        /// <summary>
        /// IDE Quest 删除行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ideQuestLinesDeleted")]
        public long? IdeQuestLinesDeleted { get; set; }

        /// <summary>
        /// IDE Inline Chat 新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ideInlineChatLinesAdded")]
        public long? IdeInlineChatLinesAdded { get; set; }

        /// <summary>
        /// IDE Inline Chat 删除行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ideInlineChatLinesDeleted")]
        public long? IdeInlineChatLinesDeleted { get; set; }

        /// <summary>
        /// JetBrains Inline Chat 新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jbInlineChatLinesAdded")]
        public long? JbInlineChatLinesAdded { get; set; }

        /// <summary>
        /// JetBrains Inline Chat 删除行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jbInlineChatLinesDeleted")]
        public long? JbInlineChatLinesDeleted { get; set; }

        /// <summary>
        /// 非 AI 新增行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nonAiLinesAdded")]
        public long? NonAiLinesAdded { get; set; }

        /// <summary>
        /// 非 AI 删除行数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nonAiLinesDeleted")]
        public long? NonAiLinesDeleted { get; set; }

        /// <summary>
        /// 提交信息（可能为空）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        public string? Message { get; set; }

        /// <summary>
        /// 提交时间（ISO 8601）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("commitTs")]
        public global::System.DateTime? CommitTs { get; set; }

        /// <summary>
        /// 记录创建时间（ISO 8601）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        public global::System.DateTime? CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeTrackingCommit" /> class.
        /// </summary>
        /// <param name="commitHash">
        /// Git commit SHA。
        /// </param>
        /// <param name="userId">
        /// 用户 UUID。
        /// </param>
        /// <param name="userEmail">
        /// 用户邮箱（可能为空）。
        /// </param>
        /// <param name="repoName">
        /// 仓库名称。
        /// </param>
        /// <param name="branchName">
        /// 分支名称。
        /// </param>
        /// <param name="isPrimaryBranch">
        /// 是否为主分支。
        /// </param>
        /// <param name="rebaseType">
        /// Commit 的产生方式：`amend`、`squash`、`fixup`、`pick`、`normal`、`cherry-pick` 或 `""`（空字符串）。
        /// </param>
        /// <param name="originalCommitIds">
        /// 被本次提交替换的原始 commit hash 列表，用于调用方关联去重；原始 commit 不可追溯时不返回该字段。
        /// </param>
        /// <param name="totalLinesAdded">
        /// 总新增行数。
        /// </param>
        /// <param name="totalLinesDeleted">
        /// 总删除行数。
        /// </param>
        /// <param name="ideNextLinesAdded">
        /// IDE Tab 补全新增行数。
        /// </param>
        /// <param name="ideNextLinesDeleted">
        /// IDE Tab 补全删除行数。
        /// </param>
        /// <param name="pluginNextLinesAdded">
        /// JetBrains 插件 Tab 补全新增行数。
        /// </param>
        /// <param name="pluginNextLinesDeleted">
        /// JetBrains 插件 Tab 补全删除行数。
        /// </param>
        /// <param name="ideAgentLinesAdded">
        /// IDE Agent 新增行数。
        /// </param>
        /// <param name="ideAgentLinesDeleted">
        /// IDE Agent 删除行数。
        /// </param>
        /// <param name="pluginAgentLinesAdded">
        /// JetBrains 插件 Agent 新增行数。
        /// </param>
        /// <param name="pluginAgentLinesDeleted">
        /// JetBrains 插件 Agent 删除行数。
        /// </param>
        /// <param name="cliAgentLinesAdded">
        /// CLI Agent 新增行数。
        /// </param>
        /// <param name="cliAgentLinesDeleted">
        /// CLI Agent 删除行数。
        /// </param>
        /// <param name="ideQuestLinesAdded">
        /// IDE Quest 新增行数。
        /// </param>
        /// <param name="ideQuestLinesDeleted">
        /// IDE Quest 删除行数。
        /// </param>
        /// <param name="ideInlineChatLinesAdded">
        /// IDE Inline Chat 新增行数。
        /// </param>
        /// <param name="ideInlineChatLinesDeleted">
        /// IDE Inline Chat 删除行数。
        /// </param>
        /// <param name="jbInlineChatLinesAdded">
        /// JetBrains Inline Chat 新增行数。
        /// </param>
        /// <param name="jbInlineChatLinesDeleted">
        /// JetBrains Inline Chat 删除行数。
        /// </param>
        /// <param name="nonAiLinesAdded">
        /// 非 AI 新增行数。
        /// </param>
        /// <param name="nonAiLinesDeleted">
        /// 非 AI 删除行数。
        /// </param>
        /// <param name="message">
        /// 提交信息（可能为空）。
        /// </param>
        /// <param name="commitTs">
        /// 提交时间（ISO 8601）。
        /// </param>
        /// <param name="createdAt">
        /// 记录创建时间（ISO 8601）。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AiCodeTrackingCommit(
            string? commitHash,
            string? userId,
            string? userEmail,
            string? repoName,
            string? branchName,
            bool? isPrimaryBranch,
            string? rebaseType,
            global::System.Collections.Generic.IList<string>? originalCommitIds,
            long? totalLinesAdded,
            long? totalLinesDeleted,
            long? ideNextLinesAdded,
            long? ideNextLinesDeleted,
            long? pluginNextLinesAdded,
            long? pluginNextLinesDeleted,
            long? ideAgentLinesAdded,
            long? ideAgentLinesDeleted,
            long? pluginAgentLinesAdded,
            long? pluginAgentLinesDeleted,
            long? cliAgentLinesAdded,
            long? cliAgentLinesDeleted,
            long? ideQuestLinesAdded,
            long? ideQuestLinesDeleted,
            long? ideInlineChatLinesAdded,
            long? ideInlineChatLinesDeleted,
            long? jbInlineChatLinesAdded,
            long? jbInlineChatLinesDeleted,
            long? nonAiLinesAdded,
            long? nonAiLinesDeleted,
            string? message,
            global::System.DateTime? commitTs,
            global::System.DateTime? createdAt)
        {
            this.CommitHash = commitHash;
            this.UserId = userId;
            this.UserEmail = userEmail;
            this.RepoName = repoName;
            this.BranchName = branchName;
            this.IsPrimaryBranch = isPrimaryBranch;
            this.RebaseType = rebaseType;
            this.OriginalCommitIds = originalCommitIds;
            this.TotalLinesAdded = totalLinesAdded;
            this.TotalLinesDeleted = totalLinesDeleted;
            this.IdeNextLinesAdded = ideNextLinesAdded;
            this.IdeNextLinesDeleted = ideNextLinesDeleted;
            this.PluginNextLinesAdded = pluginNextLinesAdded;
            this.PluginNextLinesDeleted = pluginNextLinesDeleted;
            this.IdeAgentLinesAdded = ideAgentLinesAdded;
            this.IdeAgentLinesDeleted = ideAgentLinesDeleted;
            this.PluginAgentLinesAdded = pluginAgentLinesAdded;
            this.PluginAgentLinesDeleted = pluginAgentLinesDeleted;
            this.CliAgentLinesAdded = cliAgentLinesAdded;
            this.CliAgentLinesDeleted = cliAgentLinesDeleted;
            this.IdeQuestLinesAdded = ideQuestLinesAdded;
            this.IdeQuestLinesDeleted = ideQuestLinesDeleted;
            this.IdeInlineChatLinesAdded = ideInlineChatLinesAdded;
            this.IdeInlineChatLinesDeleted = ideInlineChatLinesDeleted;
            this.JbInlineChatLinesAdded = jbInlineChatLinesAdded;
            this.JbInlineChatLinesDeleted = jbInlineChatLinesDeleted;
            this.NonAiLinesAdded = nonAiLinesAdded;
            this.NonAiLinesDeleted = nonAiLinesDeleted;
            this.Message = message;
            this.CommitTs = commitTs;
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AiCodeTrackingCommit" /> class.
        /// </summary>
        public AiCodeTrackingCommit()
        {
        }

    }
}