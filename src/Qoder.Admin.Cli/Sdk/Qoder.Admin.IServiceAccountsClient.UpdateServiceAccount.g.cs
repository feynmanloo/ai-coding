#nullable enable

namespace Qoder.Admin
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// 更新服务账号<br/>
        /// 更新服务账号名称、描述或 Credits 上限。使用组织 API Key 认证。<br/>
        /// - 请求体至少包含 `name`、`description`、`limitAmount` 中的一个字段；省略的字段保持原值。<br/>
        /// - `description` 传空字符串用于清空描述。<br/>
        /// - 名称冲突返回 `409 ServiceAccountNameAlreadyExists`；`limitAmount` 非法返回 `400 ServiceAccountLimitAmountInvalid`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ServiceAccount> UpdateServiceAccountAsync(
            string organizationId,
            string serviceAccountId,

            global::Qoder.Admin.UpdateServiceAccountRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新服务账号<br/>
        /// 更新服务账号名称、描述或 Credits 上限。使用组织 API Key 认证。<br/>
        /// - 请求体至少包含 `name`、`description`、`limitAmount` 中的一个字段；省略的字段保持原值。<br/>
        /// - `description` 传空字符串用于清空描述。<br/>
        /// - 名称冲突返回 `409 ServiceAccountNameAlreadyExists`；`limitAmount` 非法返回 `400 ServiceAccountLimitAmountInvalid`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ServiceAccount>> UpdateServiceAccountAsResponseAsync(
            string organizationId,
            string serviceAccountId,

            global::Qoder.Admin.UpdateServiceAccountRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新服务账号<br/>
        /// 更新服务账号名称、描述或 Credits 上限。使用组织 API Key 认证。<br/>
        /// - 请求体至少包含 `name`、`description`、`limitAmount` 中的一个字段；省略的字段保持原值。<br/>
        /// - `description` 传空字符串用于清空描述。<br/>
        /// - 名称冲突返回 `409 ServiceAccountNameAlreadyExists`；`limitAmount` 非法返回 `400 ServiceAccountLimitAmountInvalid`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="serviceAccountId"></param>
        /// <param name="name">
        /// 去除首尾空白后不能为空，最长 100 个字符；同一组织内唯一。
        /// </param>
        /// <param name="description">
        /// 去除首尾空白后最长 500 个字符；空字符串用于清空描述。
        /// </param>
        /// <param name="limitAmount">
        /// `-1` 或有限的非负数。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ServiceAccount> UpdateServiceAccountAsync(
            string organizationId,
            string serviceAccountId,
            string? name = default,
            string? description = default,
            double? limitAmount = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}