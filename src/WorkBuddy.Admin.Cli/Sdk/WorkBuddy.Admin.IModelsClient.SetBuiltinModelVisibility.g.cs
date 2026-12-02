#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// 设置内置模型可见范围<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 设置指定内置模型的可见范围（事务式先删后插）。<br/>
        /// Scope=all 时清空白名单、全员可见；Scope=specified 时以 userIds / groupIds 作为白名单写入。<br/>
        /// 也可用 oneidAliasIds 代替 userIds（二者互斥；空白项忽略后为空则视为未传，不触发互斥。且不能与 scope=all 同传）。命中的 WB userId 在 data.userIds 返回；全部未命中且没有 groupIds 时不改可见范围。<br/>
        /// 若目标模型 DB 中暂无配置记录，会自动创建一条 enabled 的记录后再写入白名单。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="modelId">
        /// Example: gpt-4o
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.CommonResponse> SetBuiltinModelVisibilityAsync(
            string enterpriseId,
            string modelId,

            global::WorkBuddy.Admin.SetBuiltinModelVisibilityRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 设置内置模型可见范围<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 设置指定内置模型的可见范围（事务式先删后插）。<br/>
        /// Scope=all 时清空白名单、全员可见；Scope=specified 时以 userIds / groupIds 作为白名单写入。<br/>
        /// 也可用 oneidAliasIds 代替 userIds（二者互斥；空白项忽略后为空则视为未传，不触发互斥。且不能与 scope=all 同传）。命中的 WB userId 在 data.userIds 返回；全部未命中且没有 groupIds 时不改可见范围。<br/>
        /// 若目标模型 DB 中暂无配置记录，会自动创建一条 enabled 的记录后再写入白名单。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="modelId">
        /// Example: gpt-4o
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.CommonResponse>> SetBuiltinModelVisibilityAsResponseAsync(
            string enterpriseId,
            string modelId,

            global::WorkBuddy.Admin.SetBuiltinModelVisibilityRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 设置内置模型可见范围<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 设置指定内置模型的可见范围（事务式先删后插）。<br/>
        /// Scope=all 时清空白名单、全员可见；Scope=specified 时以 userIds / groupIds 作为白名单写入。<br/>
        /// 也可用 oneidAliasIds 代替 userIds（二者互斥；空白项忽略后为空则视为未传，不触发互斥。且不能与 scope=all 同传）。命中的 WB userId 在 data.userIds 返回；全部未命中且没有 groupIds 时不改可见范围。<br/>
        /// 若目标模型 DB 中暂无配置记录，会自动创建一条 enabled 的记录后再写入白名单。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="modelId">
        /// Example: gpt-4o
        /// </param>
        /// <param name="scope">
        /// 可见范围：all=全员可见，specified=指定白名单<br/>
        /// Example: specified
        /// </param>
        /// <param name="userIds">
        /// 可见用户 UUID 列表（Scope=specified 时建议提供；单次最多 1000 条）
        /// </param>
        /// <param name="oneidAliasIds">
        /// OneID alias ID 列表（OneID 控制台「用户ID」列）。与 userIds、userNames 互斥。空白项会先被忽略，忽略后为空则视为未传，不触发互斥。命中后按 WorkBuddy userId 处理，出参 userId 为 WB 用户 UUID。换不出用户、或换出的人已不是本企业成员（如已移除）都算未命中，记入 invalidOneidAliasIds 或失败列表；全部未命中返回空结果，不会退化为全量。企业未接入 OneID 时返回业务码 10118。<br/>
        /// Example: [2e9ab64edad74b8caa31fa5272d7ab67]
        /// </param>
        /// <param name="groupIds">
        /// 可见部门 ID 列表（Scope=specified 时建议提供；单次最多 1000 条）
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.CommonResponse> SetBuiltinModelVisibilityAsync(
            string enterpriseId,
            string modelId,
            global::WorkBuddy.Admin.SetBuiltinModelVisibilityRequestScope scope,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? oneidAliasIds = default,
            global::System.Collections.Generic.IList<string>? groupIds = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}