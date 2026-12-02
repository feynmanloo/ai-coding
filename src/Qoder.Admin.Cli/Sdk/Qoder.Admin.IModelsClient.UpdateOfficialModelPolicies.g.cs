#nullable enable

namespace Qoder.Admin
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// 批量更新模型策略<br/>
        /// 更新请求中列出的档位或新模型的可见范围，未列出的目标保持不变。每个列出的目标按请求内容整体替换其 `scope` 和名单。适用版本：Enterprise。仅支持 Organization API Key。<br/>
        /// - `level` 或 `modelKey` 必须存在于「列出模型」返回的对应场景中，二者必须且只能提供一个。<br/>
        /// - 同一请求中不得重复更新同一目标。<br/>
        /// - 字符串字段会去除首尾空格；`groupIds` 会丢弃空字符串并去重后再校验。每个群组都必须属于当前组织（手动群组和 SCIM 同步群组均可）。<br/>
        /// - 每项只接受 `scenarioType`、`level`、`modelKey`、`scope`、`groupIds` 5 个字段；从列出接口响应复制条目时请删除 `displayName` 并补上 `scenarioType`。<br/>
        /// - `scope` 与 `groupIds` 约束：`group`、`exclude_group` 时至少 1 项；`all`、`none` 时省略或传 `[]`。<br/>
        /// - 响应中的 `policies` 与请求顺序一致，每项包含 `scenarioType`、`level` 或 `modelKey`、`scope` 和去重后的 `groupIds`，不包含 `displayName`。<br/>
        /// - 服务端先校验整批请求，任一项失败则返回 `400 BadRequest`，不写入任何数据。校验通过后的写入**不是单一事务**：返回 `5xx` 或请求超时时，部分目标可能已经生效。按目标整体替换，重复提交同一请求结果相同；重试前请先调用「列出模型」确认现状。<br/>
        /// - 组织未开通模型策略能力时返回 403 `OrganizationPlanCapabilityForbidden`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.UpdateOfficialModelPoliciesResponse> UpdateOfficialModelPoliciesAsync(
            string organizationId,

            global::Qoder.Admin.UpdateOfficialModelPoliciesRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量更新模型策略<br/>
        /// 更新请求中列出的档位或新模型的可见范围，未列出的目标保持不变。每个列出的目标按请求内容整体替换其 `scope` 和名单。适用版本：Enterprise。仅支持 Organization API Key。<br/>
        /// - `level` 或 `modelKey` 必须存在于「列出模型」返回的对应场景中，二者必须且只能提供一个。<br/>
        /// - 同一请求中不得重复更新同一目标。<br/>
        /// - 字符串字段会去除首尾空格；`groupIds` 会丢弃空字符串并去重后再校验。每个群组都必须属于当前组织（手动群组和 SCIM 同步群组均可）。<br/>
        /// - 每项只接受 `scenarioType`、`level`、`modelKey`、`scope`、`groupIds` 5 个字段；从列出接口响应复制条目时请删除 `displayName` 并补上 `scenarioType`。<br/>
        /// - `scope` 与 `groupIds` 约束：`group`、`exclude_group` 时至少 1 项；`all`、`none` 时省略或传 `[]`。<br/>
        /// - 响应中的 `policies` 与请求顺序一致，每项包含 `scenarioType`、`level` 或 `modelKey`、`scope` 和去重后的 `groupIds`，不包含 `displayName`。<br/>
        /// - 服务端先校验整批请求，任一项失败则返回 `400 BadRequest`，不写入任何数据。校验通过后的写入**不是单一事务**：返回 `5xx` 或请求超时时，部分目标可能已经生效。按目标整体替换，重复提交同一请求结果相同；重试前请先调用「列出模型」确认现状。<br/>
        /// - 组织未开通模型策略能力时返回 403 `OrganizationPlanCapabilityForbidden`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.UpdateOfficialModelPoliciesResponse>> UpdateOfficialModelPoliciesAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.UpdateOfficialModelPoliciesRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量更新模型策略<br/>
        /// 更新请求中列出的档位或新模型的可见范围，未列出的目标保持不变。每个列出的目标按请求内容整体替换其 `scope` 和名单。适用版本：Enterprise。仅支持 Organization API Key。<br/>
        /// - `level` 或 `modelKey` 必须存在于「列出模型」返回的对应场景中，二者必须且只能提供一个。<br/>
        /// - 同一请求中不得重复更新同一目标。<br/>
        /// - 字符串字段会去除首尾空格；`groupIds` 会丢弃空字符串并去重后再校验。每个群组都必须属于当前组织（手动群组和 SCIM 同步群组均可）。<br/>
        /// - 每项只接受 `scenarioType`、`level`、`modelKey`、`scope`、`groupIds` 5 个字段；从列出接口响应复制条目时请删除 `displayName` 并补上 `scenarioType`。<br/>
        /// - `scope` 与 `groupIds` 约束：`group`、`exclude_group` 时至少 1 项；`all`、`none` 时省略或传 `[]`。<br/>
        /// - 响应中的 `policies` 与请求顺序一致，每项包含 `scenarioType`、`level` 或 `modelKey`、`scope` 和去重后的 `groupIds`，不包含 `displayName`。<br/>
        /// - 服务端先校验整批请求，任一项失败则返回 `400 BadRequest`，不写入任何数据。校验通过后的写入**不是单一事务**：返回 `5xx` 或请求超时时，部分目标可能已经生效。按目标整体替换，重复提交同一请求结果相同；重试前请先调用「列出模型」确认现状。<br/>
        /// - 组织未开通模型策略能力时返回 403 `OrganizationPlanCapabilityForbidden`。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="policies">
        /// 待更新的策略列表，1–100 项；同一请求中不得重复更新同一目标。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.UpdateOfficialModelPoliciesResponse> UpdateOfficialModelPoliciesAsync(
            string organizationId,
            global::System.Collections.Generic.IList<global::Qoder.Admin.ModelPolicyUpdate> policies,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}