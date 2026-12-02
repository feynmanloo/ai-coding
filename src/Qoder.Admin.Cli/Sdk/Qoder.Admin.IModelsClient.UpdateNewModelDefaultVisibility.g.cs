#nullable enable

namespace Qoder.Admin
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// 更新新模型默认可见性<br/>
        /// 设置后续新发布的档位和新模型是否默认对本组织可见。成功时返回 `200 OK` 和设置后的值。适用版本：Enterprise。<br/>
        /// 平台每次发布模型目录时读取该值，并只作用于本次首次出现的档位和新模型：<br/>
        /// - `true`：不写入策略，按 `all` 对全组织可见；<br/>
        /// - `false`：为本组织写入 `scope: "none"`，全组织不可见。<br/>
        /// 修改该值不会回溯调整已发布的目标，也不会覆盖已有策略。从 `false` 改回 `true` 后，之前已写入 `none` 的目标仍不可见，需通过「批量更新模型策略」显式修改。组织未开通模型策略能力时返回 403 `OrganizationPlanCapabilityForbidden`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ModelNewModelDefaultVisibility> UpdateNewModelDefaultVisibilityAsync(
            string organizationId,

            global::Qoder.Admin.UpdateNewModelDefaultVisibilityRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新新模型默认可见性<br/>
        /// 设置后续新发布的档位和新模型是否默认对本组织可见。成功时返回 `200 OK` 和设置后的值。适用版本：Enterprise。<br/>
        /// 平台每次发布模型目录时读取该值，并只作用于本次首次出现的档位和新模型：<br/>
        /// - `true`：不写入策略，按 `all` 对全组织可见；<br/>
        /// - `false`：为本组织写入 `scope: "none"`，全组织不可见。<br/>
        /// 修改该值不会回溯调整已发布的目标，也不会覆盖已有策略。从 `false` 改回 `true` 后，之前已写入 `none` 的目标仍不可见，需通过「批量更新模型策略」显式修改。组织未开通模型策略能力时返回 403 `OrganizationPlanCapabilityForbidden`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ModelNewModelDefaultVisibility>> UpdateNewModelDefaultVisibilityAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.UpdateNewModelDefaultVisibilityRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新新模型默认可见性<br/>
        /// 设置后续新发布的档位和新模型是否默认对本组织可见。成功时返回 `200 OK` 和设置后的值。适用版本：Enterprise。<br/>
        /// 平台每次发布模型目录时读取该值，并只作用于本次首次出现的档位和新模型：<br/>
        /// - `true`：不写入策略，按 `all` 对全组织可见；<br/>
        /// - `false`：为本组织写入 `scope: "none"`，全组织不可见。<br/>
        /// 修改该值不会回溯调整已发布的目标，也不会覆盖已有策略。从 `false` 改回 `true` 后，之前已写入 `none` 的目标仍不可见，需通过「批量更新模型策略」显式修改。组织未开通模型策略能力时返回 403 `OrganizationPlanCapabilityForbidden`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="defaultVisible">
        /// 新发布目标是否默认可见。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ModelNewModelDefaultVisibility> UpdateNewModelDefaultVisibilityAsync(
            string organizationId,
            bool defaultVisible,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}