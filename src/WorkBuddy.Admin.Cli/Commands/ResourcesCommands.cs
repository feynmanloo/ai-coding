using AdminCli.Core.Output;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>企业资源额度（/openapi/resources 路径）。</summary>
internal sealed class ResourcesCommands(WorkBuddyContext wb, CliOutput output)
{
    /// <summary>
    /// 查询企业资源额度概览：当前可用的积分类（credit）与席位类（license）额度，用于余额预警与充值决策。
    /// items 为可扩展列表，不适用的资源类型不返回该项（不以全 0 代替）。
    /// </summary>
    [Command("overview")]
    public async Task Overview(CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Resources.GetResourcesOverviewAsync(wb.EnterpriseId, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<GetResourcesOverviewResponseData>());
    }
}
