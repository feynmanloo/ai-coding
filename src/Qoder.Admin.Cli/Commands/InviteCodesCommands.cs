using System.Globalization;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;

namespace Qoder.Admin.Cli.Commands;

/// <summary>邀请码（邀请链接下的 code）。用户凭邀请码提交加入申请，由 join-requests 审批。仅 Global，需先开启 invite-link。</summary>
internal sealed class InviteCodesCommands(QoderContext qoder, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>创建邀请码（写操作）。需先开启邀请链接（invite-link update --enabled true），最多保留 20 个有效邀请码。仅 Global，服务账号凭证不能调用。</summary>
    /// <param name="operatorUserId">操作人的用户 ID（UUID），须为本组织 org_admin 或 org_config_admin。</param>
    /// <param name="expiresAt">过期时间，未来的 RFC 3339 时间戳（如 2027-01-01T00:00:00Z）；省略表示永不过期。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("create")]
    public async Task Create(
        string? operatorUserId = null,
        string? expiresAt = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.CreateInvitationCodeRequest)
            : new CreateInvitationCodeRequest
            {
                OperatorUserId = Options.Required(operatorUserId, "--operator-user-id"),
                ExpiresAt = ParseTimestamp(expiresAt, "--expires-at"),
            };

        var result = await qoder.Client.Members.CreateInvitationCodeAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.CreateInvitationCodeResponse);
    }

    /// <summary>列出有效邀请码（游标分页）。仅 Global，服务账号凭证不能调用。</summary>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续（无效游标返回第一页）。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("list")]
    public async Task List(
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        Task<ListInvitationCodesResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.Members.ListInvitationCodesAsync(orgId, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListInvitationCodesResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.InvitationCodes, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListInvitationCodesResponse { InvitationCodes = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.ListInvitationCodesResponse);
    }

    /// <summary>撤销邀请码（写操作）。已有的加入申请和成员不受影响。</summary>
    /// <param name="code">完整邀请码（邀请码对象的 code 字段，不是记录 id）。</param>
    [Command("revoke")]
    public async Task Revoke(string code, CancellationToken cancellationToken = default)
    {
        // Path segments are escaped by the SDK post-processing (scripts/escape-sdk-paths.mjs).
        var result = await qoder.Client.Members.RevokeInvitationCodeAsync(qoder.OrgId, code, QoderContext.Write, cancellationToken);
        output.Write(result, Json.EmptyObject);
    }

    private static DateTime? ParseTimestamp(string? value, string option)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        return DateTimeOffset.TryParse(value.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed.UtcDateTime
            : throw new AdminCli.Core.Errors.UsageException($"{option} 不是有效的 RFC 3339 时间戳：'{value}'（示例：2027-01-01T00:00:00Z）。");
    }
}
