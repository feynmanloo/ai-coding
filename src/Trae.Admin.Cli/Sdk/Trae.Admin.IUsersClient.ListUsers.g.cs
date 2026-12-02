#nullable enable

namespace Trae.Admin
{
    public partial interface IUsersClient
    {
        /// <summary>
        /// 获取成员列表<br/>
        /// 分页获取企业成员列表，可按部门与账号类型过滤。响应 `data` 为分页格式 `{items, pagination}`。<br/>
        /// 所需权限：`users:read`。<br/>
        /// 相关错误码：`30100` 部门不存在；`30108` 部门管理功能未开启。
        /// </summary>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="accountType"></param>
        /// <param name="departmentId"></param>
        /// <param name="includeSubtree">
        /// Default Value: true
        /// </param>
        /// <param name="includeRemoved">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.ListUsersResponse> ListUsersAsync(
            int? page = default,
            int? pageSize = default,
            int? accountType = default,
            string? departmentId = default,
            bool? includeSubtree = default,
            bool? includeRemoved = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取成员列表<br/>
        /// 分页获取企业成员列表，可按部门与账号类型过滤。响应 `data` 为分页格式 `{items, pagination}`。<br/>
        /// 所需权限：`users:read`。<br/>
        /// 相关错误码：`30100` 部门不存在；`30108` 部门管理功能未开启。
        /// </summary>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="accountType"></param>
        /// <param name="departmentId"></param>
        /// <param name="includeSubtree">
        /// Default Value: true
        /// </param>
        /// <param name="includeRemoved">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.ListUsersResponse>> ListUsersAsResponseAsync(
            int? page = default,
            int? pageSize = default,
            int? accountType = default,
            string? departmentId = default,
            bool? includeSubtree = default,
            bool? includeRemoved = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}