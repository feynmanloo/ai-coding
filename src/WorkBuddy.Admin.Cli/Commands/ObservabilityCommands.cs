using System.Text;
using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>可观测（/openapi/observability）域：会话追踪 Trace、会话与指标查询。全部为 POST 查询（只读），数据限近 30 天。</summary>
internal sealed class ObservabilityCommands(WorkBuddyContext wb, CliOutput output)
{
    private static T RequireBody<T>(string? body, string command) where T : class
    {
        if (body is null)
        {
            throw new UsageException($"{command} 需要通过 --body 提供 {typeof(T).Name} JSON（内联、@文件 或 - 表示标准输入）。");
        }
        return BodyReader.Read(body, WorkBuddyJson.Request<T>());
    }

    /// <summary>分页查询对话 Trace 列表（请求体 schema：QueryObservabilityTracesRequest；range 必填，Unix 秒，跨度 ≤ 7 天，仅近 30 天数据）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("traces query")]
    public async Task TracesQuery(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<QueryObservabilityTracesRequest>(body, "observability traces query");
        var resp = await wb.Client.Observability.QueryObservabilityTracesAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<QueryObservabilityTracesResponseData>());
    }

    /// <summary>查询单条 Trace 的完整详情，含 span 树与对话内容明细（请求体 schema：GetObservabilityTraceDetailRequest）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("traces detail")]
    public async Task TracesDetail(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<GetObservabilityTraceDetailRequest>(body, "observability traces detail");
        var resp = await wb.Client.Observability.GetObservabilityTraceDetailAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<GetObservabilityTraceDetailResponseData>());
    }

    /// <summary>批量导出所选 Trace 的完整详情（去重后 1 ~ 100 条，仅近 30 天；NDJSON 文件流，不走通用响应信封，单条失败输出错误行不影响其余条目）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）；traceIds 与 traces 二选一，推荐 traces（带 startTimeMs/durationMs 按各自时间窗查询）。</param>
    [Command("traces export")]
    public async Task TracesExport(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<ExportObservabilityTracesRequest>(body, "observability traces export");
        var chunks = new List<byte[]>();
        var totalLength = 0;
        await foreach (var chunk in wb.Client.Observability.ExportObservabilityTracesAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Read).WithCancellation(cancellationToken))
        {
            chunks.Add(chunk);
            totalLength += chunk.Length;
        }

        var buffer = new byte[totalLength];
        var offset = 0;
        foreach (var chunk in chunks)
        {
            Buffer.BlockCopy(chunk, 0, buffer, offset, chunk.Length);
            offset += chunk.Length;
        }
        // 响应为 application/x-ndjson 文件流（每行一个 JSON 对象），按原文透传到 stdout。
        output.WriteRaw(Encoding.UTF8.GetString(buffer));
    }

    /// <summary>查询 Trace 统计汇总（对话数、延迟分位数 P50/P90/P99、TTFT、错误与积分消耗；请求体 schema：QueryObservabilityTraceStatsRequest）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("trace-stats query")]
    public async Task TraceStatsQuery(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<QueryObservabilityTraceStatsRequest>(body, "observability trace-stats query");
        var resp = await wb.Client.Observability.QueryObservabilityTraceStatsAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<QueryObservabilityTraceStatsResponseData>());
    }

    /// <summary>分页查询会话记录（请求体 schema：QueryObservabilitySessionsRequest；单次跨度 ≤ 7 天，每页 ≤ 50）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("sessions query")]
    public async Task SessionsQuery(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<QueryObservabilitySessionsRequest>(body, "observability sessions query");
        var resp = await wb.Client.Observability.QueryObservabilitySessionsAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<QueryObservabilitySessionsResponseData>());
    }

    /// <summary>查询指标汇总（对话数、Token 用量等当前值与环比；请求体 schema：QueryObservabilityMetricSummaryRequest）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("metric-summary query")]
    public async Task MetricSummaryQuery(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<QueryObservabilityMetricSummaryRequest>(body, "observability metric-summary query");
        var resp = await wb.Client.Observability.QueryObservabilityMetricSummaryAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<QueryObservabilityMetricSummaryResponseData>());
    }

    /// <summary>按时间粒度查询指标趋势曲线（请求体 schema：QueryObservabilityMetricTrendRequest；支持 groupBy / granularity / filters）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("metric-trend query")]
    public async Task MetricTrendQuery(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<QueryObservabilityMetricTrendRequest>(body, "observability metric-trend query");
        var resp = await wb.Client.Observability.QueryObservabilityMetricTrendAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<QueryObservabilityMetricTrendResponseData>());
    }

    /// <summary>查询指标明细记录（逐行原始记录，支持 groupBy / limit / orderBy；请求体 schema：QueryObservabilityMetricRecordsRequest）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("metric-records query")]
    public async Task MetricRecordsQuery(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<QueryObservabilityMetricRecordsRequest>(body, "observability metric-records query");
        var resp = await wb.Client.Observability.QueryObservabilityMetricRecordsAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<QueryObservabilityMetricRecordsResponseData>());
    }
}
