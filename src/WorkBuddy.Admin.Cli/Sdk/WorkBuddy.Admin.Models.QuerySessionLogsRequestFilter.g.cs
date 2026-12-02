
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 筛选条件（可整体省略）。任一字段缺省或传空数组均视为不按该维度筛选。
    /// </summary>
    public sealed partial class QuerySessionLogsRequestFilter
    {
        /// <summary>
        /// 模糊匹配请求人 / 会话请求 ID / 输入内容摘要三列（命中任一即返回）。查询指定会话时把会话请求 ID 传这里。<br/>
        /// Example: 你好
        /// </summary>
        /// <example>你好</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("keyword")]
        public string? Keyword { get; set; }

        /// <summary>
        /// 按请求人精确匹配，最多 20 个<br/>
        /// Example: [自动化成员]
        /// </summary>
        /// <example>[自动化成员]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userNames")]
        public global::System.Collections.Generic.IList<string>? UserNames { get; set; }

        /// <summary>
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </summary>
        /// <example>[2e9ab64edad74b8caa31fa5272d7ab67]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidAliasIds")]
        public global::System.Collections.Generic.IList<string>? OneidAliasIds { get; set; }

        /// <summary>
        /// 按模型名称精确匹配，最多 20 个<br/>
        /// Example: [deepseek-v4-flash]
        /// </summary>
        /// <example>[deepseek-v4-flash]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("modelNames")]
        public global::System.Collections.Generic.IList<string>? ModelNames { get; set; }

        /// <summary>
        /// 按操作端精确匹配，最多 20 个。常见取值：WorkBuddy、CodeBuddy、VSCode<br/>
        /// Example: [WorkBuddy, VSCode]
        /// </summary>
        /// <example>[WorkBuddy, VSCode]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientTypes")]
        public global::System.Collections.Generic.IList<string>? ClientTypes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QuerySessionLogsRequestFilter" /> class.
        /// </summary>
        /// <param name="keyword">
        /// 模糊匹配请求人 / 会话请求 ID / 输入内容摘要三列（命中任一即返回）。查询指定会话时把会话请求 ID 传这里。<br/>
        /// Example: 你好
        /// </param>
        /// <param name="userNames">
        /// 按请求人精确匹配，最多 20 个<br/>
        /// Example: [自动化成员]
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="modelNames">
        /// 按模型名称精确匹配，最多 20 个<br/>
        /// Example: [deepseek-v4-flash]
        /// </param>
        /// <param name="clientTypes">
        /// 按操作端精确匹配，最多 20 个。常见取值：WorkBuddy、CodeBuddy、VSCode<br/>
        /// Example: [WorkBuddy, VSCode]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QuerySessionLogsRequestFilter(
            string? keyword,
            global::System.Collections.Generic.IList<string>? userNames,
            global::System.Collections.Generic.IList<string>? oneidAliasIds,
            global::System.Collections.Generic.IList<string>? modelNames,
            global::System.Collections.Generic.IList<string>? clientTypes)
        {
            this.Keyword = keyword;
            this.UserNames = userNames;
            this.OneidAliasIds = oneidAliasIds;
            this.ModelNames = modelNames;
            this.ClientTypes = clientTypes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QuerySessionLogsRequestFilter" /> class.
        /// </summary>
        public QuerySessionLogsRequestFilter()
        {
        }

    }
}