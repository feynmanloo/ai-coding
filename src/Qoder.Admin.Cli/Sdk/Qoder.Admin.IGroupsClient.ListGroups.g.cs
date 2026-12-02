#nullable enable

namespace Qoder.Admin
{
    public partial interface IGroupsClient
    {
        /// <summary>
        /// 列出群组<br/>
        /// 列出组织群组（用户组）。适用版本：Enterprise，组织需已开通群组能力（否则返回 403 `OrganizationPlanCapabilityForbidden`）。<br/>
        /// 请以 `source` 判断群组是否可写：`manual` 表示由 Qoder 手动管理；其他来源（如 `scim`）在 OpenAPI 中只读，并返回 `isManaged: true`。<br/>
        /// 最后一页会省略 `nextToken`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="source"></param>
        /// <param name="externalId"></param>
        /// <param name="syncType"></param>
        /// <param name="userId"></param>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListGroupsResponse> ListGroupsAsync(
            string organizationId,
            string? source = default,
            string? externalId = default,
            string? syncType = default,
            string? userId = default,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出群组<br/>
        /// 列出组织群组（用户组）。适用版本：Enterprise，组织需已开通群组能力（否则返回 403 `OrganizationPlanCapabilityForbidden`）。<br/>
        /// 请以 `source` 判断群组是否可写：`manual` 表示由 Qoder 手动管理；其他来源（如 `scim`）在 OpenAPI 中只读，并返回 `isManaged: true`。<br/>
        /// 最后一页会省略 `nextToken`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="source"></param>
        /// <param name="externalId"></param>
        /// <param name="syncType"></param>
        /// <param name="userId"></param>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListGroupsResponse>> ListGroupsAsResponseAsync(
            string organizationId,
            string? source = default,
            string? externalId = default,
            string? syncType = default,
            string? userId = default,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}