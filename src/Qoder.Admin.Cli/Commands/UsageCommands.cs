using System.Globalization;
using AdminCli.Core.Errors;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;

namespace Qoder.Admin.Cli.Commands;

/// <summary>组织用量、资源包与席位·月查询。</summary>
internal sealed class UsageCommands(QoderContext qoder, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>列出组织用量事件（全体成员的聚合用量记录，游标分页）。可能包含退款、冲正等负向记录；金额 cost/originalCost 单位为美元。</summary>
    /// <param name="startDate">事件开始时间下界（含），RFC 3339（如 2026-07-01T00:00:00Z）或 Unix 毫秒时间戳，原样传给 API。</param>
    /// <param name="endDate">事件开始时间上界（含），RFC 3339 或 Unix 毫秒时间戳；与 --start-date 同时提供时范围不得超过 7 天。</param>
    /// <param name="sources">按来源过滤，逗号分隔：IDE、CLI、JetBrains Plugin、Web、QoderWork。</param>
    /// <param name="operations">按操作过滤，逗号分隔：Inline Chat、Ask、Agent、Repo Wiki、Quest、Plan Mode、Code Review、Optimize Input、Voice Input、Experts。</param>
    /// <param name="modelTiers">按模型等级过滤，逗号分隔，如 Auto、Performance、Efficient、Lite、Ultimate、Vision 等。</param>
    /// <param name="sessionId">会话 ID，精确匹配。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续（保持其他筛选条件不变）。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("events")]
    public async Task Events(
        string? startDate = null,
        string? endDate = null,
        string? sources = null,
        string? operations = null,
        string? modelTiers = null,
        string? sessionId = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        Task<ListOrganizationUsageEventsResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.Usage.ListOrganizationUsageEventsAsync(
                orgId, startDate, endDate, sources, operations, modelTiers, sessionId, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListOrganizationUsageEventsResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Usages, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListOrganizationUsageEventsResponse { Usages = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.ListOrganizationUsageEventsResponse);
    }

    /// <summary>列出成员用量事件（指定成员的聚合 Credits 用量记录，游标分页）。时间范围不得超过 7 天；金额 cost/originalCost 单位为美元。</summary>
    /// <param name="memberId">组织成员 ID。</param>
    /// <param name="startDate">事件开始时间下界（含），RFC 3339（如 2026-07-01T00:00:00Z）或 Unix 毫秒时间戳，原样传给 API。</param>
    /// <param name="endDate">事件开始时间上界（含），RFC 3339 或 Unix 毫秒时间戳；与 --start-date 同时提供时范围不得超过 7 天。</param>
    /// <param name="sources">按来源过滤，逗号分隔：IDE、CLI、JetBrains Plugin、Web、QoderWork。</param>
    /// <param name="operations">按操作过滤，逗号分隔：Inline Chat、Ask、Agent、Repo Wiki、Quest、Plan Mode、Code Review、Optimize Input、Voice Input、Experts、Image。</param>
    /// <param name="modelTiers">按模型等级过滤，逗号分隔，如 Auto、Performance、Efficient、Lite、Ultimate、Vision 等。</param>
    /// <param name="sessionId">会话 ID，精确匹配。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续（保持其他筛选条件不变）。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("member-events")]
    public async Task MemberEvents(
        string memberId,
        string? startDate = null,
        string? endDate = null,
        string? sources = null,
        string? operations = null,
        string? modelTiers = null,
        string? sessionId = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        Task<ListMemberUsageEventsResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.Usage.ListMemberUsageEventsAsync(
                orgId, memberId, startDate, endDate, sources, operations, modelTiers, sessionId, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListMemberUsageEventsResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Usages, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListMemberUsageEventsResponse { Usages = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.ListMemberUsageEventsResponse);
    }

    /// <summary>获取成员用量汇总（按来源或操作汇总给定时间范围内的 Credits 消耗）。时间范围不得超过 7 天。</summary>
    /// <param name="memberId">组织成员 ID。</param>
    /// <param name="startDate">开始时间，RFC 3339（如 2026-07-01T00:00:00Z）或 Unix 毫秒时间戳，原样传给 API。</param>
    /// <param name="endDate">结束时间，RFC 3339 或 Unix 毫秒时间戳；与开始时间相差不得超过 7 天。</param>
    /// <param name="groupBy">分组维度：source（按来源）或 operation（按操作）。</param>
    [Command("member-summary")]
    public async Task MemberSummary(
        string memberId,
        string startDate,
        string endDate,
        string groupBy,
        CancellationToken cancellationToken = default)
    {
        var group = Options.ParseEnum(
                Options.Required(groupBy, "--group-by"),
                GetMemberUsageSummaryGroupByExtensions.ToEnum,
                GetMemberUsageSummaryGroupByExtensions.ToValueString,
                "--group-by")!.Value;
        var summary = await qoder.Client.Usage.GetMemberUsageSummaryAsync(
            qoder.OrgId, memberId, startDate, endDate, group, QoderContext.Read, cancellationToken);
        output.Write(summary, Json.GetMemberUsageSummaryResponse);
    }

    /// <summary>查询组织共享资源包（总额度、累计已用、剩余额度与有效期，游标分页）。默认含全部状态；usedValue 为累计消费可能超过 limitValue，判断可用性需同时看 status 与 expiresAt。</summary>
    /// <param name="status">按状态过滤：active、exhausted、expired、suspended；不传则不过滤。</param>
    /// <param name="orderBy">排序字段：expiresAt（默认）、activatedAt、remainingValue。</param>
    /// <param name="order">排序方向：asc（默认）或 desc。</param>
    /// <param name="maxResults">每页条数，建议 1-100，默认 20；大于 100 按 100。</param>
    /// <param name="nextToken">从上一页返回的游标继续（保持筛选、排序与 --max-results 不变）。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("resource-packages")]
    public async Task ResourcePackages(
        string? status = null,
        string? orderBy = null,
        string? order = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        var statusValue = Options.ParseEnum(status, ListResourcePackagesStatusExtensions.ToEnum, ListResourcePackagesStatusExtensions.ToValueString, "--status");
        var orderByValue = Options.ParseEnum(orderBy, ListResourcePackagesOrderByExtensions.ToEnum, ListResourcePackagesOrderByExtensions.ToValueString, "--order-by");
        var orderValue = Options.ParseEnum(order, ListResourcePackagesOrderExtensions.ToEnum, ListResourcePackagesOrderExtensions.ToValueString, "--order");
        Task<ListResourcePackagesResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.Usage.ListResourcePackagesAsync(orgId, statusValue, orderByValue, orderValue, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListResourcePackagesResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.ResourcePackages, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListResourcePackagesResponse { ResourcePackages = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.ListResourcePackagesResponse);
    }

    /// <summary>列出组织席位·月余额批次（仅适用于三方渠道如云市场兑换码购买的组织；pageSize/pageToken 分页）。当前可用余额 = status 为 active、已生效未过期且 remainingSeatMonths &gt; 0 的批次之和。</summary>
    /// <param name="status">按状态过滤：active、exhausted、expired、refunded；不传返回全部批次。</param>
    /// <param name="pageSize">每页条数，1-500，默认 100。</param>
    /// <param name="pageToken">翻页游标：传入上一次响应的 nextToken。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("seat-month-batches")]
    public async Task SeatMonthBatches(
        string? status = null,
        int? pageSize = null,
        string? pageToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        var statusValue = Options.ParseEnum(status, ListSeatMonthBatchesStatusExtensions.ToEnum, ListSeatMonthBatchesStatusExtensions.ToValueString, "--status");
        Task<ListSeatMonthBatchesResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.Usage.ListSeatMonthBatchesAsync(orgId, statusValue, pageSize, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(pageToken, cancellationToken), Json.ListSeatMonthBatchesResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.SeatMonthBatches, p => p.NextToken, pageToken, maxItems, cancellationToken);
        output.Write(
            new ListSeatMonthBatchesResponse { SeatMonthBatches = result.Items, PageSize = pageSize, NextToken = result.NextToken },
            Json.ListSeatMonthBatchesResponse);
    }

    /// <summary>查询指定周期席位·月消耗（仅适用于三方渠道购买的组织；按成员与计费周期聚合，pageSize/pageToken 分页）。只返回完全落在 [period-start, period-end] 内的完整计费周期，建议使用实际计费周期边界；时间精确到秒（不支持小数秒）。</summary>
    /// <param name="periodStart">周期范围开始时间，RFC 3339，如 2026-06-01T00:00:00Z（必填，精确到秒）。</param>
    /// <param name="periodEnd">周期范围结束时间，RFC 3339，必须晚于 --period-start（必填，精确到秒）。</param>
    /// <param name="memberId">按组织成员 ID 过滤。</param>
    /// <param name="userId">按用户 ID 过滤。</param>
    /// <param name="pageSize">每页条数，1-500，默认 100。</param>
    /// <param name="pageToken">翻页游标：传入上一次响应的 nextToken。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("seat-month-usages")]
    public async Task SeatMonthUsages(
        string periodStart,
        string periodEnd,
        string? memberId = null,
        string? userId = null,
        int? pageSize = null,
        string? pageToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        var start = ParseWholeSecondUtc(periodStart, "--period-start");
        var end = ParseWholeSecondUtc(periodEnd, "--period-end");
        Task<ListSeatMonthUsagesResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.Usage.ListSeatMonthUsagesAsync(orgId, start, end, memberId, userId, pageSize, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(pageToken, cancellationToken), Json.ListSeatMonthUsagesResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.SeatMonthUsages, p => p.NextToken, pageToken, maxItems, cancellationToken);
        output.Write(
            new ListSeatMonthUsagesResponse { SeatMonthUsages = result.Items, PageSize = pageSize, NextToken = result.NextToken },
            Json.ListSeatMonthUsagesResponse);
    }

    /// <summary>
    /// The generated client formats these DateTime query values as <c>yyyy-MM-ddTHH:mm:ssZ</c> (sub-second precision is
    /// dropped), so reject fractional seconds instead of silently shifting the query window.
    /// </summary>
    private static DateTime ParseWholeSecondUtc(string value, string option)
    {
        if (!DateTimeOffset.TryParse(
                Options.Required(value, option),
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal,
                out var parsed))
        {
            throw new UsageException($"{option} 不是有效的 RFC 3339 时间：'{value}'（示例：2026-06-01T00:00:00Z）。");
        }
        var utc = parsed.UtcDateTime;
        if (utc.Ticks % TimeSpan.TicksPerSecond != 0)
        {
            throw new UsageException($"{option} 不支持小数秒：'{value}'。请使用精确到秒的时间（如 2026-06-01T00:00:00Z）。");
        }
        return utc;
    }
}
