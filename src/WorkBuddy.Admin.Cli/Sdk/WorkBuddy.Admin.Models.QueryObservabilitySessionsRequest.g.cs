
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class QueryObservabilitySessionsRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("range")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::WorkBuddy.Admin.QueryObservabilitySessionsRequestRange Range { get; set; }

        /// <summary>
        /// 页码（从 1 开始）<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("page")]
        public int? Page { get; set; }

        /// <summary>
        /// 每页大小，最大 50<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </summary>
        /// <example>20</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pageSize")]
        public int? PageSize { get; set; }

        /// <summary>
        /// 业务场景精确匹配<br/>
        /// Example: coding
        /// </summary>
        /// <example>coding</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("productScene")]
        public string? ProductScene { get; set; }

        /// <summary>
        /// 应用名称精确匹配<br/>
        /// Example: workbuddy
        /// </summary>
        /// <example>workbuddy</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("agentScene")]
        public string? AgentScene { get; set; }

        /// <summary>
        /// 任务场景精确匹配<br/>
        /// Example: chat
        /// </summary>
        /// <example>chat</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("taskScene")]
        public string? TaskScene { get; set; }

        /// <summary>
        /// 用户 ID 精确匹配<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </summary>
        /// <example>8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// OneID alias ID（控制台「用户ID」）。与 userId 互斥。纯空白视为未传，不触发互斥。已不是本企业成员的也算未命中。命中后按 WorkBuddy userId 筛选，出参 userId 为 WB 用户 UUID。未命中返回空结果并带 invalidOneidAliasIds。企业未接入 OneID 返回业务码 10118。<br/>
        /// Example: 2e9ab64edad74b8caa31fa5272d7ab67
        /// </summary>
        /// <example>2e9ab64edad74b8caa31fa5272d7ab67</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidAliasId")]
        public string? OneidAliasId { get; set; }

        /// <summary>
        /// 会话 ID 精确匹配<br/>
        /// Example: conv-abc123
        /// </summary>
        /// <example>conv-abc123</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sessionId")]
        public string? SessionId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilitySessionsRequest" /> class.
        /// </summary>
        /// <param name="range"></param>
        /// <param name="page">
        /// 页码（从 1 开始）<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小，最大 50<br/>
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="productScene">
        /// 业务场景精确匹配<br/>
        /// Example: coding
        /// </param>
        /// <param name="agentScene">
        /// 应用名称精确匹配<br/>
        /// Example: workbuddy
        /// </param>
        /// <param name="taskScene">
        /// 任务场景精确匹配<br/>
        /// Example: chat
        /// </param>
        /// <param name="userId">
        /// 用户 ID 精确匹配<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </param>
        /// <param name="oneidAliasId">
        /// OneID alias ID（控制台「用户ID」）。与 userId 互斥。纯空白视为未传，不触发互斥。已不是本企业成员的也算未命中。命中后按 WorkBuddy userId 筛选，出参 userId 为 WB 用户 UUID。未命中返回空结果并带 invalidOneidAliasIds。企业未接入 OneID 返回业务码 10118。<br/>
        /// Example: 2e9ab64edad74b8caa31fa5272d7ab67
        /// </param>
        /// <param name="sessionId">
        /// 会话 ID 精确匹配<br/>
        /// Example: conv-abc123
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public QueryObservabilitySessionsRequest(
            global::WorkBuddy.Admin.QueryObservabilitySessionsRequestRange range,
            int? page,
            int? pageSize,
            string? productScene,
            string? agentScene,
            string? taskScene,
            string? userId,
            string? oneidAliasId,
            string? sessionId)
        {
            this.Range = range ?? throw new global::System.ArgumentNullException(nameof(range));
            this.Page = page;
            this.PageSize = pageSize;
            this.ProductScene = productScene;
            this.AgentScene = agentScene;
            this.TaskScene = taskScene;
            this.UserId = userId;
            this.OneidAliasId = oneidAliasId;
            this.SessionId = sessionId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="QueryObservabilitySessionsRequest" /> class.
        /// </summary>
        public QueryObservabilitySessionsRequest()
        {
        }

    }
}