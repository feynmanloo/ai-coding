using System.Globalization;
using AdminCli.Core;
using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;

namespace Qoder.Admin.Cli.Commands;

/// <summary>计费组管理（Enterprise）。成员相关操作使用用户 ID（成员 API 返回的 userId），而非组织成员 ID。</summary>
internal sealed class BillingGroupsCommands(QoderContext qoder, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>列出计费组（游标分页）及其在选中统计期间的 Credits 用量。第一页额外包含系统行 Unassigned（ID 为 unassigned，不计入 maxResults）；已删除计费组不返回。</summary>
    /// <param name="periodEnd">RFC 3339 格式的精确统计期间结束时间（如 2026-12-01T00:00:00Z）；省略时使用当前或最近期间。建议取自 billing-groups usage-periods 返回的 periodEnd。</param>
    /// <param name="keyword">匹配计费组名称，或当前成员的名称、邮箱。</param>
    /// <param name="maxResults">每页正式计费组数量，1-100，默认 20（Unassigned 行不计入）。</param>
    /// <param name="nextToken">从上一页返回的游标继续。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("list")]
    public async Task List(
        string? periodEnd = null,
        string? keyword = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        var period = ParseDateTime(periodEnd, "--period-end");
        Task<ListBillingGroupsResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.BillingGroups.ListBillingGroupsAsync(orgId, period, keyword, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListBillingGroupsResponse);
            return;
        }

        ListBillingGroupsResponse? first = null;
        var result = await CursorPager.CollectAsync(
            async (token, ct) =>
            {
                var page = await Fetch(token, ct);
                first ??= page;
                return page;
            },
            p => p.BillingGroups, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListBillingGroupsResponse
            {
                BillingGroups = result.Items,
                MaxResults = maxResults,
                NextToken = result.NextToken,
                SelectedPeriod = first?.SelectedPeriod,
            },
            Json.ListBillingGroupsResponse);
    }

    /// <summary>创建计费组（写操作）。名称需唯一（重名 409），Unassigned 为保留名；新计费组默认不限额（limitAmount -1）。创建、设上限、分配成员是互不事务的独立请求，请保存返回的 ID。</summary>
    /// <param name="name">计费组名称（去除首尾空格后不能为空）。</param>
    /// <param name="description">计费组描述。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("create")]
    public async Task Create(
        string? name = null,
        string? description = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.CreateBillingGroupRequest)
            : new CreateBillingGroupRequest { Name = Options.Required(name, "--name"), Description = description };

        var created = await qoder.Client.BillingGroups.CreateBillingGroupAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(created, Json.BillingGroup);
    }

    /// <summary>更新计费组（写操作）。更新名称或描述，未传字段保持不变；Unassigned 不可更新（400）；重名返回 409。</summary>
    /// <param name="billingGroupId">计费组 ID。</param>
    /// <param name="name">新名称（去除首尾空格后不能为空）。</param>
    /// <param name="description">新描述；传空字符串可清空。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("update")]
    public async Task Update(
        string billingGroupId,
        string? name = null,
        string? description = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.UpdateBillingGroupRequest)
            : new UpdateBillingGroupRequest { Name = name, Description = description };

        var updated = await qoder.Client.BillingGroups.UpdateBillingGroupAsync(qoder.OrgId, billingGroupId, request, QoderContext.Write, cancellationToken);
        output.Write(updated, Json.BillingGroup);
    }

    /// <summary>删除计费组（写操作）。Unassigned 不可删除（400）；当前成员移至 Unassigned，历史用量保留原 billingGroupId。</summary>
    /// <param name="billingGroupId">计费组 ID。</param>
    [Command("delete")]
    public async Task Delete(string billingGroupId, CancellationToken cancellationToken = default)
    {
        var result = await qoder.Client.BillingGroups.DeleteBillingGroupAsync(qoder.OrgId, billingGroupId, QoderContext.Write, cancellationToken);
        output.Write(result, Json.EmptyObject);
    }

    /// <summary>设置计费组上限（写操作）。每个统计期间的共享 Credits 上限：-1 不限额；0 冻结计费组；大于 0 为该期间的 Credits 上限。立即生效；为软性阈值，currentUsed 可能略超上限；降到当前用量及以下会阻止后续消耗；Unassigned 不支持（400）。</summary>
    /// <param name="billingGroupId">计费组 ID。</param>
    /// <param name="limitAmount">必填。-1 不限额；0 冻结；大于 0 为每个统计期间的 Credits 上限（最小 -1），如 --limit-amount -1。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("set-limit")]
    public async Task SetLimit(
        string billingGroupId,
        double? limitAmount = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.SetBillingGroupLimitRequest)
            : new SetBillingGroupLimitRequest
            {
                LimitAmount = limitAmount switch
                {
                    null => throw new UsageException("缺少必填选项 --limit-amount。"),
                    < -1 => throw new UsageException("--limit-amount 必须 ≥ -1（-1 不限额，0 冻结，大于 0 为上限）。"),
                    { } v => v,
                },
            };

        var updated = await qoder.Client.BillingGroups.SetBillingGroupLimitAsync(qoder.OrgId, billingGroupId, request, QoderContext.Write, cancellationToken);
        output.Write(updated, Json.BillingGroup);
    }

    /// <summary>列出计费组成员（游标分页）。未知 ID 返回空列表而非 404。</summary>
    /// <param name="billingGroupId">计费组 ID；传 unassigned 列出未明确分配计费组的成员。</param>
    /// <param name="keyword">匹配成员名称或邮箱。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("members list")]
    public async Task MembersList(
        string billingGroupId,
        string? keyword = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        Task<ListBillingGroupMembersResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.BillingGroups.ListBillingGroupMembersAsync(orgId, billingGroupId, keyword, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListBillingGroupMembersResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Members, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListBillingGroupMembersResponse { Members = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.ListBillingGroupMembersResponse);
    }

    /// <summary>分配单个成员（写操作）。将一个成员分配或重新分配到计费组（同一时间最多属于一个）；已产生的用量不随之移动；不存在返回 404。</summary>
    /// <param name="userId">用户 ID（成员 API 返回的 userId，非组织成员 ID）。</param>
    /// <param name="billingGroupId">目标计费组 ID；传 unassigned 清除明确归属。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("assign")]
    public async Task Assign(
        string? userId = null,
        string? billingGroupId = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.AssignBillingGroupMemberRequest)
            : new AssignBillingGroupMemberRequest
            {
                UserId = Options.Required(userId, "--user-id"),
                BillingGroupId = Options.Required(billingGroupId, "--billing-group-id"),
            };

        var result = await qoder.Client.BillingGroups.AssignBillingGroupMemberAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.EmptyObject);
    }

    /// <summary>批量处理 Unassigned 成员：把 Unassigned 中的成员批量移至一个正式计费组，不会重新分配已属于其他正式计费组的成员。按部分成功返回：failed 中列出失败用户及原因（not_found、not_in_org、not_unassigned），存在失败时退出码为 7。（写操作）</summary>
    /// <param name="userIds">用户 ID（成员 API 返回的 userId，非组织成员 ID），逗号分隔，单次 1-100 个，不应重复。</param>
    /// <param name="billingGroupId">目标正式计费组 ID（不能为 unassigned）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("resolve")]
    public async Task<int> Resolve(
        string[]? userIds = null,
        string? billingGroupId = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.ResolveBillingGroupsRequest)
            : new ResolveBillingGroupsRequest
            {
                UserIds = (userIds ?? []).Select(v => v.Trim()).Where(v => v.Length > 0).ToArray() is { Length: > 0 } ids
                    ? ids
                    : throw new UsageException("缺少必填选项 --user-ids。"),
                BillingGroupId = Options.Required(billingGroupId, "--billing-group-id"),
            };

        var result = await qoder.Client.BillingGroups.ResolveBillingGroupsAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.ResolveBillingGroupsResponse);
        return result.Failed is { Count: > 0 } ? ExitCodes.PartialSuccess : ExitCodes.Success;
    }

    /// <summary>获取计费组用量（游标分页）：按 (billingGroupId, userId, periodStart, periodEnd) 返回 Credits 用量汇总行；历史行不随重新分配或删除而移动。汇总请按 billingGroupId 而非名称。</summary>
    /// <param name="billingGroupId">计费组 ID，或 unassigned；省略时返回所有计费组。可传已删除计费组保留的 ID。</param>
    /// <param name="periodEnd">RFC 3339 格式的精确统计期间结束时间（如 2026-12-01T00:00:00Z）；省略时使用当前或最近期间。不精确匹配已知期间时结果可能为空，建议取自 billing-groups usage-periods。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("usage")]
    public async Task Usage(
        string? billingGroupId = null,
        string? periodEnd = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        var period = ParseDateTime(periodEnd, "--period-end");
        Task<GetBillingGroupUsageResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.BillingGroups.GetBillingGroupUsageAsync(orgId, billingGroupId, period, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.GetBillingGroupUsageResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Rows, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new GetBillingGroupUsageResponse { Rows = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.GetBillingGroupUsageResponse);
    }

    /// <summary>列出用量统计期间（从新到旧，不分页）。期间为左闭右开 [periodStart, periodEnd)；其 periodEnd 可用于 list/usage 的 --period-end。</summary>
    [Command("usage-periods")]
    public async Task UsagePeriods(CancellationToken cancellationToken = default)
    {
        var result = await qoder.Client.BillingGroups.ListBillingGroupUsagePeriodsAsync(qoder.OrgId, QoderContext.Read, cancellationToken);
        output.Write(result, Json.ListBillingGroupUsagePeriodsResponse);
    }

    /// <summary>Parses an RFC 3339 timestamp to UTC (the SDK formats query DateTimes as <c>yyyy-MM-ddTHH:mm:ssZ</c> without converting).</summary>
    private static DateTime? ParseDateTime(string? value, string option)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        return DateTimeOffset.TryParse(value.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed.UtcDateTime
            : throw new UsageException($"{option} 不是有效的 RFC 3339 时间：'{value}'（示例：2026-12-01T00:00:00Z）。");
    }
}
