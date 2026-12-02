#nullable enable

namespace Qoder.Admin
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// 列出模型<br/>
        /// 查询各场景下的档位（`level`）和新模型（`modelKey`）及其在本组织内的可见范围策略。适用版本：Enterprise。仅支持 Organization API Key。<br/>
        /// - 实际可管理的档位和新模型以本接口返回结果为准，会随区域和模型目录发布而变化，请勿硬编码 `level` 或 `modelKey`。<br/>
        /// - 组织从未配置过的目标按 `all` 处理（关闭新模型默认可见性后首次发布的目标除外）。<br/>
        /// - 删除群组会将该群组从所有名单中移除，但不改变 `scope`；名单被删空后返回原 `scope` 和空 `groupIds`（`group` 目标对全组织不可见，`exclude_group` 目标对全组织可见）。<br/>
        /// - 本 API 返回组织配置的策略，不返回某个用户最终可见的模型。<br/>
        /// - 省略 `scenarioType` 时，`scenarios` 固定按 `general`、`experts`、`qoderwork` 顺序返回三项。<br/>
        /// - `scenarioType` 取值无效时返回 `400`，但响应体为 `{"error": "..."}`，不含 `requestId` 和 `code`，请按 HTTP 状态码判断该错误。<br/>
        /// - 组织未开通模型策略能力时返回 403 `OrganizationPlanCapabilityForbidden`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="scenarioType"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListOfficialModelsResponse> ListOfficialModelsAsync(
            string organizationId,
            global::Qoder.Admin.ListOfficialModelsScenarioType? scenarioType = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出模型<br/>
        /// 查询各场景下的档位（`level`）和新模型（`modelKey`）及其在本组织内的可见范围策略。适用版本：Enterprise。仅支持 Organization API Key。<br/>
        /// - 实际可管理的档位和新模型以本接口返回结果为准，会随区域和模型目录发布而变化，请勿硬编码 `level` 或 `modelKey`。<br/>
        /// - 组织从未配置过的目标按 `all` 处理（关闭新模型默认可见性后首次发布的目标除外）。<br/>
        /// - 删除群组会将该群组从所有名单中移除，但不改变 `scope`；名单被删空后返回原 `scope` 和空 `groupIds`（`group` 目标对全组织不可见，`exclude_group` 目标对全组织可见）。<br/>
        /// - 本 API 返回组织配置的策略，不返回某个用户最终可见的模型。<br/>
        /// - 省略 `scenarioType` 时，`scenarios` 固定按 `general`、`experts`、`qoderwork` 顺序返回三项。<br/>
        /// - `scenarioType` 取值无效时返回 `400`，但响应体为 `{"error": "..."}`，不含 `requestId` 和 `code`，请按 HTTP 状态码判断该错误。<br/>
        /// - 组织未开通模型策略能力时返回 403 `OrganizationPlanCapabilityForbidden`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="scenarioType"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListOfficialModelsResponse>> ListOfficialModelsAsResponseAsync(
            string organizationId,
            global::Qoder.Admin.ListOfficialModelsScenarioType? scenarioType = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}