#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface ISessionLogsClient
    {
        /// <summary>
        /// 查询对话日志详情<br/>
        /// &gt; **说明**：本接口后期将会下线，建议使用「可观测」域的「查询对话 Trace 详情」<br/>
        /// &gt; （`POST /enterprises/{enterpriseId}/openapi/observability/traces/detail`），<br/>
        /// &gt; 批量获取可使用「批量导出对话 Trace 详情」（`POST /enterprises/{enterpriseId}/openapi/observability/traces/export`）。<br/>
        /// &gt; 迁移说明见文档开头「迁移建议」。<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持 | 私有化域名 |<br/>
        /// 按会话请求 ID 查询单条对话日志，返回**完整输入内容**（列表接口只返回截断后的摘要）。<br/>
        /// `conversationRequestId` 可由「筛选对话日志列表」的返回结果获得。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="conversationRequestId">
        /// Example: a4bb92648751488f98d3c1e5b7a90f21
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSessionLogResponse2>> GetSessionLogAsync(
            string enterpriseId,
            string conversationRequestId,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询对话日志详情<br/>
        /// &gt; **说明**：本接口后期将会下线，建议使用「可观测」域的「查询对话 Trace 详情」<br/>
        /// &gt; （`POST /enterprises/{enterpriseId}/openapi/observability/traces/detail`），<br/>
        /// &gt; 批量获取可使用「批量导出对话 Trace 详情」（`POST /enterprises/{enterpriseId}/openapi/observability/traces/export`）。<br/>
        /// &gt; 迁移说明见文档开头「迁移建议」。<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.20.0 起支持 | 私有化域名 |<br/>
        /// 按会话请求 ID 查询单条对话日志，返回**完整输入内容**（列表接口只返回截断后的摘要）。<br/>
        /// `conversationRequestId` 可由「筛选对话日志列表」的返回结果获得。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="conversationRequestId">
        /// Example: a4bb92648751488f98d3c1e5b7a90f21
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetSessionLogResponse2>>> GetSessionLogAsResponseAsync(
            string enterpriseId,
            string conversationRequestId,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}