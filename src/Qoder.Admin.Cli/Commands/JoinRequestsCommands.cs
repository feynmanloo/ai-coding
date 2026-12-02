using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;

namespace Qoder.Admin.Cli.Commands;

/// <summary>
/// 加入申请（API 路径 /invitations）：用户通过邀请链接/邀请码主动申请加入组织，由管理员审批。
/// 管理员按邮箱发出的邮件邀请请用 invitations。仅 Global。
/// </summary>
internal sealed class JoinRequestsCommands(QoderContext qoder, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>列出加入申请（游标分页）。注意：这是用户的加入申请，不是邮件邀请（invitations list）。仅 Global，服务账号凭证不能调用。</summary>
    /// <param name="status">按申请状态过滤：PENDING、APPROVED、REJECTED。省略时查询全部。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续（无效游标返回第一页）。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("list")]
    public async Task List(
        string? status = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        var statusValue = Options.ParseEnum(status, JoinRequestStatusExtensions.ToEnum, JoinRequestStatusExtensions.ToValueString, "--status");
        Task<ListJoinRequestsResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.Members.ListJoinRequestsAsync(orgId, statusValue, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListJoinRequestsResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Invitations, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListJoinRequestsResponse { Invitations = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.ListJoinRequestsResponse);
    }

    /// <summary>通过加入申请（写操作）。仅限 PENDING 申请，审批并创建组织成员。若报错提示 approval may already be recorded / member creation is incomplete 或请求超时，先查询申请和成员状态，不要自动重试。</summary>
    /// <param name="invitationId">加入申请 ID（join-requests list 返回的 id）。</param>
    /// <param name="role">分配给申请人的角色：org_member、org_admin、org_config_admin、org_directory。</param>
    /// <param name="operatorUserId">操作人的用户 ID（UUID），须为本组织 org_admin 或 org_config_admin。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("approve")]
    public async Task Approve(
        string invitationId,
        string? role = null,
        string? operatorUserId = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.ApproveJoinRequestRequest)
            : new ApproveJoinRequestRequest
            {
                Role = Options.ParseEnum(Options.Required(role, "--role"), MemberRoleExtensions.ToEnum, MemberRoleExtensions.ToValueString, "--role")!.Value,
                OperatorUserId = Options.Required(operatorUserId, "--operator-user-id"),
            };

        var result = await qoder.Client.Members.ApproveJoinRequestAsync(qoder.OrgId, invitationId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.ApproveJoinRequestResponse);
    }

    /// <summary>拒绝加入申请（写操作）。仅限 PENDING 申请。</summary>
    /// <param name="invitationId">加入申请 ID（join-requests list 返回的 id）。</param>
    /// <param name="operatorUserId">操作人的用户 ID（UUID），须为本组织 org_admin 或 org_config_admin。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("reject")]
    public async Task Reject(
        string invitationId,
        string? operatorUserId = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.RejectJoinRequestRequest)
            : new RejectJoinRequestRequest { OperatorUserId = Options.Required(operatorUserId, "--operator-user-id") };

        var result = await qoder.Client.Members.RejectJoinRequestAsync(qoder.OrgId, invitationId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.RejectJoinRequestResponse);
    }
}
