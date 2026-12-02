#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 修改内容下发策略<br/>
        /// 修改内容的下发范围和客户端启用策略（强制启用/静默启用属于内容条目，不是集合属性）。<br/>
        /// - `scope=group` 时 `targetGroupIds` 必填，填写群组 API 返回的群组 `id`（不是成员 ID 或计费组 ID）。<br/>
        /// - `scope` 非 `none` 时 `clientPolicy` 必填；`scope=none` 且省略 `clientPolicy` 时保留原客户端策略。<br/>
        /// - Connector 更新必须传 `expectedRevision`（取详情中的 `revision`），冲突返回 409；Plugin 和 Skill 不得传入。<br/>
        /// - 配置提交成功后，客户端通过既有同步机制获取更新。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionEnvelope> UpdateExtensionDistributionAsync(
            string organizationId,
            string extensionId,

            global::Qoder.Admin.UpdateExtensionDistributionRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 修改内容下发策略<br/>
        /// 修改内容的下发范围和客户端启用策略（强制启用/静默启用属于内容条目，不是集合属性）。<br/>
        /// - `scope=group` 时 `targetGroupIds` 必填，填写群组 API 返回的群组 `id`（不是成员 ID 或计费组 ID）。<br/>
        /// - `scope` 非 `none` 时 `clientPolicy` 必填；`scope=none` 且省略 `clientPolicy` 时保留原客户端策略。<br/>
        /// - Connector 更新必须传 `expectedRevision`（取详情中的 `revision`），冲突返回 409；Plugin 和 Skill 不得传入。<br/>
        /// - 配置提交成功后，客户端通过既有同步机制获取更新。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketExtensionEnvelope>> UpdateExtensionDistributionAsResponseAsync(
            string organizationId,
            string extensionId,

            global::Qoder.Admin.UpdateExtensionDistributionRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 修改内容下发策略<br/>
        /// 修改内容的下发范围和客户端启用策略（强制启用/静默启用属于内容条目，不是集合属性）。<br/>
        /// - `scope=group` 时 `targetGroupIds` 必填，填写群组 API 返回的群组 `id`（不是成员 ID 或计费组 ID）。<br/>
        /// - `scope` 非 `none` 时 `clientPolicy` 必填；`scope=none` 且省略 `clientPolicy` 时保留原客户端策略。<br/>
        /// - Connector 更新必须传 `expectedRevision`（取详情中的 `revision`），冲突返回 409；Plugin 和 Skill 不得传入。<br/>
        /// - 配置提交成功后，客户端通过既有同步机制获取更新。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="extensionId"></param>
        /// <param name="scope">
        /// 下发范围。
        /// </param>
        /// <param name="targetGroupIds">
        /// 仅 scope=group 时必填，最多 1000 个不重复的本组织群组ID。
        /// </param>
        /// <param name="clientPolicy">
        /// scope 非 none 时必填；scope=none 且省略时保留原策略。
        /// </param>
        /// <param name="expectedRevision">
        /// Connector 更新必填，取详情中的 revision 且至少为 1；Plugin 和 Skill 不得传入。
        /// </param>
        /// <param name="changeNote">
        /// 变更说明，最多 1024 个 UTF-8 字节。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketExtensionEnvelope> UpdateExtensionDistributionAsync(
            string organizationId,
            string extensionId,
            global::Qoder.Admin.UpdateExtensionDistributionRequestScope scope,
            global::System.Collections.Generic.IList<string>? targetGroupIds = default,
            global::Qoder.Admin.UpdateExtensionDistributionRequestClientPolicy? clientPolicy = default,
            long? expectedRevision = default,
            string? changeNote = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}