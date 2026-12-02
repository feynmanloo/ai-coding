#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IConnectorsClient
    {
        /// <summary>
        /// 查询连接器列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.40.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.40.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 暂不支持 | - |<br/>
        /// 查询企业可用的连接器列表（内置 + 自建）。`source=all` 时按来源合并后统一分页。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="source">
        /// Default Value: all
        /// </param>
        /// <param name="keyword"></param>
        /// <param name="status"></param>
        /// <param name="pageNum">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListConnectorsResponse2>> ListConnectorsAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.ListConnectorsSource? source = default,
            string? keyword = default,
            global::WorkBuddy.Admin.ListConnectorsStatus? status = default,
            int? pageNum = default,
            int? pageSize = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询连接器列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.40.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.40.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 暂不支持 | - |<br/>
        /// 查询企业可用的连接器列表（内置 + 自建）。`source=all` 时按来源合并后统一分页。
        /// </summary>
        /// <param name="enterpriseId"></param>
        /// <param name="source">
        /// Default Value: all
        /// </param>
        /// <param name="keyword"></param>
        /// <param name="status"></param>
        /// <param name="pageNum">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 20
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListConnectorsResponse2>>> ListConnectorsAsResponseAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.ListConnectorsSource? source = default,
            string? keyword = default,
            global::WorkBuddy.Admin.ListConnectorsStatus? status = default,
            int? pageNum = default,
            int? pageSize = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}