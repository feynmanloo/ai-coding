using AdminCli.Core;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;

namespace Qoder.Admin.Cli.Commands;

/// <summary>邮件邀请（/members/emailInvitations）：管理员按邮箱邀请用户加入组织。用户主动申请加入请用 join-requests。</summary>
internal sealed class InvitationsCommands(QoderContext qoder, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>列出邮件邀请（游标分页）。不受组织套餐限制。注意：这是管理员发出的邮件邀请，不是用户的加入申请（join-requests list）。</summary>
    /// <param name="status">按邀请状态过滤：PENDING（待接受）、JOINED（已加入）、EXPIRED（已过期）、CANCELLED（已撤销）。省略时查询全部。</param>
    /// <param name="batchId">按 invitations send 响应中的批次 UUID 过滤。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("list")]
    public async Task List(
        string? status = null,
        string? batchId = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        var statusValue = Options.ParseEnum(status, EmailInvitationStatusExtensions.ToEnum, EmailInvitationStatusExtensions.ToValueString, "--status");
        Task<ListEmailInvitationsResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.Members.ListEmailInvitationsAsync(orgId, statusValue, batchId, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListEmailInvitationsResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Invitations, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListEmailInvitationsResponse { Invitations = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.ListEmailInvitationsResponse);
    }

    /// <summary>批量创建邮件邀请（写操作）。向邮箱发送加入组织的邀请，需有可分配席位。支持部分成功：失败项在 failedEmails 中（含 reason），存在失败项时退出码为 7；只重试失败邮箱，已有待接受邀请请用 invitations resend。</summary>
    /// <param name="emails">邮箱列表，逗号分隔，每批 1-3000 个（自动去空白并转小写）。</param>
    /// <param name="role">预分配角色：org_member（默认）或 org_admin。</param>
    /// <param name="inviterId">邀请人的用户 ID（成员的 userId），须为本组织 org_admin 或 org_config_admin；省略时使用组织创建者。</param>
    /// <param name="expiresInHours">邀请有效期（小时），24-720，默认 168（7 天）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("send")]
    public async Task<int> Send(
        string[]? emails = null,
        string? role = null,
        string? inviterId = null,
        int? expiresInHours = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.BatchCreateEmailInvitationsRequest)
            : new BatchCreateEmailInvitationsRequest
            {
                Emails = RequiredList(emails, "--emails"),
                Role = Options.ParseEnum(role, EmailInvitationRoleExtensions.ToEnum, EmailInvitationRoleExtensions.ToValueString, "--role"),
                InviterId = string.IsNullOrWhiteSpace(inviterId) ? null : inviterId.Trim(),
                ExpiresInHours = expiresInHours,
            };

        var result = await qoder.Client.Members.BatchCreateEmailInvitationsAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.BatchCreateEmailInvitationsResponse);
        return result.FailedEmails is { Count: > 0 } || result.TotalFailed is > 0 ? ExitCodes.PartialSuccess : ExitCodes.Success;
    }

    /// <summary>撤销邮件邀请（写操作）。仅可撤销 PENDING 邀请，撤销后记录保留为 CANCELLED。</summary>
    /// <param name="invitationId">邮件邀请 ID（邀请对象的 id）。</param>
    [Command("cancel")]
    public async Task Cancel(string invitationId, CancellationToken cancellationToken = default)
    {
        var result = await qoder.Client.Members.CancelEmailInvitationAsync(qoder.OrgId, invitationId, QoderContext.Write, cancellationToken);
        output.Write(result, Json.CancelEmailInvitationResponse);
    }

    /// <summary>删除邮件邀请（写操作）。可删除任意状态的记录，待接受的邀请同时失效；删除 JOINED 记录不会移除成员（请用 members delete）。</summary>
    /// <param name="invitationId">邮件邀请 ID（邀请对象的 id）。</param>
    [Command("delete")]
    public async Task Delete(string invitationId, CancellationToken cancellationToken = default)
    {
        var result = await qoder.Client.Members.DeleteEmailInvitationAsync(qoder.OrgId, invitationId, QoderContext.Write, cancellationToken);
        output.Write(result, Json.DeleteEmailInvitationResponse);
    }

    /// <summary>重发邮件邀请（写操作）。仅支持 EXPIRED 状态：创建新邀请（新 ID，有效期 168 小时）并删除旧记录，后续操作请使用响应中的新 ID。200 不代表邮件已送达。</summary>
    /// <param name="invitationId">邮件邀请 ID（邀请对象的 id）。</param>
    [Command("resend")]
    public async Task Resend(string invitationId, CancellationToken cancellationToken = default)
    {
        var result = await qoder.Client.Members.ResendEmailInvitationAsync(qoder.OrgId, invitationId, QoderContext.Write, cancellationToken);
        output.Write(result, Json.ResendEmailInvitationResponse);
    }

    private static List<string> RequiredList(string[]? values, string option)
    {
        var list = (values ?? []).Select(v => v.Trim()).Where(v => v.Length > 0).ToList();
        return list.Count > 0 ? list : throw new AdminCli.Core.Errors.UsageException($"缺少必填选项 {option}。");
    }
}
