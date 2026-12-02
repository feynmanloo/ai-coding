#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface ILicenseClient
    {
        /// <summary>
        /// 批量授权用户 License<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 为指定用户批量分配 License，使其获得 CodeBuddy 插件的使用权限。<br/>
        /// 授权前会校验企业 License 额度，超额部分会被跳过并返回到 failedUserIds。<br/>
        /// 已授权过的用户会被识别并返回到 alreadyGrantedUserIds，不重复授权。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GrantLicenseMembersResponse2>> GrantLicenseMembersAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.GrantLicenseMembersRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量授权用户 License<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 为指定用户批量分配 License，使其获得 CodeBuddy 插件的使用权限。<br/>
        /// 授权前会校验企业 License 额度，超额部分会被跳过并返回到 failedUserIds。<br/>
        /// 已授权过的用户会被识别并返回到 alreadyGrantedUserIds，不重复授权。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GrantLicenseMembersResponse2>>> GrantLicenseMembersAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.GrantLicenseMembersRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量授权用户 License<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v4.20 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v4.20 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v4.20 起支持 | 私有化域名 |<br/>
        /// 为指定用户批量分配 License，使其获得 CodeBuddy 插件的使用权限。<br/>
        /// 授权前会校验企业 License 额度，超额部分会被跳过并返回到 failedUserIds。<br/>
        /// 已授权过的用户会被识别并返回到 alreadyGrantedUserIds，不重复授权。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="userIds">
        /// 用户 UUID 列表（与 userNames 二选一必填，单次最多 200 个）<br/>
        /// Example: [b1c2d3e4-f5a6-7890-bcde-f01234567890]
        /// </param>
        /// <param name="userNames">
        /// 用户名列表（与 userIds 二选一必填）<br/>
        /// Example: [zhangsan]
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GrantLicenseMembersResponse2>> GrantLicenseMembersAsync(
            string enterpriseId,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? userNames = default,
            global::System.Collections.Generic.IList<string>? oneidAliasIds = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}