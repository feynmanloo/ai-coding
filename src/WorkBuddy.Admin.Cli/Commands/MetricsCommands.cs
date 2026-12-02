using AdminCli.Core.Output;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>企业指标查询（/enterprises/{enterpriseId}/metrics，v1 旧看板口径）。</summary>
internal sealed class MetricsCommands(WorkBuddyContext wb, CliOutput output)
{
    /// <summary>按指标名与时间范围查询企业指标时序数据（v1 旧看板），返回每个指标的时间序列。</summary>
    /// <param name="queries">逗号分隔的指标名列表，如 activeUserNum,completionActiveUserNum。</param>
    /// <param name="rangeStart">起始时间，如 2025-03-20 00:00:00。</param>
    /// <param name="rangeEnd">结束时间，如 2025-03-20 00:00:00。</param>
    /// <param name="rangeStep">步长（秒），如 86400。</param>
    [Command("get")]
    public async Task Get(string queries, string rangeStart, string rangeEnd, int rangeStep,
        CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Metrics.GetEnterpriseMetricsAsync(
            wb.EnterpriseId, queries, rangeStart, rangeEnd, rangeStep, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<Dictionary<string, IList<IList<byte[]>>>>());
    }
}
