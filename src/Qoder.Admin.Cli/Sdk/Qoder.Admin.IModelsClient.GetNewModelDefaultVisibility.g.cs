#nullable enable

namespace Qoder.Admin
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// 获取新模型默认可见性<br/>
        /// 获取后续新发布的档位和新模型是否默认对本组织可见。组织从未设置时，`defaultVisible` 为 `true`。适用版本：Enterprise。仅支持 Organization API Key；组织未开通模型策略能力时返回 403 `OrganizationPlanCapabilityForbidden`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ModelNewModelDefaultVisibility> GetNewModelDefaultVisibilityAsync(
            string organizationId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取新模型默认可见性<br/>
        /// 获取后续新发布的档位和新模型是否默认对本组织可见。组织从未设置时，`defaultVisible` 为 `true`。适用版本：Enterprise。仅支持 Organization API Key；组织未开通模型策略能力时返回 403 `OrganizationPlanCapabilityForbidden`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ModelNewModelDefaultVisibility>> GetNewModelDefaultVisibilityAsResponseAsync(
            string organizationId,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}