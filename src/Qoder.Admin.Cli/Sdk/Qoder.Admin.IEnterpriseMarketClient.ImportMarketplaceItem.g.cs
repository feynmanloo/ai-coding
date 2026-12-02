#nullable enable

namespace Qoder.Admin
{
    public partial interface IEnterpriseMarketClient
    {
        /// <summary>
        /// 导入公共市场内容<br/>
        /// 将一个公共市场内容导入到目标集合（每次导入一个内容）。公共源作品不变。<br/>
        /// - `onConflict=overwrite` 可能创建新的企业内容ID，不继承旧副本下发策略，默认 `scope=none`；覆盖导入不是整体原子回滚。<br/>
        /// - 失败或超时后先查询集合确认实际结果，再决定是否重试。<br/>
        /// - 错误：同名冲突 409/AlreadyExists；来源不存在 404/NotFound；类型不匹配、已下架或解析失败 400/BadRequest；依赖失败 503/DEPENDENCY_UNAVAILABLE。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketImportResult> ImportMarketplaceItemAsync(
            string organizationId,
            string collectionId,

            global::Qoder.Admin.ImportMarketplaceItemRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 导入公共市场内容<br/>
        /// 将一个公共市场内容导入到目标集合（每次导入一个内容）。公共源作品不变。<br/>
        /// - `onConflict=overwrite` 可能创建新的企业内容ID，不继承旧副本下发策略，默认 `scope=none`；覆盖导入不是整体原子回滚。<br/>
        /// - 失败或超时后先查询集合确认实际结果，再决定是否重试。<br/>
        /// - 错误：同名冲突 409/AlreadyExists；来源不存在 404/NotFound；类型不匹配、已下架或解析失败 400/BadRequest；依赖失败 503/DEPENDENCY_UNAVAILABLE。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Qoder.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.AutoSDKHttpResponse<global::Qoder.Admin.MarketImportResult>> ImportMarketplaceItemAsResponseAsync(
            string organizationId,
            string collectionId,

            global::Qoder.Admin.ImportMarketplaceItemRequest request,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 导入公共市场内容<br/>
        /// 将一个公共市场内容导入到目标集合（每次导入一个内容）。公共源作品不变。<br/>
        /// - `onConflict=overwrite` 可能创建新的企业内容ID，不继承旧副本下发策略，默认 `scope=none`；覆盖导入不是整体原子回滚。<br/>
        /// - 失败或超时后先查询集合确认实际结果，再决定是否重试。<br/>
        /// - 错误：同名冲突 409/AlreadyExists；来源不存在 404/NotFound；类型不匹配、已下架或解析失败 400/BadRequest；依赖失败 503/DEPENDENCY_UNAVAILABLE。
        /// </summary>
        /// <param name="organizationId"></param>
        /// <param name="collectionId"></param>
        /// <param name="sourceType">
        /// 公共内容类型。
        /// </param>
        /// <param name="sourceId">
        /// 候选列表返回的公共内容ID。
        /// </param>
        /// <param name="categoryId">
        /// 企业分类ID，省略时不指定分类。
        /// </param>
        /// <param name="onConflict">
        /// 冲突处理方式；reject（默认）或 overwrite。<br/>
        /// Default Value: reject
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Qoder.Admin.MarketImportResult> ImportMarketplaceItemAsync(
            string organizationId,
            string collectionId,
            global::Qoder.Admin.ImportMarketplaceItemRequestSourceType sourceType,
            string sourceId,
            string? categoryId = default,
            global::Qoder.Admin.ImportMarketplaceItemRequestOnConflict? onConflict = default,
            global::Qoder.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}