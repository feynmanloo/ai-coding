#nullable enable

namespace Trae.Admin
{
    public partial interface IDepartmentsClient
    {
        /// <summary>
        /// 获取单个部门的信息<br/>
        /// 获取单个指定部门的详细信息，适用于展示部门详情、编辑部门前校验数据或获取最新版本号。<br/>
        /// **所需权限**：`departments:read`<br/>
        /// **注意事项**<br/>
        /// - 本接口不支持使用根别名 `"0"` 查询根部门的信息。如需获取根部门信息，调用「批量获取多个部门的信息」接口（`batchGetDepartments`）。<br/>
        /// - 原文将 `id` 列在「查询参数」表中，但请求地址与示例均为路径参数 `/openapi/v1/departments/{id}`，此处按路径参数建模。<br/>
        /// - 响应示例中还包含 `sort_order`、`ctime`、`mtime`、`version` 字段，但参数表未说明，已按可选字段建模。<br/>
        /// **相关错误码**：30100 部门不存在；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.GetDepartmentResponse> GetDepartmentAsync(
            string id,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取单个部门的信息<br/>
        /// 获取单个指定部门的详细信息，适用于展示部门详情、编辑部门前校验数据或获取最新版本号。<br/>
        /// **所需权限**：`departments:read`<br/>
        /// **注意事项**<br/>
        /// - 本接口不支持使用根别名 `"0"` 查询根部门的信息。如需获取根部门信息，调用「批量获取多个部门的信息」接口（`batchGetDepartments`）。<br/>
        /// - 原文将 `id` 列在「查询参数」表中，但请求地址与示例均为路径参数 `/openapi/v1/departments/{id}`，此处按路径参数建模。<br/>
        /// - 响应示例中还包含 `sort_order`、`ctime`、`mtime`、`version` 字段，但参数表未说明，已按可选字段建模。<br/>
        /// **相关错误码**：30100 部门不存在；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.GetDepartmentResponse>> GetDepartmentAsResponseAsync(
            string id,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}