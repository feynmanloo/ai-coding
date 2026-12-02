#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 查询企业成员列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 分页查询企业下全量成员列表，返回每个成员的 userId、企业用户名、邮箱、所属部门及加入时间等信息。<br/>
        /// 支持可选的 keyword 参数对用户名/邮箱做不区分大小写的模糊匹配。<br/>
        /// 返回的 userId 可直接作为「批量查询成员额度+用量」「批量查询成员限量配置」<br/>
        /// 「调整指定成员额度」等接口的入参使用。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="pageNum">
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="keyword">
        /// Example: zhangsan
        /// </param>
        /// <param name="oneidAliasIds">
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListOpenApiMembersResponse2>> ListOpenApiMembersAsync(
            string enterpriseId,
            int? pageNum = default,
            int? pageSize = default,
            string? keyword = default,
            global::System.Collections.Generic.IList<string>? oneidAliasIds = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 查询企业成员列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 分页查询企业下全量成员列表，返回每个成员的 userId、企业用户名、邮箱、所属部门及加入时间等信息。<br/>
        /// 支持可选的 keyword 参数对用户名/邮箱做不区分大小写的模糊匹配。<br/>
        /// 返回的 userId 可直接作为「批量查询成员额度+用量」「批量查询成员限量配置」<br/>
        /// 「调整指定成员额度」等接口的入参使用。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="pageNum">
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 20<br/>
        /// Example: 20
        /// </param>
        /// <param name="keyword">
        /// Example: zhangsan
        /// </param>
        /// <param name="oneidAliasIds">
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListOpenApiMembersResponse2>>> ListOpenApiMembersAsResponseAsync(
            string enterpriseId,
            int? pageNum = default,
            int? pageSize = default,
            string? keyword = default,
            global::System.Collections.Generic.IList<string>? oneidAliasIds = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}