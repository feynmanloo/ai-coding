#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// 统一查询模型列表（内置 + 自定义）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 以统一资源视角返回企业模型列表，每项含 source（builtin/custom）与复合 modelId。<br/>
        /// 支持按来源（source）、启用状态（enabled）、供应商（provider）过滤，合并后统一分页。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="source">
        /// Example: all
        /// </param>
        /// <param name="pageNum">
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// Example: 20
        /// </param>
        /// <param name="enabled"></param>
        /// <param name="provider">
        /// Example: openai
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListModelsResponse2>> ListModelsAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.ListModelsSource? source = default,
            int? pageNum = default,
            int? pageSize = default,
            bool? enabled = default,
            string? provider = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 统一查询模型列表（内置 + 自定义）<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 以统一资源视角返回企业模型列表，每项含 source（builtin/custom）与复合 modelId。<br/>
        /// 支持按来源（source）、启用状态（enabled）、供应商（provider）过滤，合并后统一分页。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="source">
        /// Example: all
        /// </param>
        /// <param name="pageNum">
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// Example: 20
        /// </param>
        /// <param name="enabled"></param>
        /// <param name="provider">
        /// Example: openai
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.ListModelsResponse2>>> ListModelsAsResponseAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.ListModelsSource? source = default,
            int? pageNum = default,
            int? pageSize = default,
            bool? enabled = default,
            string? provider = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}