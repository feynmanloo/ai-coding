#nullable enable

namespace Trae.Admin
{
    public partial interface IDepartmentsClient
    {
        /// <summary>
        /// 批量删除部门<br/>
        /// 批量删除部门，适用于清理组织结构等场景。注意：本接口为 **带 JSON 请求体的 DELETE** 请求。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **注意事项**<br/>
        /// - 单次请求最多传入 100 个部门 ID。重复的部门 ID 会自动去重。<br/>
        /// - 仅可删除没有子部门且没有直属成员的部门。<br/>
        /// - 根部门无法删除。<br/>
        /// 文档未说明批量删除是否部分成功（响应仅包含 `success` 布尔值），应以 `code` 与 `data.success` 共同判断结果。<br/>
        /// **相关错误码**：30100 部门不存在；30103 部门下存在子部门，无法删除；30104 部门下存在成员，无法删除；30105 不能对根部门执行该操作；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.BatchDeleteDepartmentsResponse> BatchDeleteDepartmentsAsync(

            global::Trae.Admin.BatchDeleteDepartmentsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量删除部门<br/>
        /// 批量删除部门，适用于清理组织结构等场景。注意：本接口为 **带 JSON 请求体的 DELETE** 请求。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **注意事项**<br/>
        /// - 单次请求最多传入 100 个部门 ID。重复的部门 ID 会自动去重。<br/>
        /// - 仅可删除没有子部门且没有直属成员的部门。<br/>
        /// - 根部门无法删除。<br/>
        /// 文档未说明批量删除是否部分成功（响应仅包含 `success` 布尔值），应以 `code` 与 `data.success` 共同判断结果。<br/>
        /// **相关错误码**：30100 部门不存在；30103 部门下存在子部门，无法删除；30104 部门下存在成员，无法删除；30105 不能对根部门执行该操作；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.BatchDeleteDepartmentsResponse>> BatchDeleteDepartmentsAsResponseAsync(

            global::Trae.Admin.BatchDeleteDepartmentsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量删除部门<br/>
        /// 批量删除部门，适用于清理组织结构等场景。注意：本接口为 **带 JSON 请求体的 DELETE** 请求。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **注意事项**<br/>
        /// - 单次请求最多传入 100 个部门 ID。重复的部门 ID 会自动去重。<br/>
        /// - 仅可删除没有子部门且没有直属成员的部门。<br/>
        /// - 根部门无法删除。<br/>
        /// 文档未说明批量删除是否部分成功（响应仅包含 `success` 布尔值），应以 `code` 与 `data.success` 共同判断结果。<br/>
        /// **相关错误码**：30100 部门不存在；30103 部门下存在子部门，无法删除；30104 部门下存在成员，无法删除；30105 不能对根部门执行该操作；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="departmentIds">
        /// 待删除的部门 ID 列表，1 至 100 个。重复 ID 会自动去重。<br/>
        /// Example: [10001, 10002]
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.BatchDeleteDepartmentsResponse> BatchDeleteDepartmentsAsync(
            global::System.Collections.Generic.IList<string> departmentIds,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}