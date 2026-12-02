#nullable enable

namespace Qoder.Admin
{
    public partial interface IServiceAccountsClient
    {
        /// <summary>
        /// 列出服务账号<br/>
        /// 分页列出服务账号，并返回所选账期的 Credits 用量与上限（服务账号 API 与用量 API「按账期列出服务账号」两处文档描述同一接口，此处为两者参数与字段的并集）。使用组织 API Key 认证；组织需开通服务账号能力。<br/>
        /// - 未指定 `periodStart` 和 `periodEnd` 时，自动选择账期列表（`GET .../service-accounts/usage/periods`）中的最新一项，与管理控制台一致。如果账期列表为空，则返回账号列表、当前限额及当前账期用量，不返回 `selectedPeriod`。<br/>
        /// - `periodStart`/`periodEnd` 必须同时提供，且必须对应该组织已有的服务账号账期（原样回传账期列表中的边界，保留小数秒）；仅用于选择账期，不支持任意时间范围汇总。<br/>
        /// - 选定账期后，未传 `status` 时返回当前有效账号，以及该账期有正用量的已归档账号；指定 `status=archived` 也仅返回该账期有正用量的已归档账号。账号名称、描述和状态为当前值，不是历史快照。<br/>
        /// - `usedAmount`、`limitAmount` 为所选账期的值；历史限额缺失时 `limitAmount` 返回 `-1`。用量异步累计，可能存在短暂延迟；单个服务账号用量可能超过所设上限。此接口不替代账单结算。<br/>
        /// - 使用 `nextToken` 翻页时，保持账期、状态、关键字和 `maxResults` 不变；第一页未指定账期时，后续页请显式携带 `selectedPeriod` 中的两个边界。<br/>
        /// - 无数据时返回空数组；最后一页不返回 `nextToken`。<br/>
        /// - 仅提供一个账期边界、时间格式错误、结束时间不晚于开始时间，或账期不存在时，返回 `400 Bad Request`。<br/>
        /// - 文档差异：`periodStart`/`periodEnd` 与 `selectedPeriod` 仅在用量 API 页面列出（服务账号 API 页面仅在正文中提及）；`keyword` 不区分大小写、去除首尾空白的说明仅见服务账号 API 页面；服务账号 API 页面响应示例为完整服务账号对象，用量 API 页面示例仅展示账期用量相关字段。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="periodStart"></param>
        /// <param name="periodEnd"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.ListServiceAccountsResponse> ListServiceAccountsAsync(
            string organizationId,
            global::System.DateTime? periodStart = default,
            global::System.DateTime? periodEnd = default,
            global::Qoder.Admin.ListServiceAccountsStatus? status = default,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 列出服务账号<br/>
        /// 分页列出服务账号，并返回所选账期的 Credits 用量与上限（服务账号 API 与用量 API「按账期列出服务账号」两处文档描述同一接口，此处为两者参数与字段的并集）。使用组织 API Key 认证；组织需开通服务账号能力。<br/>
        /// - 未指定 `periodStart` 和 `periodEnd` 时，自动选择账期列表（`GET .../service-accounts/usage/periods`）中的最新一项，与管理控制台一致。如果账期列表为空，则返回账号列表、当前限额及当前账期用量，不返回 `selectedPeriod`。<br/>
        /// - `periodStart`/`periodEnd` 必须同时提供，且必须对应该组织已有的服务账号账期（原样回传账期列表中的边界，保留小数秒）；仅用于选择账期，不支持任意时间范围汇总。<br/>
        /// - 选定账期后，未传 `status` 时返回当前有效账号，以及该账期有正用量的已归档账号；指定 `status=archived` 也仅返回该账期有正用量的已归档账号。账号名称、描述和状态为当前值，不是历史快照。<br/>
        /// - `usedAmount`、`limitAmount` 为所选账期的值；历史限额缺失时 `limitAmount` 返回 `-1`。用量异步累计，可能存在短暂延迟；单个服务账号用量可能超过所设上限。此接口不替代账单结算。<br/>
        /// - 使用 `nextToken` 翻页时，保持账期、状态、关键字和 `maxResults` 不变；第一页未指定账期时，后续页请显式携带 `selectedPeriod` 中的两个边界。<br/>
        /// - 无数据时返回空数组；最后一页不返回 `nextToken`。<br/>
        /// - 仅提供一个账期边界、时间格式错误、结束时间不晚于开始时间，或账期不存在时，返回 `400 Bad Request`。<br/>
        /// - 文档差异：`periodStart`/`periodEnd` 与 `selectedPeriod` 仅在用量 API 页面列出（服务账号 API 页面仅在正文中提及）；`keyword` 不区分大小写、去除首尾空白的说明仅见服务账号 API 页面；服务账号 API 页面响应示例为完整服务账号对象，用量 API 页面示例仅展示账期用量相关字段。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="periodStart"></param>
        /// <param name="periodEnd"></param>
        /// <param name="status"></param>
        /// <param name="keyword"></param>
        /// <param name="maxResults">
        /// Default Value: 20
        /// </param>
        /// <param name="nextToken"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.ListServiceAccountsResponse>> ListServiceAccountsAsResponseAsync(
            string organizationId,
            global::System.DateTime? periodStart = default,
            global::System.DateTime? periodEnd = default,
            global::Qoder.Admin.ListServiceAccountsStatus? status = default,
            string? keyword = default,
            int? maxResults = default,
            string? nextToken = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}