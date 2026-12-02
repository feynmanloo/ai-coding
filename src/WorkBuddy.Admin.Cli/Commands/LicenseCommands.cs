using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>企业 License 管理（/openapi/license 路径）。</summary>
internal sealed class LicenseCommands(WorkBuddyContext wb, CliOutput output)
{
    /// <summary>查询企业 License 概览：总量、已使用数、剩余可用数以及过期时间（已使用数 = 持有 ent-plugin-enabled:{enterpriseId} 角色的用户数）。</summary>
    [Command("overview")]
    public async Task Overview(CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.License.GetLicenseOverviewAsync(wb.EnterpriseId, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<GetLicenseOverviewResponseData>());
    }

    /// <summary>批量查询用户的 License 授权状态（请求体 schema：QueryLicenseMembersRequest）。支持 userIds（UUID）或 userNames（企业用户名），至少提供一个；未绑定该企业的用户出现在 invalidUserIds / invalidUserNames 中。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("members query")]
    public async Task QueryMembers(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<QueryLicenseMembersRequest>())
            : throw new UsageException("license members query 需要通过 --body 提供 QueryLicenseMembersRequest JSON（userIds 或 userNames 至少一个）。");
        var resp = await wb.Client.License.QueryLicenseMembersAsync(wb.EnterpriseId, request, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<QueryLicenseMembersResponseData>());
    }

    /// <summary>批量授权用户 License（请求体 schema：GrantLicenseMembersRequest）。授权前校验企业额度，超额部分跳过并返回到 failedUserIds；已授权用户返回到 alreadyGrantedUserIds，不重复授权。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("members grant")]
    public async Task GrantMembers(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<GrantLicenseMembersRequest>())
            : throw new UsageException("license members grant 是批量写操作，请通过 --body 提供 GrantLicenseMembersRequest JSON。");
        var resp = await wb.Client.License.GrantLicenseMembersAsync(wb.EnterpriseId, request, WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<GrantLicenseMembersResponseData>());
    }

    /// <summary>批量撤销用户 License（请求体 schema：RevokeLicenseMembersRequest）。结果分 successList / failedList 返回，code=0 不代表全部成功，请检查 failedList。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("members revoke")]
    public async Task RevokeMembers(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<RevokeLicenseMembersRequest>())
            : throw new UsageException("license members revoke 是批量写操作，请通过 --body 提供 RevokeLicenseMembersRequest JSON。");
        var resp = await wb.Client.License.RevokeLicenseMembersAsync(wb.EnterpriseId, request, WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<RevokeLicenseMembersResponseData>());
    }
}
