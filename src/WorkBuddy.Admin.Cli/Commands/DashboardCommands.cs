using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>
/// 看板分析（/enterprises/{enterpriseId}/dashboard/*）。这些接口虽为 POST，但均为无副作用的只读分析查询，
/// 通过请求体携带筛选条件，输出统一解包为 data。
/// </summary>
internal sealed class DashboardCommands(WorkBuddyContext wb, CliOutput output)
{
    /// <summary>活跃状态分析：活跃用户数、活跃率、活跃用户分布等指标（请求体 schema：QueryDashboardActivityRequest，POST 读接口）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），含 timeRange、过滤条件与 viewType。</param>
    [Command("analytics-activity")]
    public async Task AnalyticsActivity(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<QueryDashboardActivityRequest>())
            : throw new UsageException("dashboard analytics-activity 需要通过 --body 提供 QueryDashboardActivityRequest JSON。");
        var resp = await wb.Client.Metrics.QueryDashboardActivityAsync(wb.EnterpriseId, request, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<QueryDashboardActivityResponseData>());
    }

    /// <summary>对话分析：对话次数、对话用户数、对话类型分布、能力使用情况等（请求体 schema：QueryDashboardDialogRequest，POST 读接口）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），含 timeRange、过滤条件与 viewType。</param>
    [Command("analytics-dialog")]
    public async Task AnalyticsDialog(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<QueryDashboardDialogRequest>())
            : throw new UsageException("dashboard analytics-dialog 需要通过 --body 提供 QueryDashboardDialogRequest JSON。");
        var resp = await wb.Client.Metrics.QueryDashboardDialogAsync(wb.EnterpriseId, request, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<DashboardResponse>());
    }

    /// <summary>补全分析：补全次数、采纳率、补全用户数、语言分布等（请求体 schema：QueryDashboardCompletionRequest，POST 读接口）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），含 timeRange、过滤条件与 viewType。</param>
    [Command("analytics-completion")]
    public async Task AnalyticsCompletion(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<QueryDashboardCompletionRequest>())
            : throw new UsageException("dashboard analytics-completion 需要通过 --body 提供 QueryDashboardCompletionRequest JSON。");
        var resp = await wb.Client.Metrics.QueryDashboardCompletionAsync(wb.EnterpriseId, request, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<DashboardResponse>());
    }

    /// <summary>代码生成分析：代码生成量、代码增长量、生成率等（请求体 schema：QueryDashboardGenerationRequest，POST 读接口）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），含 timeRange、过滤条件与 viewType。</param>
    [Command("analytics-generation")]
    public async Task AnalyticsGeneration(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<QueryDashboardGenerationRequest>())
            : throw new UsageException("dashboard analytics-generation 需要通过 --body 提供 QueryDashboardGenerationRequest JSON。");
        var resp = await wb.Client.Metrics.QueryDashboardGenerationAsync(wb.EnterpriseId, request, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<DashboardResponse>());
    }

    /// <summary>分页获取成员详细数据，支持分页、排序和筛选（请求体 schema：QueryDashboardMemberDataRequest，POST 读接口）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），pagination.page/pageSize 必填。</param>
    /// <param name="page">覆盖请求体中的 pagination.page（从 1 开始）。</param>
    /// <param name="pageSize">覆盖请求体中的 pagination.pageSize。</param>
    /// <param name="all">自动翻页聚合所有页。</param>
    /// <param name="maxItems">配合 --all，在达到该数量时停止。</param>
    [Command("member-data")]
    public async Task MemberData(string? body = null, int? page = null, int? pageSize = null,
        bool all = false, int? maxItems = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<QueryDashboardMemberDataRequest>())
            : throw new UsageException("dashboard member-data 需要通过 --body 提供 QueryDashboardMemberDataRequest JSON。");
        var pagination = request.Pagination
            ?? throw new UsageException("--body 中必须提供 pagination（page/pageSize）。");
        if (page is { } p)
        {
            pagination.Page = p;
        }
        if (pageSize is { } s)
        {
            pagination.PageSize = s;
        }

        var eid = wb.EnterpriseId;
        async Task<QueryDashboardMemberDataResponseData?> Fetch(int targetPage, CancellationToken ct)
        {
            pagination.Page = targetPage;
            var resp = await wb.Client.Metrics.QueryDashboardMemberDataAsync(eid, request, WorkBuddyContext.Read, ct);
            return WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        }

        if (!all)
        {
            var data = await Fetch(pagination.Page, cancellationToken);
            output.Write(data, WorkBuddyJson.Data<QueryDashboardMemberDataResponseData>());
            return;
        }

        var size = pagination.PageSize;
        var members = await PageNumberPager.CollectAsync(
            Fetch, d => d?.Members, size, d => d?.Pagination?.TotalPage,
            startPage: pagination.Page, maxItems: maxItems, cancellationToken: cancellationToken);
        output.Write(new QueryDashboardMemberDataResponseData
        {
            Members = members,
            Pagination = new() { Page = pagination.Page, PageSize = size, Total = members.Count },
        }, WorkBuddyJson.Data<QueryDashboardMemberDataResponseData>());
    }
}
