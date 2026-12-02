#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 批量获取成员用量<br/>
        /// 一次查询多个成员的额度与使用情况。查询范围与「获取成员用量」一致。<br/>
        /// - `quotas` 数组与 `memberIds` 的顺序一致，重复的成员 ID 也会按原顺序返回。<br/>
        /// - 成员没有额度记录时，该项仅返回 `memberId` 和 `userId`。<br/>
        /// - 只要有任一成员不属于该组织，整个请求返回 `404 NotFound`，不会部分成功。<br/>
        /// 错误码：400 `InvalidBatchQuotaRequest`（JSON 请求体格式无效）、`EmptyMemberIDs`、`TooManyMemberIDs`、`EmptyMemberIDAtIndex`；404 `NotFound`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BatchGetMemberQuotaResponse> BatchGetMemberQuotaAsync(
            string organizationId,

            global::Qoder.Admin.BatchGetMemberQuotaRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量获取成员用量<br/>
        /// 一次查询多个成员的额度与使用情况。查询范围与「获取成员用量」一致。<br/>
        /// - `quotas` 数组与 `memberIds` 的顺序一致，重复的成员 ID 也会按原顺序返回。<br/>
        /// - 成员没有额度记录时，该项仅返回 `memberId` 和 `userId`。<br/>
        /// - 只要有任一成员不属于该组织，整个请求返回 `404 NotFound`，不会部分成功。<br/>
        /// 错误码：400 `InvalidBatchQuotaRequest`（JSON 请求体格式无效）、`EmptyMemberIDs`、`TooManyMemberIDs`、`EmptyMemberIDAtIndex`；404 `NotFound`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.BatchGetMemberQuotaResponse>> BatchGetMemberQuotaAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.BatchGetMemberQuotaRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量获取成员用量<br/>
        /// 一次查询多个成员的额度与使用情况。查询范围与「获取成员用量」一致。<br/>
        /// - `quotas` 数组与 `memberIds` 的顺序一致，重复的成员 ID 也会按原顺序返回。<br/>
        /// - 成员没有额度记录时，该项仅返回 `memberId` 和 `userId`。<br/>
        /// - 只要有任一成员不属于该组织，整个请求返回 `404 NotFound`，不会部分成功。<br/>
        /// 错误码：400 `InvalidBatchQuotaRequest`（JSON 请求体格式无效）、`EmptyMemberIDs`、`TooManyMemberIDs`、`EmptyMemberIDAtIndex`；404 `NotFound`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="memberIds">
        /// 需要查询用量的成员列表，1–100 个非空成员 ID。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BatchGetMemberQuotaResponse> BatchGetMemberQuotaAsync(
            string organizationId,
            global::System.Collections.Generic.IList<string> memberIds,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}