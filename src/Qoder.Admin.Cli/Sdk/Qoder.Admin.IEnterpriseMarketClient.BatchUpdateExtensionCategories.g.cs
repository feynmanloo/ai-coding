#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 批量更新分类<br/>
        /// 批量修改分类名称和/或排序值。批量操作仅用于分类管理，不支持批量上传 ZIP。只修改传入项，未传入的分类不会被删除。<br/>
        /// `items` 为 1–1000 项，ID 不得重复，且不得包含系统分类 uncategorized；每项 `name` 与 `sortOrder` 至少提供一个。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BatchUpdateExtensionCategoriesResponse> BatchUpdateExtensionCategoriesAsync(
            string organizationId,

            global::Qoder.Admin.BatchUpdateExtensionCategoriesRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量更新分类<br/>
        /// 批量修改分类名称和/或排序值。批量操作仅用于分类管理，不支持批量上传 ZIP。只修改传入项，未传入的分类不会被删除。<br/>
        /// `items` 为 1–1000 项，ID 不得重复，且不得包含系统分类 uncategorized；每项 `name` 与 `sortOrder` 至少提供一个。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.BatchUpdateExtensionCategoriesResponse>> BatchUpdateExtensionCategoriesAsResponseAsync(
            string organizationId,

            global::Qoder.Admin.BatchUpdateExtensionCategoriesRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 批量更新分类<br/>
        /// 批量修改分类名称和/或排序值。批量操作仅用于分类管理，不支持批量上传 ZIP。只修改传入项，未传入的分类不会被删除。<br/>
        /// `items` 为 1–1000 项，ID 不得重复，且不得包含系统分类 uncategorized；每项 `name` 与 `sortOrder` 至少提供一个。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="items">
        /// 1–1000 项，ID 不得重复；只修改传入项。
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.BatchUpdateExtensionCategoriesResponse> BatchUpdateExtensionCategoriesAsync(
            string organizationId,
            global::System.Collections.Generic.IList<global::Qoder.Admin.MarketCategoryBatchUpdateItem> items,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}