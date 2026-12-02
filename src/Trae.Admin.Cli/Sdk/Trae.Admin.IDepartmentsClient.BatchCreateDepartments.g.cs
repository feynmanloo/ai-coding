#nullable enable

namespace Trae.Admin
{
    public partial interface IDepartmentsClient
    {
        /// <summary>
        /// 批量创建部门<br/>
        /// 批量创建多个相互独立的部门。同一批请求中的部门不能互相作为父子级部门；如需创建多层部门树，需按层级分批调用接口。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **注意事项**<br/>
        /// - 单次请求最多创建 100 个部门。<br/>
        /// - 单次请求中，创建的部门之间相互独立，不存在父子级关系。若需要创建有层级依赖关系的部门树，需分批多次调用此接口。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，**不代表所有部门均成功创建**，需根据 `data.success_items` 和 `data.failed_items` 判断逐项结果（`failed_items[].code` 为逐项错误码，如 30101 名称重复）。<br/>
        /// - 每个条目的父部门必须在本次请求开始前已存在。同一批请求中，后续条目不能引用前面新建的部门作为父部门，否则该项失败。<br/>
        /// **相关错误码**（整体或逐项）：30100 父部门不存在；30101 同一父部门下部门名称重复；30102 部门层级深度超过限制；30108 部门管理功能未开启；30109 部门数量超过限制；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.BatchCreateDepartmentsResponse> BatchCreateDepartmentsAsync(

            global::Trae.Admin.BatchCreateDepartmentsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量创建部门<br/>
        /// 批量创建多个相互独立的部门。同一批请求中的部门不能互相作为父子级部门；如需创建多层部门树，需按层级分批调用接口。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **注意事项**<br/>
        /// - 单次请求最多创建 100 个部门。<br/>
        /// - 单次请求中，创建的部门之间相互独立，不存在父子级关系。若需要创建有层级依赖关系的部门树，需分批多次调用此接口。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，**不代表所有部门均成功创建**，需根据 `data.success_items` 和 `data.failed_items` 判断逐项结果（`failed_items[].code` 为逐项错误码，如 30101 名称重复）。<br/>
        /// - 每个条目的父部门必须在本次请求开始前已存在。同一批请求中，后续条目不能引用前面新建的部门作为父部门，否则该项失败。<br/>
        /// **相关错误码**（整体或逐项）：30100 父部门不存在；30101 同一父部门下部门名称重复；30102 部门层级深度超过限制；30108 部门管理功能未开启；30109 部门数量超过限制；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Trae.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.AutoSDKHttpResponse<global::Trae.Admin.BatchCreateDepartmentsResponse>> BatchCreateDepartmentsAsResponseAsync(

            global::Trae.Admin.BatchCreateDepartmentsRequest request,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量创建部门<br/>
        /// 批量创建多个相互独立的部门。同一批请求中的部门不能互相作为父子级部门；如需创建多层部门树，需按层级分批调用接口。<br/>
        /// **所需权限**：`departments:write`<br/>
        /// **注意事项**<br/>
        /// - 单次请求最多创建 100 个部门。<br/>
        /// - 单次请求中，创建的部门之间相互独立，不存在父子级关系。若需要创建有层级依赖关系的部门树，需分批多次调用此接口。<br/>
        /// - **支持批量部分成功**：顶层 `code=0` 仅表示请求处理完成，**不代表所有部门均成功创建**，需根据 `data.success_items` 和 `data.failed_items` 判断逐项结果（`failed_items[].code` 为逐项错误码，如 30101 名称重复）。<br/>
        /// - 每个条目的父部门必须在本次请求开始前已存在。同一批请求中，后续条目不能引用前面新建的部门作为父部门，否则该项失败。<br/>
        /// **相关错误码**（整体或逐项）：30100 父部门不存在；30101 同一父部门下部门名称重复；30102 部门层级深度超过限制；30108 部门管理功能未开启；30109 部门数量超过限制；30110 跨租户操作被禁止。
        /// </summary>
        /// <param name="departments">
        /// 待创建部门，1 至 100 个。条目之间相互独立，不能互为父子。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Trae.Admin.BatchCreateDepartmentsResponse> BatchCreateDepartmentsAsync(
            global::System.Collections.Generic.IList<global::Trae.Admin.BatchCreateDepartmentsItem> departments,
            global::Trae.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}