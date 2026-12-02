#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 调整部门下所有成员额度<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 调整指定部门下所有成员的额度配置。若部门不存在或部门下无成员，<br/>
        /// 返回 affectedCount=0，不会报错。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="departmentId">
        /// Example: dept_001
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaResponse2>> UpdateUsageDepartmentQuotaAsync(
            string enterpriseId,
            string departmentId,

            global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 调整部门下所有成员额度<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 调整指定部门下所有成员的额度配置。若部门不存在或部门下无成员，<br/>
        /// 返回 affectedCount=0，不会报错。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="departmentId">
        /// Example: dept_001
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaResponse2>>> UpdateUsageDepartmentQuotaAsResponseAsync(
            string enterpriseId,
            string departmentId,

            global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 调整部门下所有成员额度<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 调整指定部门下所有成员的额度配置。若部门不存在或部门下无成员，<br/>
        /// 返回 affectedCount=0，不会报错。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="departmentId">
        /// Example: dept_001
        /// </param>
        /// <param name="limitType">
        /// 限量类型：limited（有限量）、unlimited（不限量）<br/>
        /// Example: limited
        /// </param>
        /// <param name="newLimit">
        /// 新限量值（Credits），limitType=limited 时必填，取值范围 1 ~ 999999999（如需不限量请设置 limitType=unlimited）<br/>
        /// Example: 3000
        /// </param>
        /// <param name="cycleType">
        /// 周期类型，默认 MONTHLY（可不传）<br/>
        /// Example: MONTHLY
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaResponse2>> UpdateUsageDepartmentQuotaAsync(
            string enterpriseId,
            string departmentId,
            global::WorkBuddy.Admin.UpdateUsageDepartmentQuotaRequestLimitType limitType,
            long? newLimit = default,
            string? cycleType = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}