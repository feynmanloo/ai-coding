using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>
/// 对话日志管理（/openapi/session-logs 路径）。本域后期将会下线：会话维度查询请改用
/// observability sessions query，对话 Trace 请改用 observability traces 接口（详见 SKILL 迁移说明）。
/// </summary>
internal sealed class SessionLogsCommands(WorkBuddyContext wb, CliOutput output)
{
    /// <summary>筛选对话日志列表（请求体 schema：QuerySessionLogsRequest，POST 读接口；已废弃，建议改用 observability traces query）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），含 timeRange、filter、orderBy 与可选 pageNum/pageSize。</param>
    /// <param name="page">覆盖请求体中的 pageNum（从 1 开始）。</param>
    /// <param name="pageSize">覆盖请求体中的 pageSize。</param>
    /// <param name="all">自动翻页聚合所有页。</param>
    /// <param name="maxItems">配合 --all，在达到该数量时停止。</param>
    [Command("query")]
    public async Task Query(string? body = null, int? page = null, int? pageSize = null,
        bool all = false, int? maxItems = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<QuerySessionLogsRequest>())
            : throw new UsageException("session-logs query 需要通过 --body 提供 QuerySessionLogsRequest JSON。");
        if (page is { } p)
        {
            request.PageNum = p;
        }
        if (pageSize is { } s)
        {
            request.PageSize = s;
        }
        var startPage = request.PageNum ?? 1;
        var size = request.PageSize ?? 20;
        var eid = wb.EnterpriseId;

        async Task<QuerySessionLogsResponseData?> Fetch(int targetPage, CancellationToken ct)
        {
            request.PageNum = targetPage;
            var resp = await wb.Client.SessionLogs.QuerySessionLogsAsync(eid, request, WorkBuddyContext.Read, ct);
            return WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        }

        if (!all)
        {
            var data = await Fetch(startPage, cancellationToken);
            output.Write(data, WorkBuddyJson.Data<QuerySessionLogsResponseData>());
            return;
        }

        var records = await PageNumberPager.CollectAsync(
            Fetch, d => d?.Records, size,
            d => d?.Total is { } total ? (int)((total + size - 1) / size) : null,
            startPage: startPage, maxItems: maxItems, cancellationToken: cancellationToken);
        output.Write(new QuerySessionLogsResponseData
        {
            Records = records,
            Total = records.Count,
            PageNum = startPage,
            PageSize = size,
        }, WorkBuddyJson.Data<QuerySessionLogsResponseData>());
    }

    /// <summary>查询对话日志设置：采集状态、开启时间与保留天数（已废弃；可观测域无对应设置接口）。</summary>
    [Command("settings get")]
    public async Task GetSettings(CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.SessionLogs.GetSessionLogSettingsAsync(wb.EnterpriseId, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<GetSessionLogSettingsResponseData>());
    }

    /// <summary>更新对话日志设置：开启或关闭采集，并可同时调整保留天数（请求体 schema：UpdateSessionLogSettingsRequest，写操作；已废弃）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），enabled 必填。</param>
    [Command("settings update")]
    public async Task UpdateSettings(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<UpdateSessionLogSettingsRequest>())
            : throw new UsageException("session-logs settings update 是写操作，请通过 --body 提供 UpdateSessionLogSettingsRequest JSON。");
        var resp = await wb.Client.SessionLogs.UpdateSessionLogSettingsAsync(wb.EnterpriseId, request, WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    /// <summary>查询对话日志详情（已废弃，建议改用 observability traces detail）。</summary>
    /// <param name="conversationRequestId">对话请求 ID。</param>
    [Command("get")]
    public async Task Get(string conversationRequestId, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.SessionLogs.GetSessionLogAsync(
            wb.EnterpriseId, conversationRequestId, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<GetSessionLogResponseData>());
    }
}
