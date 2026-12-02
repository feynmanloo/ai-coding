#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 列出邮件邀请<br/>
        /// 分页列出组织的邮件邀请。列表查询不受组织套餐限制。<br/>
        /// - `status` 不在枚举中，或 `batchId` 不是有效 UUID 时，返回 `400 BadRequest`。<br/>
        /// - `maxResults` 默认 20，最大 100；可解析为 int32 的正整数超过 100 时取 100；非正数或无法解析为 int32 时使用 20。<br/>
        /// - 有下一页时返回 `nextToken`，后续请求原样传回；最后一页省略该字段。空列表返回 `invitations: []`。无效的 `nextToken` 会回到第一页。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="status">
        /// 邮件邀请状态：`PENDING`（待接受）、`JOINED`（已加入）、`EXPIRED`（已过期）、`CANCELLED`（已撤销）。
        /// </param>
        /// <param name="batchId"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListEmailInvitationsResponse> ListEmailInvitationsAsync(
            string organizationId,
            global::Qoder.Admin.EmailInvitationStatus? status = default,
            string? batchId = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出邮件邀请<br/>
        /// 分页列出组织的邮件邀请。列表查询不受组织套餐限制。<br/>
        /// - `status` 不在枚举中，或 `batchId` 不是有效 UUID 时，返回 `400 BadRequest`。<br/>
        /// - `maxResults` 默认 20，最大 100；可解析为 int32 的正整数超过 100 时取 100；非正数或无法解析为 int32 时使用 20。<br/>
        /// - 有下一页时返回 `nextToken`，后续请求原样传回；最后一页省略该字段。空列表返回 `invitations: []`。无效的 `nextToken` 会回到第一页。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="status">
        /// 邮件邀请状态：`PENDING`（待接受）、`JOINED`（已加入）、`EXPIRED`（已过期）、`CANCELLED`（已撤销）。
        /// </param>
        /// <param name="batchId"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListEmailInvitationsResponse>> ListEmailInvitationsAsResponseAsync(
            string organizationId,
            global::Qoder.Admin.EmailInvitationStatus? status = default,
            string? batchId = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}