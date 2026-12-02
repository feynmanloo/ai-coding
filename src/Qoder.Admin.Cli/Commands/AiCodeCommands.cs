using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;

namespace Qoder.Admin.Cli.Commands;

/// <summary>AI 代码数据分析（统计、仓库、Change/Commit 明细与 CSV 导出）。</summary>
internal sealed class AiCodeCommands(QoderContext qoder, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    // Page sizes used with --all when the caller does not pass --page-size (API maxima, to minimize requests).
    private const int TrackingMaxPageSize = 200;
    private const int ReposMaxPerPage = 100;

    /// <summary>列出 Change 明细（IDE 内 AI 代码编辑事件，仅 action=suggested，按时间倒序；页码分页）。不支持按仓库过滤；需组织开通 AI 代码数据分析能力。</summary>
    /// <param name="startDate">开始时间，RFC 3339（如 2025-06-01T00:00:00Z）或 Unix 毫秒时间戳。未传时服务端约束可查范围（约 90 天）。</param>
    /// <param name="endDate">结束时间，RFC 3339 或 Unix 毫秒时间戳；默认当前时间。</param>
    /// <param name="userId">按用户 UUID 过滤；与 --user-email 同时提供时优先。</param>
    /// <param name="userEmail">按用户邮箱过滤。</param>
    /// <param name="source">按使用场景过滤：AGENT、NEXT、QUEST、INLINECHAT。</param>
    /// <param name="page">页码（从 1 开始），默认 1；配合 --all 时为起始页。</param>
    /// <param name="pageSize">每页条数，1-200，默认 100（--all 时默认 200）。</param>
    /// <param name="all">自动翻页并合并全部结果（按响应 pagination.totalPages 结束）。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止；结果中 pagination.currentPage 为最后抓取的页码，可用 --page 其值+1 继续。</param>
    [Command("changes list")]
    public async Task ChangesList(
        string? startDate = null,
        string? endDate = null,
        string? userId = null,
        string? userEmail = null,
        string? source = null,
        int? page = null,
        int? pageSize = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        var sourceValue = Options.ParseEnum(source, AiCodeSourceExtensions.ToEnum, AiCodeSourceExtensions.ToValueString, "--source");
        Task<ListAiCodeTrackingChangesResponse> Fetch(int? p, int? size, CancellationToken ct) =>
            qoder.Client.AiCodeMetrics.ListAiCodeTrackingChangesAsync(
                orgId, startDate, endDate, userId, userEmail, p, size, sourceValue, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(page, pageSize, cancellationToken), Json.ListAiCodeTrackingChangesResponse);
            return;
        }

        var size = pageSize ?? TrackingMaxPageSize;
        ListAiCodeTrackingChangesResponse? first = null;
        var lastPage = page ?? 1;
        var items = await PageNumberPager.CollectAsync(
            async (p, ct) =>
            {
                var response = await Fetch(p, size, ct);
                first ??= response;
                lastPage = p;
                return response;
            },
            r => r.Data?.Items,
            size,
            r => r.Data?.Pagination?.TotalPages,
            page ?? 1,
            maxItems,
            cancellationToken);

        output.Write(
            new ListAiCodeTrackingChangesResponse
            {
                Success = first?.Success,
                Data = new AiCodeTrackingChangeList
                {
                    Items = items,
                    Pagination = MergedPagination(first?.Data?.Pagination, lastPage, size),
                },
            },
            Json.ListAiCodeTrackingChangesResponse);
    }

    /// <summary>导出 Change CSV（原样输出 CSV 到标准输出）。服务端自动聚合全部分页，无需翻页；CSV 不含文件级明细。</summary>
    /// <param name="startDate">开始时间，RFC 3339（如 2025-06-01T00:00:00Z）或 Unix 毫秒时间戳。未传时服务端约束可查范围（约 90 天）。</param>
    /// <param name="endDate">结束时间，RFC 3339 或 Unix 毫秒时间戳；默认当前时间。</param>
    /// <param name="userId">按用户 UUID 过滤；与 --user-email 同时提供时优先。</param>
    /// <param name="userEmail">按用户邮箱过滤。</param>
    /// <param name="source">按使用场景过滤：AGENT、NEXT、QUEST、INLINECHAT。</param>
    [Command("changes export")]
    public async Task ChangesExport(
        string? startDate = null,
        string? endDate = null,
        string? userId = null,
        string? userEmail = null,
        string? source = null,
        CancellationToken cancellationToken = default)
    {
        var sourceValue = Options.ParseEnum(source, AiCodeSourceExtensions.ToEnum, AiCodeSourceExtensions.ToValueString, "--source");
        var csv = await qoder.Client.AiCodeMetrics.ExportAiCodeTrackingChangesAsync(
            qoder.OrgId, startDate, endDate, userId, userEmail, sourceValue, QoderContext.Read, cancellationToken);
        output.WriteRaw(csv);
    }

    /// <summary>列出 Commit 明细（提交级 AI 代码统计，含产品 x 场景交叉拆解，按提交时间倒序；页码分页）。需组织开通 AI 代码数据分析能力。</summary>
    /// <param name="startDate">开始时间，RFC 3339（如 2025-06-01T00:00:00Z）或 Unix 毫秒时间戳。未传时服务端约束可查范围（约 90 天）。</param>
    /// <param name="endDate">结束时间，RFC 3339 或 Unix 毫秒时间戳；默认当前时间。</param>
    /// <param name="userId">按用户 UUID 过滤；与 --user-email 同时提供时优先。</param>
    /// <param name="userEmail">按用户邮箱过滤。</param>
    /// <param name="repoName">按仓库名称过滤。</param>
    /// <param name="page">页码（从 1 开始），默认 1；配合 --all 时为起始页。</param>
    /// <param name="pageSize">每页条数，1-200，默认 100（--all 时默认 200）。</param>
    /// <param name="all">自动翻页并合并全部结果（按响应 pagination.totalPages 结束）。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止；结果中 pagination.currentPage 为最后抓取的页码，可用 --page 其值+1 继续。</param>
    [Command("commits list")]
    public async Task CommitsList(
        string? startDate = null,
        string? endDate = null,
        string? userId = null,
        string? userEmail = null,
        string? repoName = null,
        int? page = null,
        int? pageSize = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        Task<ListAiCodeTrackingCommitsResponse> Fetch(int? p, int? size, CancellationToken ct) =>
            qoder.Client.AiCodeMetrics.ListAiCodeTrackingCommitsAsync(
                orgId, startDate, endDate, userId, userEmail, p, size, repoName, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(page, pageSize, cancellationToken), Json.ListAiCodeTrackingCommitsResponse);
            return;
        }

        var size = pageSize ?? TrackingMaxPageSize;
        ListAiCodeTrackingCommitsResponse? first = null;
        var lastPage = page ?? 1;
        var items = await PageNumberPager.CollectAsync(
            async (p, ct) =>
            {
                var response = await Fetch(p, size, ct);
                first ??= response;
                lastPage = p;
                return response;
            },
            r => r.Data?.Items,
            size,
            r => r.Data?.Pagination?.TotalPages,
            page ?? 1,
            maxItems,
            cancellationToken);

        output.Write(
            new ListAiCodeTrackingCommitsResponse
            {
                Success = first?.Success,
                Data = new AiCodeTrackingCommitList
                {
                    Items = items,
                    Pagination = MergedPagination(first?.Data?.Pagination, lastPage, size),
                },
            },
            Json.ListAiCodeTrackingCommitsResponse);
    }

    /// <summary>获取提交 AI 归因详情（含文件级行范围注解）。--commit-hashes 必填，1-50 个；响应 data.commits 保持请求顺序。</summary>
    /// <param name="commitHashes">提交哈希列表，逗号分隔（如 abc123,def456），最多 50 个。</param>
    /// <param name="branch">分支名称（用于限定查询范围）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("commits detail")]
    public async Task CommitsDetail(
        string[]? commitHashes = null,
        string? branch = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.GetAiCodeTrackingCommitDetailsRequest)
            : new GetAiCodeTrackingCommitDetailsRequest
            {
                CommitHashes = commitHashes is { Length: > 0 }
                    ? commitHashes
                    : throw new AdminCli.Core.Errors.UsageException("缺少必填选项 --commit-hashes。"),
                Branch = branch,
            };

        var result = await qoder.Client.AiCodeMetrics.GetAiCodeTrackingCommitDetailsAsync(
            qoder.OrgId, request, QoderContext.Read, cancellationToken);
        output.Write(result, Json.GetAiCodeTrackingCommitDetailsResponse);
    }

    /// <summary>导出 Commit CSV（原样输出 CSV 到标准输出）。服务端自动聚合全部分页，无需翻页。</summary>
    /// <param name="startDate">开始时间，RFC 3339（如 2025-06-01T00:00:00Z）或 Unix 毫秒时间戳。未传时服务端约束可查范围（约 90 天）。</param>
    /// <param name="endDate">结束时间，RFC 3339 或 Unix 毫秒时间戳；默认当前时间。</param>
    /// <param name="userId">按用户 UUID 过滤；与 --user-email 同时提供时优先。</param>
    /// <param name="userEmail">按用户邮箱过滤。</param>
    /// <param name="repoName">按仓库名称过滤。</param>
    [Command("commits export")]
    public async Task CommitsExport(
        string? startDate = null,
        string? endDate = null,
        string? userId = null,
        string? userEmail = null,
        string? repoName = null,
        CancellationToken cancellationToken = default)
    {
        var csv = await qoder.Client.AiCodeMetrics.ExportAiCodeTrackingCommitsAsync(
            qoder.OrgId, startDate, endDate, userId, userEmail, repoName, QoderContext.Read, cancellationToken);
        output.WriteRaw(csv);
    }

    /// <summary>获取 AI 代码每日趋势（AI 代码占比 items、Agent 代码按语言分布 extItems、Tab 补全接受率 nextItems）。--start-date 与 --end-date 必填，范围不超过 90 天。</summary>
    /// <param name="startDate">开始时间，RFC 3339（如 2025-06-01T00:00:00Z）或 Unix 毫秒时间戳；与结束时间相差不超过 90 天。</param>
    /// <param name="endDate">结束时间，RFC 3339（如 2025-06-30T23:59:59Z）或 Unix 毫秒时间戳。</param>
    /// <param name="repoName">按仓库名称过滤。</param>
    /// <param name="primaryBranchOnly">设为 true 仅统计主分支。</param>
    /// <param name="userId">按用户 ID 过滤。</param>
    /// <param name="fileExtensions">按文件扩展名过滤，逗号分隔（如 .go,.ts）。</param>
    [Command("daily-trend")]
    public async Task DailyTrend(
        string startDate,
        string endDate,
        string? repoName = null,
        string? primaryBranchOnly = null,
        string? userId = null,
        string? fileExtensions = null,
        CancellationToken cancellationToken = default)
    {
        var result = await qoder.Client.AiCodeMetrics.GetAiCodeStatsDailyTrendAsync(
            qoder.OrgId, startDate, endDate, repoName, primaryBranchOnly, userId, fileExtensions, QoderContext.Read, cancellationToken);
        output.Write(result, Json.GetAiCodeStatsDailyTrendResponse);
    }

    /// <summary>列出文件扩展名（按文件类型统计有 AI 代码活动的指标）。</summary>
    /// <param name="startDate">开始时间，RFC 3339（如 2025-06-01T00:00:00Z）或 Unix 毫秒时间戳。</param>
    /// <param name="endDate">结束时间，RFC 3339 或 Unix 毫秒时间戳。</param>
    [Command("file-extensions")]
    public async Task FileExtensions(
        string? startDate = null,
        string? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var result = await qoder.Client.AiCodeMetrics.ListAiCodeFileExtensionsAsync(
            qoder.OrgId, startDate, endDate, QoderContext.Read, cancellationToken);
        output.Write(result, Json.ListAiCodeFileExtensionsResponse);
    }

    /// <summary>获取成员 AI 代码排名（按 AI 代码贡献量）。--start-date 与 --end-date 必填，范围不超过 90 天。</summary>
    /// <param name="startDate">开始时间，RFC 3339（如 2025-06-01T00:00:00Z）或 Unix 毫秒时间戳；与结束时间相差不超过 90 天。</param>
    /// <param name="endDate">结束时间，RFC 3339（如 2025-06-30T23:59:59Z）或 Unix 毫秒时间戳。</param>
    /// <param name="repoName">按仓库名称过滤。</param>
    /// <param name="primaryBranchOnly">设为 true 仅统计主分支。</param>
    /// <param name="userId">按用户 ID 过滤。</param>
    /// <param name="fileExtensions">按文件扩展名过滤，逗号分隔（如 .go,.ts）。</param>
    /// <param name="limit">返回的最大成员数，默认 10。</param>
    [Command("member-ranking")]
    public async Task MemberRanking(
        string startDate,
        string endDate,
        string? repoName = null,
        string? primaryBranchOnly = null,
        string? userId = null,
        string? fileExtensions = null,
        int? limit = null,
        CancellationToken cancellationToken = default)
    {
        var result = await qoder.Client.AiCodeMetrics.GetAiCodeMemberRankingAsync(
            qoder.OrgId, startDate, endDate, repoName, primaryBranchOnly, userId, fileExtensions, limit, QoderContext.Read, cancellationToken);
        output.Write(result, Json.GetAiCodeMemberRankingResponse);
    }

    /// <summary>获取 AI 代码统计概览（提交代码中 AI 贡献的总量和占比）。--start-date 与 --end-date 必填，范围不超过 90 天；Lite/lite 仅表示历史用量。</summary>
    /// <param name="startDate">开始时间，RFC 3339（如 2025-06-01T00:00:00Z）或 Unix 毫秒时间戳；与结束时间相差不超过 90 天。</param>
    /// <param name="endDate">结束时间，RFC 3339（如 2025-06-30T23:59:59Z）或 Unix 毫秒时间戳。</param>
    /// <param name="repoName">按仓库名称过滤。</param>
    /// <param name="primaryBranchOnly">设为 true 仅统计主分支。</param>
    /// <param name="userId">按用户 ID 过滤。</param>
    /// <param name="fileExtensions">按文件扩展名过滤，逗号分隔（如 .go,.ts）。</param>
    [Command("overview")]
    public async Task Overview(
        string startDate,
        string endDate,
        string? repoName = null,
        string? primaryBranchOnly = null,
        string? userId = null,
        string? fileExtensions = null,
        CancellationToken cancellationToken = default)
    {
        var result = await qoder.Client.AiCodeMetrics.GetAiCodeStatsOverviewAsync(
            qoder.OrgId, startDate, endDate, repoName, primaryBranchOnly, userId, fileExtensions, QoderContext.Read, cancellationToken);
        output.Write(result, Json.AiCodeStatsOverview);
    }

    /// <summary>列出仓库（有 AI 代码活动的仓库；页码分页 page/per_page，响应含 totalCount）。</summary>
    /// <param name="startDate">开始时间，RFC 3339（如 2025-06-01T00:00:00Z）或 Unix 毫秒时间戳。</param>
    /// <param name="endDate">结束时间，RFC 3339 或 Unix 毫秒时间戳。</param>
    /// <param name="query">按仓库名称搜索。</param>
    /// <param name="page">页码（从 1 开始），默认 1；配合 --all 时为起始页。</param>
    /// <param name="pageSize">每页条数（API 参数 per_page），1-100，默认 30（--all 时默认 100）。</param>
    /// <param name="all">自动翻页并合并全部结果（按 totalCount 结束）。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止；结果中 page 为最后抓取的页码，可用 --page 其值+1 继续。</param>
    [Command("repos")]
    public async Task Repos(
        string? startDate = null,
        string? endDate = null,
        string? query = null,
        int? page = null,
        int? pageSize = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        Task<ListAiCodeReposResponse> Fetch(int? p, int? size, CancellationToken ct) =>
            qoder.Client.AiCodeMetrics.ListAiCodeReposAsync(orgId, startDate, endDate, query, p, size, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(page, pageSize, cancellationToken), Json.ListAiCodeReposResponse);
            return;
        }

        var size = pageSize ?? ReposMaxPerPage;
        ListAiCodeReposResponse? first = null;
        var lastPage = page ?? 1;
        var items = await PageNumberPager.CollectAsync(
            async (p, ct) =>
            {
                var response = await Fetch(p, size, ct);
                first ??= response;
                lastPage = p;
                return response;
            },
            r => r.Repos,
            size,
            r => r.TotalCount is { } total ? (int)Math.Ceiling(total / (double)(r.PerPage is > 0 ? r.PerPage.Value : size)) : null,
            page ?? 1,
            maxItems,
            cancellationToken);

        output.Write(
            new ListAiCodeReposResponse { Repos = items, TotalCount = first?.TotalCount, Page = lastPage, PerPage = size },
            Json.ListAiCodeReposResponse);
    }

    private static AiCodeTrackingPagination MergedPagination(AiCodeTrackingPagination? first, int lastPage, int pageSize) =>
        new()
        {
            CurrentPage = lastPage,
            PageSize = pageSize,
            TotalItems = first?.TotalItems,
            TotalPages = first?.TotalPages,
        };
}
