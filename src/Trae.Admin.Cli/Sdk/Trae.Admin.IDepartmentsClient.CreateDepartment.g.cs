#nullable enable

namespace Trae.Admin
{
    public partial interface IDepartmentsClient
    {
        /// <summary>
        /// 为父部门创建子部门<br/>
        /// 在指定父部门下创建一个子部门。需要一次创建多个相互独立的部门时，使用「批量创建部门」接口（`batchCreateDepartments`）。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **相关限制**<br/>
        /// - 单次请求仅支持创建一个子部门。<br/>
        /// - 部门树最大深度为 11 级（含根部门）。<br/>
        /// - 企业部门总数上限为 10000。<br/>
        /// **相关错误码**：30100 父部门不存在；30101 同一父部门下部门名称重复；30102 部门层级深度超过限制；30108 部门管理功能未开启；30109 部门数量超过限制；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.CreateDepartmentResponse> CreateDepartmentAsync(

            global::Trae.Admin.CreateDepartmentRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 为父部门创建子部门<br/>
        /// 在指定父部门下创建一个子部门。需要一次创建多个相互独立的部门时，使用「批量创建部门」接口（`batchCreateDepartments`）。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **相关限制**<br/>
        /// - 单次请求仅支持创建一个子部门。<br/>
        /// - 部门树最大深度为 11 级（含根部门）。<br/>
        /// - 企业部门总数上限为 10000。<br/>
        /// **相关错误码**：30100 父部门不存在；30101 同一父部门下部门名称重复；30102 部门层级深度超过限制；30108 部门管理功能未开启；30109 部门数量超过限制；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.CreateDepartmentResponse>> CreateDepartmentAsResponseAsync(

            global::Trae.Admin.CreateDepartmentRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 为父部门创建子部门<br/>
        /// 在指定父部门下创建一个子部门。需要一次创建多个相互独立的部门时，使用「批量创建部门」接口（`batchCreateDepartments`）。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **相关限制**<br/>
        /// - 单次请求仅支持创建一个子部门。<br/>
        /// - 部门树最大深度为 11 级（含根部门）。<br/>
        /// - 企业部门总数上限为 10000。<br/>
        /// **相关错误码**：30100 父部门不存在；30101 同一父部门下部门名称重复；30102 部门层级深度超过限制；30108 部门管理功能未开启；30109 部门数量超过限制；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="parentDepartmentId">
        /// 父部门的 ID。省略、传 `"0"` 或空字符串表示直接在企业根部门下创建新部门。<br/>
        /// Example: 10001
        /// </param>
        /// <param name="name">
        /// 子部门名称。去除首尾空白后非空，最多 30 个 Unicode 字符；同一父部门下名称不能重复。<br/>
        /// Example: AI 组
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.CreateDepartmentResponse> CreateDepartmentAsync(
            string name,
            string? parentDepartmentId = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}