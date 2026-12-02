#nullable enable

namespace Trae.Admin
{
    public partial interface IDepartmentsClient
    {
        /// <summary>
        /// 批量获取多个部门的信息<br/>
        /// 按部门 ID 批量获取多个部门的信息。`"0"` 表示当前企业的根部门（获取根部门信息需使用本接口）。<br/>
        /// **所需权限**：`departments:read`<br/>
        /// **注意事项**<br/>
        /// - 若在请求中传入重复的部门 ID，系统会自动去重，并仅在 `items` 中返回一次该部门的信息。<br/>
        /// - 未找到或不属于当前企业的部门不会导致整体失败，而是在 `data.not_found_department_ids` 中返回（原始传入值）。<br/>
        /// **相关错误码**：30108 部门管理功能未开启。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.BatchGetDepartmentsResponse> BatchGetDepartmentsAsync(

            global::Trae.Admin.BatchGetDepartmentsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量获取多个部门的信息<br/>
        /// 按部门 ID 批量获取多个部门的信息。`"0"` 表示当前企业的根部门（获取根部门信息需使用本接口）。<br/>
        /// **所需权限**：`departments:read`<br/>
        /// **注意事项**<br/>
        /// - 若在请求中传入重复的部门 ID，系统会自动去重，并仅在 `items` 中返回一次该部门的信息。<br/>
        /// - 未找到或不属于当前企业的部门不会导致整体失败，而是在 `data.not_found_department_ids` 中返回（原始传入值）。<br/>
        /// **相关错误码**：30108 部门管理功能未开启。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.BatchGetDepartmentsResponse>> BatchGetDepartmentsAsResponseAsync(

            global::Trae.Admin.BatchGetDepartmentsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量获取多个部门的信息<br/>
        /// 按部门 ID 批量获取多个部门的信息。`"0"` 表示当前企业的根部门（获取根部门信息需使用本接口）。<br/>
        /// **所需权限**：`departments:read`<br/>
        /// **注意事项**<br/>
        /// - 若在请求中传入重复的部门 ID，系统会自动去重，并仅在 `items` 中返回一次该部门的信息。<br/>
        /// - 未找到或不属于当前企业的部门不会导致整体失败，而是在 `data.not_found_department_ids` 中返回（原始传入值）。<br/>
        /// **相关错误码**：30108 部门管理功能未开启。
        /// </summary>
        /// <param name="departmentIds">
        /// 部门 ID 列表，1 至 100 个。`"0"` 表示当前企业的根部门。重复 ID 会自动去重。<br/>
        /// Example: [0, 20001, 99999]
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.BatchGetDepartmentsResponse> BatchGetDepartmentsAsync(
            global::System.Collections.Generic.IList<string> departmentIds,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}