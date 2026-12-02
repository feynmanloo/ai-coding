#nullable enable

namespace Trae.Admin
{
    public partial interface IAuditClient
    {
        /// <summary>
        /// 获取 OpenAPI 调用日志<br/>
        /// 获取指定时间范围内企业的 OpenAPI 调用日志。响应 `data` 为分页格式 `{items, pagination}`。<br/>
        /// 所需权限：`audit`（原文如此；鉴权文档中 `audit:read` 的说明为「查询 OpenAPI 调用日志和管理员操作日志」，因此 `audit:read` 很可能同样适用）。<br/>
        /// 注意事项：时间跨度（`end_time - start_time`）最大为 90 天。
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 50
        /// </param>
        /// <param name="sourceIp"></param>
        /// <param name="apiPath"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.ListOpenApiLogsResponse> ListOpenApiLogsAsync(
            long startTime,
            long endTime,
            int? page = default,
            int? pageSize = default,
            string? sourceIp = default,
            string? apiPath = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取 OpenAPI 调用日志<br/>
        /// 获取指定时间范围内企业的 OpenAPI 调用日志。响应 `data` 为分页格式 `{items, pagination}`。<br/>
        /// 所需权限：`audit`（原文如此；鉴权文档中 `audit:read` 的说明为「查询 OpenAPI 调用日志和管理员操作日志」，因此 `audit:read` 很可能同样适用）。<br/>
        /// 注意事项：时间跨度（`end_time - start_time`）最大为 90 天。
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="page">
        /// Default Value: 1
        /// </param>
        /// <param name="pageSize">
        /// Default Value: 50
        /// </param>
        /// <param name="sourceIp"></param>
        /// <param name="apiPath"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.ListOpenApiLogsResponse>> ListOpenApiLogsAsResponseAsync(
            long startTime,
            long endTime,
            int? page = default,
            int? pageSize = default,
            string? sourceIp = default,
            string? apiPath = default,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}