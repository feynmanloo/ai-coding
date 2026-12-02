#nullable enable

namespace Qoder.Admin
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// 创建服务账号<br/>
        /// 创建服务账号。服务账号供应用和服务调用 Qoder，不对应组织成员，也不占用成员席位。使用组织 API Key 认证；组织需开通服务账号能力（否则返回 `403 OrganizationPlanCapabilityForbidden`）。<br/>
        /// - `name` 去除首尾空白后长度为 1 至 100，同一组织内唯一（冲突返回 `409 ServiceAccountNameAlreadyExists`）。<br/>
        /// - `limitAmount` 省略时默认 `-1`（不设置独立上限）；`0` 冻结新增 Credits 消耗；大于 `0` 为当前账期最多可使用的 Credits。非法值返回 `400 ServiceAccountLimitAmountInvalid`。<br/>
        /// - 同一组织默认最多拥有 100 个有效服务账号，实际限额以组织配置为准。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ServiceAccount> CreateServiceAccountAsync(
            string organizationId,

            global::Qoder.Admin.CreateServiceAccountRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建服务账号<br/>
        /// 创建服务账号。服务账号供应用和服务调用 Qoder，不对应组织成员，也不占用成员席位。使用组织 API Key 认证；组织需开通服务账号能力（否则返回 `403 OrganizationPlanCapabilityForbidden`）。<br/>
        /// - `name` 去除首尾空白后长度为 1 至 100，同一组织内唯一（冲突返回 `409 ServiceAccountNameAlreadyExists`）。<br/>
        /// - `limitAmount` 省略时默认 `-1`（不设置独立上限）；`0` 冻结新增 Credits 消耗；大于 `0` 为当前账期最多可使用的 Credits。非法值返回 `400 ServiceAccountLimitAmountInvalid`。<br/>
        /// - 同一组织默认最多拥有 100 个有效服务账号，实际限额以组织配置为准。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ServiceAccount>> CreateServiceAccountAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.CreateServiceAccountRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建服务账号<br/>
        /// 创建服务账号。服务账号供应用和服务调用 Qoder，不对应组织成员，也不占用成员席位。使用组织 API Key 认证；组织需开通服务账号能力（否则返回 `403 OrganizationPlanCapabilityForbidden`）。<br/>
        /// - `name` 去除首尾空白后长度为 1 至 100，同一组织内唯一（冲突返回 `409 ServiceAccountNameAlreadyExists`）。<br/>
        /// - `limitAmount` 省略时默认 `-1`（不设置独立上限）；`0` 冻结新增 Credits 消耗；大于 `0` 为当前账期最多可使用的 Credits。非法值返回 `400 ServiceAccountLimitAmountInvalid`。<br/>
        /// - 同一组织默认最多拥有 100 个有效服务账号，实际限额以组织配置为准。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="name">
        /// 去除首尾空白后长度为 1 至 100；同一组织内唯一。
        /// </param>
        /// <param name="description">
        /// 去除首尾空白后最长 500 个字符。
        /// </param>
        /// <param name="limitAmount">
        /// `-1` 或有限的非负数；默认 `-1`。`-1` 不设置独立上限，`0` 冻结，大于 `0` 为当前账期 Credits 上限。<br/>
        /// Default Value: -1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ServiceAccount> CreateServiceAccountAsync(
            string organizationId,
            string name,
            string? description = default,
            double? limitAmount = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}