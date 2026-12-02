#nullable enable

namespace Trae.Admin
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// 按会话 ID 查询用量明细<br/>
        /// 按会话 ID 查询指定会话的用量明细，每条明细附带用量发生时成员的直属部门。<br/>
        /// 所需权限：`statistics:read`。<br/>
        /// **注意事项**<br/>
        /// - 返回与指定 Session ID 匹配的 TRAE 内置模型和企业自定义模型的用量明细，模型来源以 `model_source` 为准。<br/>
        /// - 单次请求最多 100 个 Session ID，系统自动去重。<br/>
        /// - 会话 ID 可在 TRAE 企业版控制台 **用量管理** &gt; **用量明细** 中查看。<br/>
        /// - 文档未说明分页，响应 `data` 仅包含 `items`（无 `pagination`）。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.ListSessionUsageDetailsResponse> ListSessionUsageDetailsAsync(

            global::Trae.Admin.ListSessionUsageDetailsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 按会话 ID 查询用量明细<br/>
        /// 按会话 ID 查询指定会话的用量明细，每条明细附带用量发生时成员的直属部门。<br/>
        /// 所需权限：`statistics:read`。<br/>
        /// **注意事项**<br/>
        /// - 返回与指定 Session ID 匹配的 TRAE 内置模型和企业自定义模型的用量明细，模型来源以 `model_source` 为准。<br/>
        /// - 单次请求最多 100 个 Session ID，系统自动去重。<br/>
        /// - 会话 ID 可在 TRAE 企业版控制台 **用量管理** &gt; **用量明细** 中查看。<br/>
        /// - 文档未说明分页，响应 `data` 仅包含 `items`（无 `pagination`）。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.ListSessionUsageDetailsResponse>> ListSessionUsageDetailsAsResponseAsync(

            global::Trae.Admin.ListSessionUsageDetailsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 按会话 ID 查询用量明细<br/>
        /// 按会话 ID 查询指定会话的用量明细，每条明细附带用量发生时成员的直属部门。<br/>
        /// 所需权限：`statistics:read`。<br/>
        /// **注意事项**<br/>
        /// - 返回与指定 Session ID 匹配的 TRAE 内置模型和企业自定义模型的用量明细，模型来源以 `model_source` 为准。<br/>
        /// - 单次请求最多 100 个 Session ID，系统自动去重。<br/>
        /// - 会话 ID 可在 TRAE 企业版控制台 **用量管理** &gt; **用量明细** 中查看。<br/>
        /// - 文档未说明分页，响应 `data` 仅包含 `items`（无 `pagination`）。
        /// </summary>
        /// <param name="sessionIds">
        /// 待查询用量明细的会话 ID，最多 100 个，系统自动去重。可在控制台 **用量管理** &gt; **用量明细** 中查看。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.ListSessionUsageDetailsResponse> ListSessionUsageDetailsAsync(
            global::System.Collections.Generic.IList<string> sessionIds,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}