using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;
using Trae.Admin;

namespace Trae.Admin.Cli.Commands;

/// <summary>
/// 企业统计与用量查询：活跃成员数、AI 用量与贡献率、MCP 使用排行、模型用量、用量明细。
/// 日期参数为 YYYY-MM-DD（跨度上限 180 天）；时间戳参数为 Unix 秒（跨度上限 180 天）。
/// </summary>
internal sealed class StatsCommands(TraeContext trae, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>查询活跃成员数（按客户端类型细分）。</summary>
    /// <param name="startDate">开始日期，YYYY-MM-DD。</param>
    /// <param name="endDate">结束日期，YYYY-MM-DD（与开始日期跨度最长 180 天）。</param>
    /// <param name="timezone">IANA 时区名（如 Asia/Shanghai），默认 Asia/Shanghai。</param>
    /// <param name="departmentId">目标部门 ID，按部门过滤。</param>
    /// <param name="includeSubtree">是否包含子部门（仅在 --department-id 时生效）：true/false，省略为 true。</param>
    [Command("active-members")]
    public async Task ActiveMembers(
        string startDate,
        string endDate,
        string? timezone = null,
        string? departmentId = null,
        string? includeSubtree = null,
        CancellationToken cancellationToken = default)
    {
        var response = await trae.Client.Statistics.GetActiveUserCountAsync(
            startDate, endDate, timezone, departmentId, Options.ParseBool(includeSubtree, "--include-subtree"), TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.GetActiveUserCountData);
    }

    /// <summary>查询企业整体 AI 用量指标与每日趋势。</summary>
    /// <param name="startDate">开始日期，YYYY-MM-DD。</param>
    /// <param name="endDate">结束日期，YYYY-MM-DD（跨度最长 180 天）。</param>
    /// <param name="timezone">IANA 时区名，默认 Asia/Shanghai。</param>
    /// <param name="useGitAi">是否按 Git AI 统计口径返回，默认 false。</param>
    [Command("ai enterprise")]
    public async Task AiEnterprise(
        string startDate,
        string endDate,
        string? timezone = null,
        bool useGitAi = false,
        CancellationToken cancellationToken = default)
    {
        var response = await trae.Client.Statistics.GetEnterpriseAiMetricsAsync(
            startDate, endDate, timezone, useGitAi, TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.GetEnterpriseAiMetricsData);
    }

    /// <summary>按部门查询 AI 用量指标（POST 读接口）。</summary>
    /// <param name="startDate">开始日期，YYYY-MM-DD。</param>
    /// <param name="endDate">结束日期，YYYY-MM-DD（跨度最长 180 天）。</param>
    /// <param name="departmentIds">部门 ID，逗号分隔。</param>
    /// <param name="timezone">IANA 时区名，默认 Asia/Shanghai。</param>
    /// <param name="includeSubtree">是否包含子部门：true/false，省略为 true。</param>
    [Command("ai departments")]
    public async Task AiDepartments(
        string startDate,
        string endDate,
        string departmentIds,
        string? timezone = null,
        string? includeSubtree = null,
        CancellationToken cancellationToken = default)
    {
        var request = new GetDepartmentAiMetricsRequest
        {
            StartDate = startDate,
            EndDate = endDate,
            DepartmentIds = Options.SplitList(departmentIds, "--department-ids"),
            Timezone = timezone,
            IncludeSubtree = Options.ParseBool(includeSubtree, "--include-subtree"),
        };
        var response = await trae.Client.Statistics.GetDepartmentAiMetricsAsync(request, TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.GetDepartmentAiMetricsData);
    }

    /// <summary>按成员查询 AI 用量指标（POST 读接口）。--user-ids 与 --emails 省略时返回全部成员。</summary>
    /// <param name="startDate">开始日期，YYYY-MM-DD。</param>
    /// <param name="endDate">结束日期，YYYY-MM-DD（跨度最长 180 天）。</param>
    /// <param name="userIds">成员用户 ID，逗号分隔。</param>
    /// <param name="emails">成员邮箱，逗号分隔。</param>
    /// <param name="timezone">IANA 时区名，默认 Asia/Shanghai。</param>
    /// <param name="useGitAi">是否按 Git AI 统计口径返回，默认 false。</param>
    [Command("ai members")]
    public async Task AiMembers(
        string startDate,
        string endDate,
        string? userIds = null,
        string? emails = null,
        string? timezone = null,
        bool useGitAi = false,
        CancellationToken cancellationToken = default)
    {
        var request = new GetUserAiMetricsRequest
        {
            StartDate = startDate,
            EndDate = endDate,
            UserIds = Options.SplitList(userIds, "--user-ids"),
            Emails = Options.SplitList(emails, "--emails"),
            Timezone = timezone,
            UseGitAi = useGitAi,
        };
        var response = await trae.Client.Statistics.GetUserAiMetricsAsync(request, TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.GetUserAiMetricsData);
    }

    /// <summary>查询 Commit 粒度的 AI 贡献率明细（POST 读接口，分页）。</summary>
    /// <param name="startDate">开始日期，YYYY-MM-DD。</param>
    /// <param name="endDate">结束日期，YYYY-MM-DD（跨度最长 180 天）。</param>
    /// <param name="repoUrls">代码仓库 URL，逗号分隔。</param>
    /// <param name="commitIds">Commit ID，逗号分隔。</param>
    /// <param name="authorEmails">作者邮箱，逗号分隔。</param>
    /// <param name="timezone">IANA 时区名，默认 Asia/Shanghai。</param>
    /// <param name="page">页码，从 1 开始，默认 1。</param>
    /// <param name="pageSize">每页条数，1-100，默认 20。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止。</param>
    [Command("contribution commits")]
    public async Task ContributionCommits(
        string startDate,
        string endDate,
        string? repoUrls = null,
        string? commitIds = null,
        string? authorEmails = null,
        string? timezone = null,
        int? page = null,
        int? pageSize = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        Task<GetCommitAiContributionResponse> Fetch(int pageNumber, CancellationToken ct) =>
            trae.Client.Statistics.GetCommitAiContributionAsync(new GetCommitAiContributionRequest
            {
                StartDate = startDate,
                EndDate = endDate,
                RepoUrls = Options.SplitList(repoUrls, "--repo-urls"),
                CommitIds = Options.SplitList(commitIds, "--commit-ids"),
                AuthorEmails = Options.SplitList(authorEmails, "--author-emails"),
                Timezone = timezone,
                Page = pageNumber,
                PageSize = pageSize,
            }, TraeContext.Read, ct);

        GetCommitAiContributionResponse response;
        if (!all)
        {
            response = await Fetch(page ?? 1, cancellationToken).ConfigureAwait(false);
            TraeEnvelope.Check(response);
            output.Write(response.Data, Json.GetCommitAiContributionData);
            return;
        }

        TraePagination? lastPagination = null;
        var items = await PageNumberPager.CollectAsync(
            Fetch,
            r => ToCheckedData(r, ref lastPagination)?.Items,
            pageSize ?? 20,
            r => ToCheckedData(r, ref lastPagination)?.Pagination?.TotalPages,
            page ?? 1,
            maxItems,
            cancellationToken).ConfigureAwait(false);
        output.Write(
            new GetCommitAiContributionData { Items = items, Pagination = lastPagination },
            Json.GetCommitAiContributionData);
    }

    /// <summary>查询仓库粒度的 AI 贡献率汇总（POST 读接口，分页）。</summary>
    /// <param name="startDate">开始日期，YYYY-MM-DD。</param>
    /// <param name="endDate">结束日期，YYYY-MM-DD（跨度最长 180 天）。</param>
    /// <param name="repoUrls">代码仓库 URL，逗号分隔。</param>
    /// <param name="repoNames">仓库名称，逗号分隔。</param>
    /// <param name="sortBy">排序字段：ai_commit_lines、ai_contribution_rate、total_commit_lines。</param>
    /// <param name="order">排序方向：asc、desc。</param>
    /// <param name="timezone">IANA 时区名，默认 Asia/Shanghai。</param>
    /// <param name="page">页码，从 1 开始，默认 1。</param>
    /// <param name="pageSize">每页条数，1-100，默认 20。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止。</param>
    [Command("contribution repos")]
    public async Task ContributionRepos(
        string startDate,
        string endDate,
        string? repoUrls = null,
        string? repoNames = null,
        string? sortBy = null,
        string? order = null,
        string? timezone = null,
        int? page = null,
        int? pageSize = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        Task<GetRepositoryAiContributionResponse> Fetch(int pageNumber, CancellationToken ct) =>
            trae.Client.Statistics.GetRepositoryAiContributionAsync(new GetRepositoryAiContributionRequest
            {
                StartDate = startDate,
                EndDate = endDate,
                RepoUrls = Options.SplitList(repoUrls, "--repo-urls"),
                RepoNames = Options.SplitList(repoNames, "--repo-names"),
                SortBy = Options.ParseEnum(sortBy, GetRepositoryAiContributionRequestSortByExtensions.ToEnum, GetRepositoryAiContributionRequestSortByExtensions.ToValueString, "--sort-by"),
                Order = Options.ParseEnum(order, GetRepositoryAiContributionRequestOrderExtensions.ToEnum, GetRepositoryAiContributionRequestOrderExtensions.ToValueString, "--order"),
                Timezone = timezone,
                Page = pageNumber,
                PageSize = pageSize,
            }, TraeContext.Read, ct);

        GetRepositoryAiContributionResponse response;
        if (!all)
        {
            response = await Fetch(page ?? 1, cancellationToken).ConfigureAwait(false);
            TraeEnvelope.Check(response);
            output.Write(response.Data, Json.GetRepositoryAiContributionData);
            return;
        }

        TraePagination? lastPagination = null;
        var items = await PageNumberPager.CollectAsync(
            Fetch,
            r => ToCheckedData(r, ref lastPagination)?.Items,
            pageSize ?? 20,
            r => ToCheckedData(r, ref lastPagination)?.Pagination?.TotalPages,
            page ?? 1,
            maxItems,
            cancellationToken).ConfigureAwait(false);
        output.Write(
            new GetRepositoryAiContributionData { Items = items, Pagination = lastPagination },
            Json.GetRepositoryAiContributionData);
    }

    /// <summary>查询企业 MCP 使用量排行。</summary>
    /// <param name="startDate">开始日期，YYYY-MM-DD。</param>
    /// <param name="endDate">结束日期，YYYY-MM-DD（跨度最长 180 天）。</param>
    /// <param name="timezone">IANA 时区名，默认 Asia/Shanghai。</param>
    /// <param name="topN">返回使用量排行前 N 的 MCP，1-100。</param>
    [Command("mcp enterprise")]
    public async Task McpEnterprise(
        string startDate,
        string endDate,
        string? timezone = null,
        int? topN = null,
        CancellationToken cancellationToken = default)
    {
        var response = await trae.Client.Statistics.GetEnterpriseMcpRankingAsync(
            startDate, endDate, timezone, topN, TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.GetEnterpriseMcpRankingData);
    }

    /// <summary>按部门查询 MCP 使用量排行（POST 读接口）。</summary>
    /// <param name="startDate">开始日期，YYYY-MM-DD。</param>
    /// <param name="endDate">结束日期，YYYY-MM-DD（跨度最长 180 天）。</param>
    /// <param name="departmentIds">部门 ID，逗号分隔。</param>
    /// <param name="timezone">IANA 时区名，默认 Asia/Shanghai。</param>
    /// <param name="includeSubtree">是否包含子部门：true/false，省略为 true。</param>
    /// <param name="topN">返回排行前 N，1-100。</param>
    [Command("mcp departments")]
    public async Task McpDepartments(
        string startDate,
        string endDate,
        string departmentIds,
        string? timezone = null,
        string? includeSubtree = null,
        int? topN = null,
        CancellationToken cancellationToken = default)
    {
        var request = new GetDepartmentMcpRankingRequest
        {
            StartDate = startDate,
            EndDate = endDate,
            DepartmentIds = Options.SplitList(departmentIds, "--department-ids"),
            Timezone = timezone,
            IncludeSubtree = Options.ParseBool(includeSubtree, "--include-subtree"),
            TopN = topN,
        };
        var response = await trae.Client.Statistics.GetDepartmentMcpRankingAsync(request, TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.GetDepartmentMcpRankingData);
    }

    /// <summary>按成员查询 MCP 使用量排行（POST 读接口）。--user-ids 与 --emails 省略时返回全部成员。</summary>
    /// <param name="startDate">开始日期，YYYY-MM-DD。</param>
    /// <param name="endDate">结束日期，YYYY-MM-DD（跨度最长 180 天）。</param>
    /// <param name="userIds">成员用户 ID，逗号分隔。</param>
    /// <param name="emails">成员邮箱，逗号分隔。</param>
    /// <param name="timezone">IANA 时区名，默认 Asia/Shanghai。</param>
    /// <param name="topN">返回排行前 N，1-100。</param>
    [Command("mcp members")]
    public async Task McpMembers(
        string startDate,
        string endDate,
        string? userIds = null,
        string? emails = null,
        string? timezone = null,
        int? topN = null,
        CancellationToken cancellationToken = default)
    {
        var request = new GetUserMcpRankingRequest
        {
            StartDate = startDate,
            EndDate = endDate,
            UserIds = Options.SplitList(userIds, "--user-ids"),
            Emails = Options.SplitList(emails, "--emails"),
            Timezone = timezone,
            TopN = topN,
        };
        var response = await trae.Client.Statistics.GetUserMcpRankingAsync(request, TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.GetUserMcpRankingData);
    }

    /// <summary>按成员查询模型用量（POST 读接口）。--user-ids 与 --emails 省略时返回全部成员。</summary>
    /// <param name="startTime">开始时间，Unix 秒时间戳。</param>
    /// <param name="endTime">结束时间，Unix 秒时间戳（跨度最长 180 天）。</param>
    /// <param name="userIds">成员用户 ID，逗号分隔。</param>
    /// <param name="emails">成员邮箱，逗号分隔。</param>
    [Command("models members")]
    public async Task ModelsMembers(
        long startTime,
        long endTime,
        string? userIds = null,
        string? emails = null,
        CancellationToken cancellationToken = default)
    {
        var request = new GetUserModelUsageRequest
        {
            StartTime = startTime,
            EndTime = endTime,
            UserIds = Options.SplitList(userIds, "--user-ids"),
            Emails = Options.SplitList(emails, "--emails"),
        };
        var response = await trae.Client.Usage.GetUserModelUsageAsync(request, TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.GetUserModelUsageData);
    }

    /// <summary>按部门查询模型用量（POST 读接口）。</summary>
    /// <param name="startTime">开始时间，Unix 秒时间戳。</param>
    /// <param name="endTime">结束时间，Unix 秒时间戳（跨度最长 180 天）。</param>
    /// <param name="departmentIds">部门 ID，逗号分隔。</param>
    /// <param name="includeSubtree">是否包含子部门：true/false，省略为 true。</param>
    [Command("models departments")]
    public async Task ModelsDepartments(
        long startTime,
        long endTime,
        string departmentIds,
        string? includeSubtree = null,
        CancellationToken cancellationToken = default)
    {
        var request = new GetDepartmentModelUsageRequest
        {
            StartTime = startTime,
            EndTime = endTime,
            DepartmentIds = Options.SplitList(departmentIds, "--department-ids"),
            IncludeSubtree = Options.ParseBool(includeSubtree, "--include-subtree"),
        };
        var response = await trae.Client.Usage.GetDepartmentModelUsageAsync(request, TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.GetDepartmentModelUsageData);
    }

    /// <summary>按成员查询 AI 用量明细（POST 读接口，分页）。</summary>
    /// <param name="startTime">开始时间，Unix 秒时间戳。</param>
    /// <param name="endTime">结束时间，Unix 秒时间戳（跨度最长 180 天）。</param>
    /// <param name="userIds">成员用户 ID，逗号分隔。</param>
    /// <param name="emails">成员邮箱，逗号分隔。</param>
    /// <param name="page">页码，从 1 开始，默认 1。</param>
    /// <param name="pageSize">每页条数，默认 50。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止。</param>
    [Command("usage members")]
    public async Task UsageMembers(
        long startTime,
        long endTime,
        string? userIds = null,
        string? emails = null,
        int? page = null,
        int? pageSize = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        Task<ListUserUsageDetailsResponse> Fetch(int pageNumber, CancellationToken ct) =>
            trae.Client.Usage.ListUserUsageDetailsAsync(new ListUserUsageDetailsRequest
            {
                StartTime = startTime,
                EndTime = endTime,
                UserIds = Options.SplitList(userIds, "--user-ids"),
                Emails = Options.SplitList(emails, "--emails"),
                Page = pageNumber,
                PageSize = pageSize,
            }, TraeContext.Read, ct);

        ListUserUsageDetailsResponse response;
        if (!all)
        {
            response = await Fetch(page ?? 1, cancellationToken).ConfigureAwait(false);
            TraeEnvelope.Check(response);
            output.Write(response.Data, Json.ListUserUsageDetailsData);
            return;
        }

        TraePagination? lastPagination = null;
        var items = await PageNumberPager.CollectAsync(
            Fetch,
            r => ToCheckedData(r, ref lastPagination)?.Items,
            pageSize ?? 50,
            r => ToCheckedData(r, ref lastPagination)?.Pagination?.TotalPages,
            page ?? 1,
            maxItems,
            cancellationToken).ConfigureAwait(false);
        output.Write(
            new ListUserUsageDetailsData { Items = items, Pagination = lastPagination },
            Json.ListUserUsageDetailsData);
    }

    /// <summary>按会话 ID查询 AI 用量明细（POST 读接口）。会话 ID 可从用量明细的 session 字段获取。</summary>
    /// <param name="sessionIds">会话 ID，逗号分隔。</param>
    [Command("usage session")]
    public async Task UsageSession(string sessionIds, CancellationToken cancellationToken = default)
    {
        var request = new ListSessionUsageDetailsRequest
        {
            SessionIds = Options.SplitList(sessionIds, "--session-ids"),
        };
        var response = await trae.Client.Usage.ListSessionUsageDetailsAsync(request, TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.ListSessionUsageDetailsData);
    }

    /// <summary>Checks the envelope and captures the pagination of the last fetched page (for --all output).</summary>
    private static GetCommitAiContributionData? ToCheckedData(GetCommitAiContributionResponse response, ref TraePagination? pagination)
    {
        TraeEnvelope.Check(response);
        pagination = response.Data?.Pagination;
        return response.Data;
    }

    private static GetRepositoryAiContributionData? ToCheckedData(GetRepositoryAiContributionResponse response, ref TraePagination? pagination)
    {
        TraeEnvelope.Check(response);
        pagination = response.Data?.Pagination;
        return response.Data;
    }

    private static ListUserUsageDetailsData? ToCheckedData(ListUserUsageDetailsResponse response, ref TraePagination? pagination)
    {
        TraeEnvelope.Check(response);
        pagination = response.Data?.Pagination;
        return response.Data;
    }
}
