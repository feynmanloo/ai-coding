using System.Text.Json;
using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;

namespace Qoder.Admin.Cli.Commands;

/// <summary>企业专属市场（AppHub）：分类、集合、内容（Plugin / Skill / Connector）与公共市场导入。</summary>
internal sealed class MarketCommands(QoderContext qoder, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>单个 ZIP 上传上限：50 MiB。</summary>
    private const long MaxZipBytes = 50L * 1024 * 1024;

    private IEnterpriseMarketClient Market => qoder.Client.EnterpriseMarket;

    // ───────────────────────────── categories ─────────────────────────────

    /// <summary>查询分类列表（游标分页）。</summary>
    /// <param name="keyword">搜索关键词。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("categories list")]
    public async Task CategoriesList(
        string? keyword = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        Task<ListExtensionCategoriesResponse> Fetch(string? token, CancellationToken ct) =>
            Market.ListExtensionCategoriesAsync(orgId, keyword, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListExtensionCategoriesResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Categories, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListExtensionCategoriesResponse { Categories = result.Items, MaxResults = maxResults, NextToken = result.NextToken ?? "" },
            Json.ListExtensionCategoriesResponse);
    }

    /// <summary>获取分类详情。</summary>
    /// <param name="categoryId">分类 ID。</param>
    [Command("categories get")]
    public async Task CategoriesGet(string categoryId, CancellationToken cancellationToken = default)
    {
        var category = await Market.GetExtensionCategoryAsync(qoder.OrgId, categoryId, QoderContext.Read, cancellationToken);
        output.Write(category, Json.MarketExtensionCategory);
    }

    /// <summary>创建分类（写操作）。名称冲突返回 409。</summary>
    /// <param name="name">分类名称，非空，最多 128 个 UTF-8 字节。</param>
    /// <param name="sortOrder">排序值（int32）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("categories create")]
    public async Task CategoriesCreate(
        string? name = null,
        int? sortOrder = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.CreateExtensionCategoryRequest)
            : new CreateExtensionCategoryRequest { Name = Options.Required(name, "--name"), SortOrder = sortOrder };

        var created = await Market.CreateExtensionCategoryAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(created, Json.MarketExtensionCategoryEnvelope);
    }

    /// <summary>更新分类（写操作）。至少提供 --name 或 --sort-order；系统分类 uncategorized 不可修改；名称冲突返回 409。</summary>
    /// <param name="categoryId">分类 ID。</param>
    /// <param name="name">新名称，非空，最多 128 个 UTF-8 字节。</param>
    /// <param name="sortOrder">排序值（int32）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("categories update")]
    public async Task CategoriesUpdate(
        string categoryId,
        string? name = null,
        int? sortOrder = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        UpdateExtensionCategoryRequest request;
        if (body is not null)
        {
            request = BodyReader.Read(body, Json.UpdateExtensionCategoryRequest);
        }
        else
        {
            if (string.IsNullOrWhiteSpace(name) && sortOrder is null)
            {
                throw new UsageException("至少提供 --name 或 --sort-order 之一（或使用 --body）。");
            }
            request = new UpdateExtensionCategoryRequest { Name = NullIfBlank(name), SortOrder = sortOrder };
        }

        var updated = await Market.UpdateExtensionCategoryAsync(qoder.OrgId, categoryId, request, QoderContext.Write, cancellationToken);
        output.Write(updated, Json.MarketExtensionCategoryEnvelope);
    }

    /// <summary>批量更新分类（写操作）。请求体见 BatchUpdateExtensionCategoriesRequest：{"items":[{"id":"...","name":"...","sortOrder":10}]}，1-1000 项、ID 不重复、不得含 uncategorized，每项 name 与 sortOrder 至少一个；只修改传入项，不支持批量上传 ZIP。</summary>
    /// <param name="body">请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("categories batch-update")]
    public async Task CategoriesBatchUpdate(string body, CancellationToken cancellationToken = default)
    {
        var request = BodyReader.Read(body, Json.BatchUpdateExtensionCategoriesRequest);
        var result = await Market.BatchUpdateExtensionCategoriesAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.BatchUpdateExtensionCategoriesResponse);
    }

    /// <summary>删除分类（写操作）。仍被内容引用时返回 409（先调整内容分类再删除）；系统分类 uncategorized 不可删除。成功时无输出（退出码 0）。</summary>
    /// <param name="categoryId">分类 ID。</param>
    [Command("categories delete")]
    public async Task CategoriesDelete(string categoryId, CancellationToken cancellationToken = default)
    {
        await Market.DeleteExtensionCategoryAsync(qoder.OrgId, categoryId, QoderContext.Write, cancellationToken);
    }

    // ───────────────────────────── collections ─────────────────────────────

    /// <summary>查询集合列表（游标分页）。组织需已开通企业专属市场能力。</summary>
    /// <param name="keyword">搜索关键词。</param>
    /// <param name="type">内容类型：plugin、skill、connector。</param>
    /// <param name="product">适用产品：qoder。</param>
    /// <param name="visibilityScope">可见范围：none、all、group。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续（须沿用相同筛选参数与页大小）。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("collections list")]
    public async Task CollectionsList(
        string? keyword = null,
        string? type = null,
        string? product = null,
        string? visibilityScope = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        var typeValue = Options.ParseEnum(type, ListExtensionCollectionsTypeExtensions.ToEnum, ListExtensionCollectionsTypeExtensions.ToValueString, "--type");
        var productValue = Options.ParseEnum(product, ListExtensionCollectionsProductExtensions.ToEnum, ListExtensionCollectionsProductExtensions.ToValueString, "--product");
        var scopeValue = Options.ParseEnum(visibilityScope, ListExtensionCollectionsVisibilityScopeExtensions.ToEnum, ListExtensionCollectionsVisibilityScopeExtensions.ToValueString, "--visibility-scope");

        Task<ListExtensionCollectionsResponse> Fetch(string? token, CancellationToken ct) =>
            Market.ListExtensionCollectionsAsync(orgId, keyword, typeValue, productValue, scopeValue, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListExtensionCollectionsResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Collections, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListExtensionCollectionsResponse { Collections = result.Items, MaxResults = maxResults, NextToken = result.NextToken ?? "" },
            Json.ListExtensionCollectionsResponse);
    }

    /// <summary>获取集合详情。</summary>
    /// <param name="collectionId">集合 ID。</param>
    [Command("collections get")]
    public async Task CollectionsGet(string collectionId, CancellationToken cancellationToken = default)
    {
        var collection = await Market.GetExtensionCollectionAsync(qoder.OrgId, collectionId, QoderContext.Read, cancellationToken);
        output.Write(collection, Json.MarketExtensionCollection);
    }

    /// <summary>创建集合（写操作）。type 与 products 创建后不可修改；visibility 决定成员能否在市场看到集合；名称冲突返回 409。</summary>
    /// <param name="name">集合名称，非空，最多 128 个 UTF-8 字节。</param>
    /// <param name="type">集合类型（创建后不可改）：plugin、skill、connector。</param>
    /// <param name="visibilityScope">市场可见范围：none（全员不可见）、all（全员可见）、group（指定群组可见）。</param>
    /// <param name="visibilityGroupIds">scope=group 时必填：群组 ID，逗号分隔，最多 1000 个（群组 API 返回的 id）。</param>
    /// <param name="displayName">显示名称，最多 256 个 UTF-8 字节。</param>
    /// <param name="description">描述，最多 2048 个 UTF-8 字节。</param>
    /// <param name="products">适用产品，逗号分隔，默认 qoder（当前仅支持 qoder）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("collections create")]
    public async Task CollectionsCreate(
        string? name = null,
        string? type = null,
        string? visibilityScope = null,
        string[]? visibilityGroupIds = null,
        string? displayName = null,
        string? description = null,
        string[]? products = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.CreateExtensionCollectionRequest)
            : new CreateExtensionCollectionRequest
            {
                Name = Options.Required(name, "--name"),
                Type = Options.ParseEnum(Options.Required(type, "--type"), CreateExtensionCollectionRequestTypeExtensions.ToEnum, CreateExtensionCollectionRequestTypeExtensions.ToValueString, "--type")!.Value,
                Products = products is { Length: > 0 } ? products : ["qoder"],
                Visibility = BuildVisibility(Options.Required(visibilityScope, "--visibility-scope"), visibilityGroupIds)!,
                DisplayName = displayName,
                Description = description,
            };

        var created = await Market.CreateExtensionCollectionAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(created, Json.MarketExtensionCollectionEnvelope);
    }

    /// <summary>更新集合（写操作）。至少提供一个字段，省略的字段保持原值；不能修改 type 或 products；名称冲突返回 409。</summary>
    /// <param name="collectionId">集合 ID。</param>
    /// <param name="name">新名称，非空，最多 128 个 UTF-8 字节。</param>
    /// <param name="displayName">显示名称，最多 256 个 UTF-8 字节。</param>
    /// <param name="description">描述，最多 2048 个 UTF-8 字节。</param>
    /// <param name="visibilityScope">市场可见范围：none、all、group。</param>
    /// <param name="visibilityGroupIds">配合 --visibility-scope group：群组 ID，逗号分隔，最多 1000 个。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("collections update")]
    public async Task CollectionsUpdate(
        string collectionId,
        string? name = null,
        string? displayName = null,
        string? description = null,
        string? visibilityScope = null,
        string[]? visibilityGroupIds = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        UpdateExtensionCollectionRequest request;
        if (body is not null)
        {
            request = BodyReader.Read(body, Json.UpdateExtensionCollectionRequest);
        }
        else
        {
            if (visibilityScope is null && visibilityGroupIds is not null)
            {
                throw new UsageException("--visibility-group-ids 需要同时指定 --visibility-scope group。");
            }
            request = new UpdateExtensionCollectionRequest
            {
                Name = NullIfBlank(name),
                DisplayName = displayName,
                Description = description,
                Visibility = BuildVisibility(visibilityScope, visibilityGroupIds),
            };
            if (request.Name is null && request.DisplayName is null && request.Description is null && request.Visibility is null)
            {
                throw new UsageException("至少提供 --name、--display-name、--description、--visibility-scope 之一（或使用 --body）。");
            }
        }

        var updated = await Market.UpdateExtensionCollectionAsync(qoder.OrgId, collectionId, request, QoderContext.Write, cancellationToken);
        output.Write(updated, Json.MarketExtensionCollectionEnvelope);
    }

    /// <summary>删除集合（写操作）。仅支持删除空集合，非空集合返回 409。成功时无输出（退出码 0）。</summary>
    /// <param name="collectionId">集合 ID。</param>
    [Command("collections delete")]
    public async Task CollectionsDelete(string collectionId, CancellationToken cancellationToken = default)
    {
        await Market.DeleteExtensionCollectionAsync(qoder.OrgId, collectionId, QoderContext.Write, cancellationToken);
    }

    // ───────────────────────────── connectors ─────────────────────────────

    /// <summary>注册Connector（写操作）。通过 JSON 注册（不上传 ZIP），目标集合 type 必须为 connector；请求体见 CreateConnectorInCollectionRequest（name、displayName、config 必填，config.servers 恰好一个 server；不接收 OAuth 凭据或认证配置）。省略 distribution 时默认 scope=none、clientPolicy=configurable；名称冲突返回 409。</summary>
    /// <param name="collectionId">目标集合 ID（type 须为 connector）。</param>
    /// <param name="body">请求体 JSON（内联、@文件 或 - 表示标准输入），例如 {"name":"docs","displayName":"Docs","config":{"servers":[{"name":"docs","protocol":"streamable_http","url":"https://example.com/mcp"}]}}。</param>
    [Command("connectors create")]
    public async Task ConnectorsCreate(string collectionId, string body, CancellationToken cancellationToken = default)
    {
        var request = BodyReader.Read(body, Json.CreateConnectorInCollectionRequest);
        var created = await Market.CreateConnectorInCollectionAsync(qoder.OrgId, collectionId, request, QoderContext.Write, cancellationToken);
        output.Write(created, Json.MarketExtensionEnvelope);
    }

    // ───────────────────────────── extensions ─────────────────────────────

    /// <summary>查询内容列表（Plugin、Skill、Connector；游标分页）。</summary>
    /// <param name="collectionId">按集合 ID 筛选。</param>
    /// <param name="keyword">搜索关键词。</param>
    /// <param name="type">内容类型：plugin、skill、connector。</param>
    /// <param name="status">内容状态：active、archived。</param>
    /// <param name="scope">下发范围：none、all、group。</param>
    /// <param name="contains">包内扩展类型（命中任一），逗号分隔：hooks、skills、rules、mcp、agents、commands。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续（须沿用相同筛选参数与页大小）。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("extensions list")]
    public async Task ExtensionsList(
        string? collectionId = null,
        string? keyword = null,
        string? type = null,
        string? status = null,
        string? scope = null,
        string[]? contains = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        var typeValue = Options.ParseEnum(type, ListExtensionsTypeExtensions.ToEnum, ListExtensionsTypeExtensions.ToValueString, "--type");
        var statusValue = Options.ParseEnum(status, ListExtensionsStatusExtensions.ToEnum, ListExtensionsStatusExtensions.ToValueString, "--status");
        var scopeValue = Options.ParseEnum(scope, ListExtensionsScopeExtensions.ToEnum, ListExtensionsScopeExtensions.ToValueString, "--scope");
        List<ListExtensionsContain>? containsValue = contains is { Length: > 0 }
            ? contains.Select(c => Options.ParseEnum(c, ListExtensionsContainExtensions.ToEnum, ListExtensionsContainExtensions.ToValueString, "--contains"))
                .OfType<ListExtensionsContain>()
                .ToList()
            : null;

        Task<ListExtensionsResponse> Fetch(string? token, CancellationToken ct) =>
            Market.ListExtensionsAsync(orgId, collectionId, keyword, typeValue, statusValue, scopeValue, containsValue, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListExtensionsResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Extensions, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListExtensionsResponse { Extensions = result.Items, MaxResults = maxResults, NextToken = result.NextToken ?? "" },
            Json.ListExtensionsResponse);
    }

    /// <summary>获取内容详情。Connector 会返回 revision，更新元信息或下发策略时作为 --expected-revision 传入。</summary>
    /// <param name="extensionId">企业内容 ID。</param>
    [Command("extensions get")]
    public async Task ExtensionsGet(string extensionId, CancellationToken cancellationToken = default)
    {
        var extension = await Market.GetExtensionAsync(qoder.OrgId, extensionId, QoderContext.Read, cancellationToken);
        output.Write(extension, Json.MarketExtension);
    }

    /// <summary>查询内容变更日志（游标分页）。</summary>
    /// <param name="extensionId">企业内容 ID。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("extensions changelogs")]
    public async Task ExtensionsChangelogs(
        string extensionId,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        Task<ListExtensionChangelogsResponse> Fetch(string? token, CancellationToken ct) =>
            Market.ListExtensionChangelogsAsync(orgId, extensionId, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListExtensionChangelogsResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Changelogs, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListExtensionChangelogsResponse { Changelogs = result.Items, MaxResults = maxResults, NextToken = result.NextToken ?? "" },
            Json.ListExtensionChangelogsResponse);
    }

    /// <summary>获取内容下载地址。仅 Plugin 和 Skill 支持（Skill 返回原始 ZIP）；返回 JSON 中的 downloadUrl 为短期有效地址（见 expiresAt），请勿缓存、记录或公开转发，需要时重新获取。</summary>
    /// <param name="extensionId">企业内容 ID（Plugin 或 Skill）。</param>
    [Command("extensions download-url")]
    public async Task ExtensionsDownloadUrl(string extensionId, CancellationToken cancellationToken = default)
    {
        var download = await Market.GetExtensionDownloadUrlAsync(qoder.OrgId, extensionId, QoderContext.Read, cancellationToken);
        output.Write(download, Json.MarketExtensionDownload);
    }

    /// <summary>上传并发布到集合（写操作）。上传一个 Plugin 或 Skill ZIP（Connector 请用 connectors create）；目标集合类型须与包匹配。限制：单个 ZIP 最大 50 MiB，展开后最大 256 MiB、最多 10,000 个条目，每包仅含一个独立 Plugin 或 Skill。省略 distribution 时默认 scope=none（不下发）。超时后请先查询确认结果再重试。</summary>
    /// <param name="collectionId">目标集合 ID（type 须为 plugin 或 skill，与包类型一致）。</param>
    /// <param name="file">ZIP 文件路径（最大 50 MiB）。Skill：恰好一个顶层目录（目录名即 Skill 名）且内含唯一 SKILL.md；Plugin：含唯一 .qoder-plugin/plugin.json（name/version 来自该文件）。</param>
    /// <param name="metadata">metadata JSON（内联、@文件 或 - 表示标准输入），结构见 CreateExtensionInCollectionMetadata：version（仅 Skill）、categoryId、distribution{scope,targetGroupIds,clientPolicy}、changeNote；拒绝未知字段，最多 64 KiB；省略时为 {}。</param>
    [Command("extensions publish")]
    public async Task ExtensionsPublish(
        string collectionId,
        string file,
        string? metadata = null,
        CancellationToken cancellationToken = default)
    {
        var meta = ReadMetadata(metadata, Json.CreateExtensionInCollectionMetadata);
        var (bytes, fileName) = ReadZip(file);
        var request = new CreateExtensionInCollectionMultipartRequest
        {
            File = bytes,
            Filename = fileName,
            Metadata = JsonSerializer.Serialize(meta, Json.CreateExtensionInCollectionMetadata),
        };

        var created = await Market.CreateExtensionInCollectionAsync(qoder.OrgId, collectionId, request, QoderContext.Write, cancellationToken);
        output.Write(created, Json.MarketExtensionEnvelope);
    }

    /// <summary>更新内容包（写操作）。替换 Plugin 或 Skill 的 ZIP，保留内容 ID、集合、分类及下发策略。版本必须严格大于当前版本（Skill 省略 version 时主版本加 1；Plugin 版本来自包 manifest）。限制同 publish：ZIP 最大 50 MiB，展开最大 256 MiB、最多 10,000 个条目。</summary>
    /// <param name="extensionId">企业内容 ID（Plugin 或 Skill）。</param>
    /// <param name="file">替换用 ZIP 文件路径（最大 50 MiB）。</param>
    /// <param name="metadata">metadata JSON（内联、@文件 或 - 表示标准输入），结构见 UpdateExtensionPackageMetadata：仅 version（仅 Skill）、changeNote，不能含 categoryId/distribution；省略时为 {}。</param>
    [Command("extensions update-package")]
    public async Task ExtensionsUpdatePackage(
        string extensionId,
        string file,
        string? metadata = null,
        CancellationToken cancellationToken = default)
    {
        var meta = ReadMetadata(metadata, Json.UpdateExtensionPackageMetadata);
        var (bytes, fileName) = ReadZip(file);
        var request = new UpdateExtensionPackageMultipartRequest
        {
            File = bytes,
            Filename = fileName,
            Metadata = JsonSerializer.Serialize(meta, Json.UpdateExtensionPackageMetadata),
        };

        var updated = await Market.UpdateExtensionPackageAsync(qoder.OrgId, extensionId, request, QoderContext.Write, cancellationToken);
        output.Write(updated, Json.MarketExtensionEnvelope);
    }

    /// <summary>更新内容元信息（写操作）。至少提供 displayName、description、categoryId（或 --clear-category）、config 之一；Connector 必须传 --expected-revision（取 extensions get 的 revision），Plugin/Skill 不得传；config 仅 Connector 支持（通过 --body，见 UpdateExtensionMetadataRequest），不接受 OAuth 凭据。revision 冲突返回 409。</summary>
    /// <param name="extensionId">企业内容 ID。</param>
    /// <param name="displayName">显示名称。</param>
    /// <param name="description">描述。</param>
    /// <param name="categoryId">分类 ID；省略保留原分类。</param>
    /// <param name="clearCategory">清除分类（发送 categoryId: null）；与 --body 同时使用时也会生效。</param>
    /// <param name="expectedRevision">Connector 必填：详情中的 revision（≥1）；Plugin/Skill 不得传入。</param>
    /// <param name="changeNote">变更说明，最多 1024 个 UTF-8 字节。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项（--clear-category 除外）。</param>
    [Command("extensions update-metadata")]
    public async Task ExtensionsUpdateMetadata(
        string extensionId,
        string? displayName = null,
        string? description = null,
        string? categoryId = null,
        bool clearCategory = false,
        long? expectedRevision = null,
        string? changeNote = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        if (clearCategory && categoryId is not null)
        {
            throw new UsageException("--category-id 与 --clear-category 不能同时使用。");
        }

        UpdateExtensionMetadataRequest request;
        if (body is not null)
        {
            request = BodyReader.Read(body, Json.UpdateExtensionMetadataRequest);
        }
        else
        {
            request = new UpdateExtensionMetadataRequest
            {
                DisplayName = displayName,
                Description = description,
                CategoryId = NullIfBlank(categoryId),
                ExpectedRevision = expectedRevision,
                ChangeNote = changeNote,
            };
            if (request.DisplayName is null && request.Description is null && request.CategoryId is null && !clearCategory)
            {
                throw new UsageException("至少提供 --display-name、--description、--category-id、--clear-category 之一（config 请通过 --body 提供）。");
            }
        }

        if (clearCategory)
        {
            // The generated serializer omits nulls; an explicit null goes through the extension-data dictionary.
            request.CategoryId = null;
            request.AdditionalProperties["categoryId"] = null!;
        }

        var updated = await Market.UpdateExtensionMetadataAsync(qoder.OrgId, extensionId, request, QoderContext.Write, cancellationToken);
        output.Write(updated, Json.MarketExtensionEnvelope);
    }

    /// <summary>修改内容下发策略（写操作）。scope=group 时 --target-group-ids 必填；scope 非 none 时 --client-policy 必填（scope=none 且省略时保留原策略）；Connector 必须传 --expected-revision，Plugin/Skill 不得传。客户端通过既有同步机制获取更新。</summary>
    /// <param name="extensionId">企业内容 ID。</param>
    /// <param name="scope">下发范围：none、all、group。</param>
    /// <param name="targetGroupIds">scope=group 时必填：群组 ID（群组 API 返回的 id，非成员或计费组 ID），逗号分隔，最多 1000 个不重复。</param>
    /// <param name="clientPolicy">客户端启用策略：configurable（用户可配置启停）、force_enabled（强制启用）、silent_enabled（静默启用）。</param>
    /// <param name="expectedRevision">Connector 必填：详情中的 revision（≥1）；Plugin/Skill 不得传入。</param>
    /// <param name="changeNote">变更说明，最多 1024 个 UTF-8 字节。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("extensions update-distribution")]
    public async Task ExtensionsUpdateDistribution(
        string extensionId,
        string? scope = null,
        string[]? targetGroupIds = null,
        string? clientPolicy = null,
        long? expectedRevision = null,
        string? changeNote = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.UpdateExtensionDistributionRequest)
            : new UpdateExtensionDistributionRequest
            {
                Scope = Options.ParseEnum(Options.Required(scope, "--scope"), UpdateExtensionDistributionRequestScopeExtensions.ToEnum, UpdateExtensionDistributionRequestScopeExtensions.ToValueString, "--scope")!.Value,
                TargetGroupIds = targetGroupIds,
                ClientPolicy = Options.ParseEnum(clientPolicy, UpdateExtensionDistributionRequestClientPolicyExtensions.ToEnum, UpdateExtensionDistributionRequestClientPolicyExtensions.ToValueString, "--client-policy"),
                ExpectedRevision = expectedRevision,
                ChangeNote = changeNote,
            };

        var updated = await Market.UpdateExtensionDistributionAsync(qoder.OrgId, extensionId, request, QoderContext.Write, cancellationToken);
        output.Write(updated, Json.MarketExtensionEnvelope);
    }

    /// <summary>删除内容（写操作）。移除企业内容并清理相关企业包，不承诺可恢复；不会删除公共市场源作品。成功时无输出（退出码 0）。</summary>
    /// <param name="extensionId">企业内容 ID。</param>
    [Command("extensions delete")]
    public async Task ExtensionsDelete(string extensionId, CancellationToken cancellationToken = default)
    {
        await Market.DeleteExtensionAsync(qoder.OrgId, extensionId, QoderContext.Write, cancellationToken);
    }

    // ───────────────────────────── marketplace ─────────────────────────────

    /// <summary>查询可导入的公共市场内容（按目标集合类型筛选候选，游标分页）。导入前检查 status、reason 及 existingExtensionId。</summary>
    /// <param name="collectionId">目标集合 ID。</param>
    /// <param name="keyword">搜索关键词。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("marketplace list")]
    public async Task MarketplaceList(
        string collectionId,
        string? keyword = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        Task<ListMarketplaceItemsResponse> Fetch(string? token, CancellationToken ct) =>
            Market.ListMarketplaceItemsAsync(orgId, collectionId, keyword, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListMarketplaceItemsResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Items, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListMarketplaceItemsResponse { Items = result.Items, MaxResults = maxResults, NextToken = result.NextToken ?? "" },
            Json.ListMarketplaceItemsResponse);
    }

    /// <summary>导入公共市场内容（写操作）。每次导入一个内容到目标集合，公共源作品不变。onConflict=overwrite 可能生成新的企业内容 ID、不继承旧下发策略（默认 scope=none），且非原子回滚。失败或超时后先查询集合确认结果再重试。</summary>
    /// <param name="collectionId">目标集合 ID。</param>
    /// <param name="sourceType">公共内容类型：qoder_plugin、qoder_skill。</param>
    /// <param name="sourceId">候选列表（marketplace list）返回的公共内容 ID。</param>
    /// <param name="categoryId">企业分类 ID，省略时不指定分类。</param>
    /// <param name="onConflict">同名冲突处理：reject（默认）、overwrite。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("marketplace import")]
    public async Task MarketplaceImport(
        string collectionId,
        string? sourceType = null,
        string? sourceId = null,
        string? categoryId = null,
        string? onConflict = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.ImportMarketplaceItemRequest)
            : new ImportMarketplaceItemRequest
            {
                SourceType = Options.ParseEnum(Options.Required(sourceType, "--source-type"), ImportMarketplaceItemRequestSourceTypeExtensions.ToEnum, ImportMarketplaceItemRequestSourceTypeExtensions.ToValueString, "--source-type")!.Value,
                SourceId = Options.Required(sourceId, "--source-id"),
                CategoryId = NullIfBlank(categoryId),
                OnConflict = Options.ParseEnum(onConflict, ImportMarketplaceItemRequestOnConflictExtensions.ToEnum, ImportMarketplaceItemRequestOnConflictExtensions.ToValueString, "--on-conflict"),
            };

        var result = await Market.ImportMarketplaceItemAsync(qoder.OrgId, collectionId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.MarketImportResult);
    }

    // ───────────────────────────── helpers ─────────────────────────────

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static MarketVisibility? BuildVisibility(string? scope, string[]? groupIds)
    {
        var scopeValue = Options.ParseEnum(scope, MarketVisibilityScopeExtensions.ToEnum, MarketVisibilityScopeExtensions.ToValueString, "--visibility-scope");
        if (scopeValue is null)
        {
            return null;
        }
        if (scopeValue == MarketVisibilityScope.Group && groupIds is not { Length: > 0 })
        {
            throw new UsageException("--visibility-scope group 需要同时提供 --visibility-group-ids。");
        }
        return new MarketVisibility { Scope = scopeValue.Value, TargetGroupIds = groupIds };
    }

    /// <summary>Parses (and thereby validates) the multipart <c>metadata</c> JSON; defaults to <c>{}</c>.</summary>
    private static T ReadMetadata<T>(string? metadata, System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> typeInfo)
    {
        if (metadata is null)
        {
            return BodyReader.Read("{}", typeInfo);
        }
        try
        {
            return BodyReader.Read(metadata, typeInfo);
        }
        catch (UsageException ex)
        {
            throw new UsageException(ex.Message.Replace("--body", "--metadata", StringComparison.Ordinal), ex);
        }
    }

    /// <summary>Reads the ZIP to upload, failing early on missing/oversized/non-ZIP files instead of after a 50 MiB upload.</summary>
    private static (byte[] Bytes, string FileName) ReadZip(string path)
    {
        path = Options.Required(path, "--file");
        var info = new FileInfo(path);
        if (!info.Exists)
        {
            throw new UsageException($"--file 文件不存在：'{path}'。");
        }
        if (info.Length == 0)
        {
            throw new UsageException($"--file 文件为空：'{path}'。");
        }
        if (info.Length > MaxZipBytes)
        {
            throw new UsageException($"--file 超过 50 MiB 上限（{info.Length} 字节）：'{path}'。");
        }

        byte[] bytes;
        try
        {
            bytes = File.ReadAllBytes(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new UsageException($"无法读取 --file 文件 '{path}'：{ex.Message}", ex);
        }
        if (bytes.Length < 4 || bytes[0] != (byte)'P' || bytes[1] != (byte)'K')
        {
            throw new UsageException($"--file 不是 ZIP 文件：'{path}'。");
        }
        return (bytes, Path.GetFileName(path));
    }
}
