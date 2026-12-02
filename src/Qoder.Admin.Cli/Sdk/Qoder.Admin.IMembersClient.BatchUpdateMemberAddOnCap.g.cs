#nullable enable

namespace Qoder.Admin
{
    public partial interface IMembersClient
    {
        /// <summary>
        /// 批量更新成员 Add-On Cap<br/>
        /// 批量更新指定成员的 Shared Add-On 额度上限（基于 Big Model Credits 配额）。单次请求最多 100 个成员，所有成员设置为相同的额度上限。`addOnCap` 为 `null` 表示不限制，`0` 表示禁用。<br/>
        /// 响应 `members` 与请求中 `memberIds` 顺序一致；成员之前未设置限制（无限制）时，不返回 `previousAddOnCap`。<br/>
        /// 错误码（400）：`InvalidAddOnCapFormat`、`InvalidBatchAddOnCapRequest`（JSON 请求体格式无效）、`EmptyMemberIDs`、`TooManyMemberIDs`、`EmptyMemberIDAtIndex`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BatchUpdateMemberAddOnCapResponse> BatchUpdateMemberAddOnCapAsync(
            string organizationId,

            global::Qoder.Admin.BatchUpdateMemberAddOnCapRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量更新成员 Add-On Cap<br/>
        /// 批量更新指定成员的 Shared Add-On 额度上限（基于 Big Model Credits 配额）。单次请求最多 100 个成员，所有成员设置为相同的额度上限。`addOnCap` 为 `null` 表示不限制，`0` 表示禁用。<br/>
        /// 响应 `members` 与请求中 `memberIds` 顺序一致；成员之前未设置限制（无限制）时，不返回 `previousAddOnCap`。<br/>
        /// 错误码（400）：`InvalidAddOnCapFormat`、`InvalidBatchAddOnCapRequest`（JSON 请求体格式无效）、`EmptyMemberIDs`、`TooManyMemberIDs`、`EmptyMemberIDAtIndex`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.BatchUpdateMemberAddOnCapResponse>> BatchUpdateMemberAddOnCapAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.BatchUpdateMemberAddOnCapRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量更新成员 Add-On Cap<br/>
        /// 批量更新指定成员的 Shared Add-On 额度上限（基于 Big Model Credits 配额）。单次请求最多 100 个成员，所有成员设置为相同的额度上限。`addOnCap` 为 `null` 表示不限制，`0` 表示禁用。<br/>
        /// 响应 `members` 与请求中 `memberIds` 顺序一致；成员之前未设置限制（无限制）时，不返回 `previousAddOnCap`。<br/>
        /// 错误码（400）：`InvalidAddOnCapFormat`、`InvalidBatchAddOnCapRequest`（JSON 请求体格式无效）、`EmptyMemberIDs`、`TooManyMemberIDs`、`EmptyMemberIDAtIndex`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="addOnCap">
        /// 额度上限（非负整数或 null），`null` 表示不限制，`0` 表示禁用。必须显式传入。
        /// </param>
        /// <param name="memberIds">
        /// 需要更新的成员 ID 列表，1～100 个非空字符串。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BatchUpdateMemberAddOnCapResponse> BatchUpdateMemberAddOnCapAsync(
            string organizationId,
            global::System.Collections.Generic.IList<string> memberIds,
            long? addOnCap = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}