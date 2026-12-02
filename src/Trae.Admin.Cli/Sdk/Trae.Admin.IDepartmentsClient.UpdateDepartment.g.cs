#nullable enable

namespace Trae.Admin
{
    public partial interface IDepartmentsClient
    {
        /// <summary>
        /// 更新单个部门的信息<br/>
        /// 更新单个普通部门的名称或其直属的父部门（移动部门）。`name` 与 `parent_department_id` 至少传一个。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **注意事项**<br/>
        /// - 单次请求仅支持更新一个部门的信息。<br/>
        /// - 根部门的信息无法通过本接口更新。<br/>
        /// - 移动部门后，仍须保证企业整体的部门树不超过 11 级层级上限。<br/>
        /// - 不能把部门移动到自身或其子部门之下。<br/>
        /// - 本页未记载乐观锁 `version` 请求参数或版本请求头；但错误码 30107（部门版本冲突）提示可能存在并发版本校验，遇到时请重新查询部门（`getDepartment` 返回 `version`）后重试。<br/>
        /// **相关错误码**：30100 部门不存在；30101 同一父部门下部门名称重复；30102 部门层级深度超过限制；30105 不能对根部门执行该操作；30106 不能将部门移动到自身或其子部门下；30107 部门版本冲突；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.UpdateDepartmentResponse> UpdateDepartmentAsync(
            string id,

            global::Trae.Admin.UpdateDepartmentRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新单个部门的信息<br/>
        /// 更新单个普通部门的名称或其直属的父部门（移动部门）。`name` 与 `parent_department_id` 至少传一个。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **注意事项**<br/>
        /// - 单次请求仅支持更新一个部门的信息。<br/>
        /// - 根部门的信息无法通过本接口更新。<br/>
        /// - 移动部门后，仍须保证企业整体的部门树不超过 11 级层级上限。<br/>
        /// - 不能把部门移动到自身或其子部门之下。<br/>
        /// - 本页未记载乐观锁 `version` 请求参数或版本请求头；但错误码 30107（部门版本冲突）提示可能存在并发版本校验，遇到时请重新查询部门（`getDepartment` 返回 `version`）后重试。<br/>
        /// **相关错误码**：30100 部门不存在；30101 同一父部门下部门名称重复；30102 部门层级深度超过限制；30105 不能对根部门执行该操作；30106 不能将部门移动到自身或其子部门下；30107 部门版本冲突；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.UpdateDepartmentResponse>> UpdateDepartmentAsResponseAsync(
            string id,

            global::Trae.Admin.UpdateDepartmentRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 更新单个部门的信息<br/>
        /// 更新单个普通部门的名称或其直属的父部门（移动部门）。`name` 与 `parent_department_id` 至少传一个。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **注意事项**<br/>
        /// - 单次请求仅支持更新一个部门的信息。<br/>
        /// - 根部门的信息无法通过本接口更新。<br/>
        /// - 移动部门后，仍须保证企业整体的部门树不超过 11 级层级上限。<br/>
        /// - 不能把部门移动到自身或其子部门之下。<br/>
        /// - 本页未记载乐观锁 `version` 请求参数或版本请求头；但错误码 30107（部门版本冲突）提示可能存在并发版本校验，遇到时请重新查询部门（`getDepartment` 返回 `version`）后重试。<br/>
        /// **相关错误码**：30100 部门不存在；30101 同一父部门下部门名称重复；30102 部门层级深度超过限制；30105 不能对根部门执行该操作；30106 不能将部门移动到自身或其子部门下；30107 部门版本冲突；30108 部门管理功能未开启；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name">
        /// 该部门的新名称。条件必填：与 `parent_department_id` 至少传一个。去除首尾空白后不能为空，最多 30 个 Unicode 字符。<br/>
        /// Example: 研发2部
        /// </param>
        /// <param name="parentDepartmentId">
        /// 该部门所属的新父部门的 ID。条件必填：与 `name` 至少传一个。`"0"` 或 `""` 表示移动到企业根部门下。不能把部门移动到自身或其子部门之下。<br/>
        /// Example: 10002
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.UpdateDepartmentResponse> UpdateDepartmentAsync(
            string id,
            string? name = default,
            string? parentDepartmentId = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}