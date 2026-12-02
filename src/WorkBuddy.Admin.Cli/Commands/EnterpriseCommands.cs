using System.Text.Json.Serialization;
using AdminCli.Core.Output;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>企业基础信息、License 与指标下载地址（/enterprises 路径）。</summary>
internal sealed class EnterpriseCommands(WorkBuddyContext wb, CliOutput output)
{
    /// <summary>获取企业基础信息。</summary>
    [Command("info")]
    public async Task Info(CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Enterprise.GetEnterpriseInfoAsync(wb.EnterpriseId, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<GetEnterpriseInfoResponseData>());
    }

    /// <summary>获取企业 License 信息。</summary>
    [Command("license")]
    public async Task License(CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Enterprise.GetEnterpriseLicenseAsync(wb.EnterpriseId, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<GetEnterpriseLicenseResponseData>());
    }

    /// <summary>获取企业指标信息下载地址 v1（旧看板）。</summary>
    /// <param name="queries">逗号分隔的指标名列表，如 activeUserNum,completionActiveUserNum。</param>
    /// <param name="rangeStart">起始时间，如 2025-03-20 00:00:00。</param>
    /// <param name="rangeEnd">结束时间，如 2025-03-20 00:00:00。</param>
    /// <param name="rangeStep">步长（秒），如 86400。</param>
    [Command("metrics-download-url-v1")]
    public async Task MetricsDownloadUrlV1(string queries, string rangeStart, string rangeEnd, int rangeStep,
        CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Enterprise.GetEnterpriseMetricsDownloadUrlV1Async(
            wb.EnterpriseId, queries, rangeStart, rangeEnd, rangeStep, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<GetEnterpriseMetricsDownloadUrlV1ResponseData>());
    }

    /// <summary>获取企业指标信息下载地址 v2（新看板）。</summary>
    /// <param name="queries">逗号分隔的指标名列表，如 ActiveUserNum,CompletionNum,CompletionAcceptRate。</param>
    /// <param name="rangeStart">起始时间，如 2025-03-20 00:00:00。</param>
    /// <param name="rangeEnd">结束时间，如 2025-03-20 00:00:00。</param>
    /// <param name="rangeStep">步长（秒），如 86400。</param>
    [Command("metrics-download-url-v2")]
    public async Task MetricsDownloadUrlV2(string queries, string rangeStart, string rangeEnd, int rangeStep,
        CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Enterprise.GetEnterpriseMetricsDownloadUrlV2Async(
            wb.EnterpriseId, queries, rangeStart, rangeEnd, rangeStep, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<GetEnterpriseMetricsDownloadUrlV2ResponseData>());
    }
}
