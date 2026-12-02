#nullable enable

namespace Trae.Admin
{
    public partial interface IDepartmentsClient
    {
        /// <summary>
        /// 按关键字搜索部门<br/>
        /// 按关键字搜索企业内的部门，适用于根据部门名称或完整路径快速定位部门。支持不区分大小写的模糊匹配。<br/>
        /// **所需权限**：`departments:read`<br/>
        /// **注意事项**<br/>
        /// - `keyword` 最长 64 个 Unicode 字符；非空值按部门名称和完整路径做不区分大小写的模糊匹配。<br/>
        /// - `keyword=`（显式空字符串）请求成功并返回空列表。<br/>
        /// **相关错误码**：30108 部门管理功能未开启。
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.SearchDepartmentsResponse> SearchDepartmentsAsync(
            string keyword,
            int? page = default,
            int? pageSize = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 按关键字搜索部门<br/>
        /// 按关键字搜索企业内的部门，适用于根据部门名称或完整路径快速定位部门。支持不区分大小写的模糊匹配。<br/>
        /// **所需权限**：`departments:read`<br/>
        /// **注意事项**<br/>
        /// - `keyword` 最长 64 个 Unicode 字符；非空值按部门名称和完整路径做不区分大小写的模糊匹配。<br/>
        /// - `keyword=`（显式空字符串）请求成功并返回空列表。<br/>
        /// **相关错误码**：30108 部门管理功能未开启。
        /// </summary>
        /// <param name="keyword"></param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.SearchDepartmentsResponse>> SearchDepartmentsAsResponseAsync(
            string keyword,
            int? page = default,
            int? pageSize = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}