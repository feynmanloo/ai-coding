#nullable enable

namespace Trae.Admin
{
    public partial interface IDepartmentsClient
    {
        /// <summary>
        /// 获取单个父部门下的子部门<br/>
        /// 获取单个父部门下的子部门，适用于浏览组织结构、展开部门树或同步局部部门数据。可选择只返回直属的一级子部门，或所有后代部门（`recursive=true`）。<br/>
        /// **所需权限**：`departments:read`<br/>
        /// **注意事项**<br/>
        /// - 路径参数 `id` 传 `"0"` 表示企业根部门。<br/>
        /// - 递归查询时，更深层级子部门的 `parent_department_id` 为其真实父部门 ID，可能不等于请求路径中的 `id`。<br/>
        /// **相关错误码**：30100 部门不存在；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="recursive">
        /// Default Value: false
        /// </param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.ListChildDepartmentsResponse> ListChildDepartmentsAsync(
            string id,
            bool? recursive = default,
            int? page = default,
            int? pageSize = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取单个父部门下的子部门<br/>
        /// 获取单个父部门下的子部门，适用于浏览组织结构、展开部门树或同步局部部门数据。可选择只返回直属的一级子部门，或所有后代部门（`recursive=true`）。<br/>
        /// **所需权限**：`departments:read`<br/>
        /// **注意事项**<br/>
        /// - 路径参数 `id` 传 `"0"` 表示企业根部门。<br/>
        /// - 递归查询时，更深层级子部门的 `parent_department_id` 为其真实父部门 ID，可能不等于请求路径中的 `id`。<br/>
        /// **相关错误码**：30100 部门不存在；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="recursive">
        /// Default Value: false
        /// </param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.ListChildDepartmentsResponse>> ListChildDepartmentsAsResponseAsync(
            string id,
            bool? recursive = default,
            int? page = default,
            int? pageSize = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}