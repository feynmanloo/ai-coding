
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryDashboardMemberDataResponseDataMember
    {
        /// <summary>
        /// 成员ID<br/>
        /// Example: be085398-3a9a-4969-84af-700c49b0070e
        /// </summary>
        /// <example>be085398-3a9a-4969-84af-700c49b0070e</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberId")]
        public string? MemberId { get; set; }

        /// <summary>
        /// 成员用户名<br/>
        /// Example: memberName
        /// </summary>
        /// <example>memberName</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("memberName")]
        public string? MemberName { get; set; }

        /// <summary>
        /// 用户昵称<br/>
        /// Example: nickname
        /// </summary>
        /// <example>nickname</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userNickname")]
        public string? UserNickname { get; set; }

        /// <summary>
        /// 最后活跃时间<br/>
        /// Example: 2025-12-03T16:59:04.793+08:00
        /// </summary>
        /// <example>2025-12-03T16:59:04.793+08:00</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("lastActiveTime")]
        public global::System.DateTime? LastActiveTime { get; set; }

        /// <summary>
        /// 部门ID列表<br/>
        /// Example: [dept-001, dept-002]
        /// </summary>
        /// <example>[dept-001, dept-002]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("departmentIds")]
        public global::System.Collections.Generic.IList<string>? DepartmentIds { get; set; }

        /// <summary>
        /// 部门名称列表<br/>
        /// Example: [技术部, 产品部]
        /// </summary>
        /// <example>[技术部, 产品部]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("departmentNames")]
        public global::System.Collections.Generic.IList<string>? DepartmentNames { get; set; }

        /// <summary>
        /// 部门全路径列表<br/>
        /// Example: [公司/技术部, 公司/产品部]
        /// </summary>
        /// <example>[公司/技术部, 公司/产品部]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("departmentFullPaths")]
        public global::System.Collections.Generic.IList<string>? DepartmentFullPaths { get; set; }

        /// <summary>
        /// 主部门ID<br/>
        /// Example: dept-001
        /// </summary>
        /// <example>dept-001</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("primaryDepartmentId")]
        public string? PrimaryDepartmentId { get; set; }

        /// <summary>
        /// 主部门名称<br/>
        /// Example: 技术部
        /// </summary>
        /// <example>技术部</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("primaryDepartmentName")]
        public string? PrimaryDepartmentName { get; set; }

        /// <summary>
        /// 对话次数<br/>
        /// Example: 22
        /// </summary>
        /// <example>22</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("dialogCount")]
        public int? DialogCount { get; set; }

        /// <summary>
        /// Ask对话次数<br/>
        /// Example: 51
        /// </summary>
        /// <example>51</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("dialogAskCount")]
        public int? DialogAskCount { get; set; }

        /// <summary>
        /// Craft对话次数<br/>
        /// Example: 117
        /// </summary>
        /// <example>117</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("dialogCraftCount")]
        public int? DialogCraftCount { get; set; }

        /// <summary>
        /// 自定义Agent对话次数<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("dialogCustomCount")]
        public int? DialogCustomCount { get; set; }

        /// <summary>
        /// 命令对话次数<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("dialogCommandCount")]
        public int? DialogCommandCount { get; set; }

        /// <summary>
        /// 上下文对话次数<br/>
        /// Example: 12
        /// </summary>
        /// <example>12</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("dialogContextCount")]
        public int? DialogContextCount { get; set; }

        /// <summary>
        /// Agent对话次数<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("dialogAgentCount")]
        public int? DialogAgentCount { get; set; }

        /// <summary>
        /// 知识库对话次数<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("dialogKnowledgeCount")]
        public int? DialogKnowledgeCount { get; set; }

        /// <summary>
        /// 动作对话次数<br/>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("dialogActionCount")]
        public int? DialogActionCount { get; set; }

        /// <summary>
        /// 代码补全生成次数<br/>
        /// Example: 54
        /// </summary>
        /// <example>54</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("completionGenerateCount")]
        public int? CompletionGenerateCount { get; set; }

        /// <summary>
        /// 代码补全采纳次数<br/>
        /// Example: 5
        /// </summary>
        /// <example>5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("completionAcceptCount")]
        public int? CompletionAcceptCount { get; set; }

        /// <summary>
        /// 代码补全采纳率（按次数，百分比）<br/>
        /// Example: 9.26
        /// </summary>
        /// <example>9.26</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("completionAcceptRateByCount")]
        public double? CompletionAcceptRateByCount { get; set; }

        /// <summary>
        /// 代码补全生成行数<br/>
        /// Example: 85
        /// </summary>
        /// <example>85</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("completionGenerateLines")]
        public int? CompletionGenerateLines { get; set; }

        /// <summary>
        /// 代码补全采纳行数<br/>
        /// Example: 6
        /// </summary>
        /// <example>6</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("completionAcceptLines")]
        public int? CompletionAcceptLines { get; set; }

        /// <summary>
        /// 代码补全采纳率（按行数，百分比）<br/>
        /// Example: 7.06
        /// </summary>
        /// <example>7.06</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("completionAcceptRateByLines")]
        public double? CompletionAcceptRateByLines { get; set; }

        /// <summary>
        /// 代码补全生成字符数<br/>
        /// Example: 2679
        /// </summary>
        /// <example>2679</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("completionGenerateChars")]
        public int? CompletionGenerateChars { get; set; }

        /// <summary>
        /// 代码补全采纳字符数<br/>
        /// Example: 98
        /// </summary>
        /// <example>98</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("completionAcceptChars")]
        public int? CompletionAcceptChars { get; set; }

        /// <summary>
        /// 代码补全采纳率（按字符数，百分比）<br/>
        /// Example: 3.66
        /// </summary>
        /// <example>3.66</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("completionAcceptRateByChars")]
        public double? CompletionAcceptRateByChars { get; set; }

        /// <summary>
        /// AI生成代码行数<br/>
        /// Example: 268
        /// </summary>
        /// <example>268</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("aiGenerateCodeLines")]
        public int? AiGenerateCodeLines { get; set; }

        /// <summary>
        /// 新增代码总行数<br/>
        /// Example: 291
        /// </summary>
        /// <example>291</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalNewCodeLines")]
        public int? TotalNewCodeLines { get; set; }

        /// <summary>
        /// 代码生成率（按行数，百分比）<br/>
        /// Example: 92.1
        /// </summary>
        /// <example>92.1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("codeGenerateRateByLines")]
        public double? CodeGenerateRateByLines { get; set; }

        /// <summary>
        /// AI生成代码字符数<br/>
        /// Example: 6415
        /// </summary>
        /// <example>6415</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("aiGenerateCodeChars")]
        public int? AiGenerateCodeChars { get; set; }

        /// <summary>
        /// 新增代码总字符数<br/>
        /// Example: 8084
        /// </summary>
        /// <example>8084</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("totalNewCodeChars")]
        public int? TotalNewCodeChars { get; set; }

        /// <summary>
        /// 代码生成率（按字符数，百分比）<br/>
        /// Example: 79.35
        /// </summary>
        /// <example>79.35</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("codeGenerateRateByChars")]
        public double? CodeGenerateRateByChars { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardMemberDataResponseDataMember" /> class.
        /// </summary>
        /// <param name="memberId">
        /// 成员ID<br/>
        /// Example: be085398-3a9a-4969-84af-700c49b0070e
        /// </param>
        /// <param name="memberName">
        /// 成员用户名<br/>
        /// Example: memberName
        /// </param>
        /// <param name="userNickname">
        /// 用户昵称<br/>
        /// Example: nickname
        /// </param>
        /// <param name="lastActiveTime">
        /// 最后活跃时间<br/>
        /// Example: 2025-12-03T16:59:04.793+08:00
        /// </param>
        /// <param name="departmentIds">
        /// 部门ID列表<br/>
        /// Example: [dept-001, dept-002]
        /// </param>
        /// <param name="departmentNames">
        /// 部门名称列表<br/>
        /// Example: [技术部, 产品部]
        /// </param>
        /// <param name="departmentFullPaths">
        /// 部门全路径列表<br/>
        /// Example: [公司/技术部, 公司/产品部]
        /// </param>
        /// <param name="primaryDepartmentId">
        /// 主部门ID<br/>
        /// Example: dept-001
        /// </param>
        /// <param name="primaryDepartmentName">
        /// 主部门名称<br/>
        /// Example: 技术部
        /// </param>
        /// <param name="dialogCount">
        /// 对话次数<br/>
        /// Example: 22
        /// </param>
        /// <param name="dialogAskCount">
        /// Ask对话次数<br/>
        /// Example: 51
        /// </param>
        /// <param name="dialogCraftCount">
        /// Craft对话次数<br/>
        /// Example: 117
        /// </param>
        /// <param name="dialogCustomCount">
        /// 自定义Agent对话次数<br/>
        /// Example: 0
        /// </param>
        /// <param name="dialogCommandCount">
        /// 命令对话次数<br/>
        /// Example: 0
        /// </param>
        /// <param name="dialogContextCount">
        /// 上下文对话次数<br/>
        /// Example: 12
        /// </param>
        /// <param name="dialogAgentCount">
        /// Agent对话次数<br/>
        /// Example: 0
        /// </param>
        /// <param name="dialogKnowledgeCount">
        /// 知识库对话次数<br/>
        /// Example: 0
        /// </param>
        /// <param name="dialogActionCount">
        /// 动作对话次数<br/>
        /// Example: 2
        /// </param>
        /// <param name="completionGenerateCount">
        /// 代码补全生成次数<br/>
        /// Example: 54
        /// </param>
        /// <param name="completionAcceptCount">
        /// 代码补全采纳次数<br/>
        /// Example: 5
        /// </param>
        /// <param name="completionAcceptRateByCount">
        /// 代码补全采纳率（按次数，百分比）<br/>
        /// Example: 9.26
        /// </param>
        /// <param name="completionGenerateLines">
        /// 代码补全生成行数<br/>
        /// Example: 85
        /// </param>
        /// <param name="completionAcceptLines">
        /// 代码补全采纳行数<br/>
        /// Example: 6
        /// </param>
        /// <param name="completionAcceptRateByLines">
        /// 代码补全采纳率（按行数，百分比）<br/>
        /// Example: 7.06
        /// </param>
        /// <param name="completionGenerateChars">
        /// 代码补全生成字符数<br/>
        /// Example: 2679
        /// </param>
        /// <param name="completionAcceptChars">
        /// 代码补全采纳字符数<br/>
        /// Example: 98
        /// </param>
        /// <param name="completionAcceptRateByChars">
        /// 代码补全采纳率（按字符数，百分比）<br/>
        /// Example: 3.66
        /// </param>
        /// <param name="aiGenerateCodeLines">
        /// AI生成代码行数<br/>
        /// Example: 268
        /// </param>
        /// <param name="totalNewCodeLines">
        /// 新增代码总行数<br/>
        /// Example: 291
        /// </param>
        /// <param name="codeGenerateRateByLines">
        /// 代码生成率（按行数，百分比）<br/>
        /// Example: 92.1
        /// </param>
        /// <param name="aiGenerateCodeChars">
        /// AI生成代码字符数<br/>
        /// Example: 6415
        /// </param>
        /// <param name="totalNewCodeChars">
        /// 新增代码总字符数<br/>
        /// Example: 8084
        /// </param>
        /// <param name="codeGenerateRateByChars">
        /// 代码生成率（按字符数，百分比）<br/>
        /// Example: 79.35
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryDashboardMemberDataResponseDataMember(
            string? memberId,
            string? memberName,
            string? userNickname,
            global::System.DateTime? lastActiveTime,
            global::System.Collections.Generic.IList<string>? departmentIds,
            global::System.Collections.Generic.IList<string>? departmentNames,
            global::System.Collections.Generic.IList<string>? departmentFullPaths,
            string? primaryDepartmentId,
            string? primaryDepartmentName,
            int? dialogCount,
            int? dialogAskCount,
            int? dialogCraftCount,
            int? dialogCustomCount,
            int? dialogCommandCount,
            int? dialogContextCount,
            int? dialogAgentCount,
            int? dialogKnowledgeCount,
            int? dialogActionCount,
            int? completionGenerateCount,
            int? completionAcceptCount,
            double? completionAcceptRateByCount,
            int? completionGenerateLines,
            int? completionAcceptLines,
            double? completionAcceptRateByLines,
            int? completionGenerateChars,
            int? completionAcceptChars,
            double? completionAcceptRateByChars,
            int? aiGenerateCodeLines,
            int? totalNewCodeLines,
            double? codeGenerateRateByLines,
            int? aiGenerateCodeChars,
            int? totalNewCodeChars,
            double? codeGenerateRateByChars)
        {
            this.MemberId = memberId;
            this.MemberName = memberName;
            this.UserNickname = userNickname;
            this.LastActiveTime = lastActiveTime;
            this.DepartmentIds = departmentIds;
            this.DepartmentNames = departmentNames;
            this.DepartmentFullPaths = departmentFullPaths;
            this.PrimaryDepartmentId = primaryDepartmentId;
            this.PrimaryDepartmentName = primaryDepartmentName;
            this.DialogCount = dialogCount;
            this.DialogAskCount = dialogAskCount;
            this.DialogCraftCount = dialogCraftCount;
            this.DialogCustomCount = dialogCustomCount;
            this.DialogCommandCount = dialogCommandCount;
            this.DialogContextCount = dialogContextCount;
            this.DialogAgentCount = dialogAgentCount;
            this.DialogKnowledgeCount = dialogKnowledgeCount;
            this.DialogActionCount = dialogActionCount;
            this.CompletionGenerateCount = completionGenerateCount;
            this.CompletionAcceptCount = completionAcceptCount;
            this.CompletionAcceptRateByCount = completionAcceptRateByCount;
            this.CompletionGenerateLines = completionGenerateLines;
            this.CompletionAcceptLines = completionAcceptLines;
            this.CompletionAcceptRateByLines = completionAcceptRateByLines;
            this.CompletionGenerateChars = completionGenerateChars;
            this.CompletionAcceptChars = completionAcceptChars;
            this.CompletionAcceptRateByChars = completionAcceptRateByChars;
            this.AiGenerateCodeLines = aiGenerateCodeLines;
            this.TotalNewCodeLines = totalNewCodeLines;
            this.CodeGenerateRateByLines = codeGenerateRateByLines;
            this.AiGenerateCodeChars = aiGenerateCodeChars;
            this.TotalNewCodeChars = totalNewCodeChars;
            this.CodeGenerateRateByChars = codeGenerateRateByChars;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryDashboardMemberDataResponseDataMember" /> class.
        /// </summary>
        public QueryDashboardMemberDataResponseDataMember()
        {
        }

    }
}