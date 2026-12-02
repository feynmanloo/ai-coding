using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;

namespace Qoder.Admin.Cli.Commands;

/// <summary>组织成员管理。</summary>
internal sealed class MembersCommands(QoderContext qoder, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>列出组织成员（游标分页）。</summary>
    /// <param name="userId">按用户 ID 精确过滤。</param>
    /// <param name="email">按邮箱精确过滤。</param>
    /// <param name="includeDeleted">设为 true 可包含已移除的成员。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("list")]
    public async Task List(
        string? userId = null,
        string? email = null,
        string? includeDeleted = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        Task<ListMembersResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.Members.ListMembersAsync(orgId, userId, email, includeDeleted, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListMembersResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Members, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListMembersResponse { Members = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.ListMembersResponse);
    }

    /// <summary>获取成员详情。</summary>
    /// <param name="memberId">组织成员 ID。</param>
    [Command("get")]
    public async Task Get(string memberId, CancellationToken cancellationToken = default)
    {
        var member = await qoder.Client.Members.GetMemberAsync(qoder.OrgId, memberId, QoderContext.Read, cancellationToken);
        output.Write(member, Json.Member);
    }

    /// <summary>获取成员统计（按状态/角色等汇总）。</summary>
    [Command("stats")]
    public async Task Stats(CancellationToken cancellationToken = default)
    {
        var stats = await qoder.Client.Members.GetMemberStatisticsAsync(qoder.OrgId, QoderContext.Read, cancellationToken);
        output.Write(stats, Json.MemberStatistics);
    }

    /// <summary>直接创建成员账号（写操作）。密码通过 --password-stdin 从标准输入读取，或放在 --body 中。</summary>
    /// <param name="email">成员邮箱。</param>
    /// <param name="name">成员名称。</param>
    /// <param name="role">角色：org_admin、org_config_admin、org_directory、org_member。</param>
    /// <param name="passwordStdin">从标准输入第一行读取初始密码（避免出现在进程列表与 shell 历史中）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("create")]
    public async Task Create(
        string? email = null,
        string? name = null,
        string? role = null,
        bool passwordStdin = false,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.CreateMemberRequest)
            : new CreateMemberRequest
            {
                Email = Options.Required(email, "--email"),
                Name = Options.Required(name, "--name"),
                Password = passwordStdin
                    ? Options.ReadSecretFromStdin("--password-stdin")
                    : throw new AdminCli.Core.Errors.UsageException("需要 --password-stdin（或在 --body 中提供 password）。"),
                Role = Options.ParseEnum(role, MemberRoleExtensions.ToEnum, MemberRoleExtensions.ToValueString, "--role"),
            };

        var created = await qoder.Client.Members.CreateMemberAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(created, Json.CreateMemberResponse);
    }

    /// <summary>从组织中移除成员（写操作）。</summary>
    /// <param name="memberId">组织成员 ID。</param>
    [Command("delete")]
    public async Task Delete(string memberId, CancellationToken cancellationToken = default)
    {
        var result = await qoder.Client.Members.DeleteMemberAsync(qoder.OrgId, memberId, QoderContext.Write, cancellationToken);
        output.Write(result, Json.DeleteMemberResponse);
    }

    /// <summary>更新成员 Add-On Cap（写操作）。设置成员的 Shared Add-On 额度上限（基于 Big Model Credits 配额）；--add-on-cap 与 --unlimited 二选一。</summary>
    /// <param name="memberId">组织成员 ID。</param>
    /// <param name="addOnCap">额度上限，非负整数；0 表示禁用。</param>
    /// <param name="unlimited">设为不限制（发送 addOnCap: null）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("addon-cap set")]
    public async Task AddOnCapSet(
        string memberId,
        long? addOnCap = null,
        bool unlimited = false,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        UpdateMemberAddOnCapRequest request;
        if (body is not null)
        {
            var json = ReadBodyText(body);
            request = BodyReader.Read(json, Json.UpdateMemberAddOnCapRequest);
            KeepExplicitNullAddOnCap(json, request.AddOnCap, request.AdditionalProperties);
        }
        else
        {
            request = new UpdateMemberAddOnCapRequest { AddOnCap = AddOnCapOption(addOnCap, unlimited) };
            KeepExplicitNullAddOnCap(null, request.AddOnCap, request.AdditionalProperties);
        }

        var result = await qoder.Client.Members.UpdateMemberAddOnCapAsync(qoder.OrgId, memberId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.MemberAddOnCap);
    }

    /// <summary>批量更新成员 Add-On Cap（写操作）。单次最多 100 个成员，全部设置为同一上限；--add-on-cap 与 --unlimited 二选一。响应 members 与 --member-ids 顺序一致，previousAddOnCap 缺失表示之前不限制。</summary>
    /// <param name="memberIds">成员 ID 列表，逗号分隔，1-100 个。</param>
    /// <param name="addOnCap">额度上限，非负整数；0 表示禁用。</param>
    /// <param name="unlimited">设为不限制（发送 addOnCap: null）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("addon-cap batch-set")]
    public async Task AddOnCapBatchSet(
        string[]? memberIds = null,
        long? addOnCap = null,
        bool unlimited = false,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        BatchUpdateMemberAddOnCapRequest request;
        if (body is not null)
        {
            var json = ReadBodyText(body);
            request = BodyReader.Read(json, Json.BatchUpdateMemberAddOnCapRequest);
            KeepExplicitNullAddOnCap(json, request.AddOnCap, request.AdditionalProperties);
        }
        else
        {
            request = new BatchUpdateMemberAddOnCapRequest
            {
                MemberIds = RequiredList(memberIds, "--member-ids"),
                AddOnCap = AddOnCapOption(addOnCap, unlimited),
            };
            KeepExplicitNullAddOnCap(null, request.AddOnCap, request.AdditionalProperties);
        }

        var result = await qoder.Client.Members.BatchUpdateMemberAddOnCapAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.BatchUpdateMemberAddOnCapResponse);
    }

    /// <summary>获取成员用量。包括 Plan 配额、资源包配额、总计配额及共享额度上限与用量（sharedQuota 的 -1 表示不限制；status=restricted 表示使用受限）。</summary>
    /// <param name="memberId">组织成员 ID。</param>
    [Command("quota get")]
    public async Task QuotaGet(string memberId, CancellationToken cancellationToken = default)
    {
        var quota = await qoder.Client.Members.GetMemberQuotaAsync(qoder.OrgId, memberId, QoderContext.Read, cancellationToken);
        output.Write(quota, Json.MemberQuota);
    }

    /// <summary>批量获取成员用量。quotas 与 --member-ids 顺序一致；任一成员不属于该组织时整个请求返回 404。</summary>
    /// <param name="memberIds">成员 ID 列表，逗号分隔，1-100 个。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("quota batch-get")]
    public async Task QuotaBatchGet(
        string[]? memberIds = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.BatchGetMemberQuotaRequest)
            : new BatchGetMemberQuotaRequest { MemberIds = RequiredList(memberIds, "--member-ids") };

        var result = await qoder.Client.Members.BatchGetMemberQuotaAsync(qoder.OrgId, request, QoderContext.Read, cancellationToken);
        output.Write(result, Json.BatchGetMemberQuotaResponse);
    }

    /// <summary>重置成员密码（写操作）。由调用方指定新密码（API 不生成密码、不发邮件），并使旧会话和令牌失效。新密码通过 --new-password-stdin 从标准输入读取，或放在 --body 中。遇到 409/503/超时不要重试。</summary>
    /// <param name="email">成员实际使用的登录邮箱，精确匹配。</param>
    /// <param name="newPasswordStdin">从标准输入第一行读取新密码：8-72 个 ASCII 字符（! 至 ~，不含空格），须含大写、小写、数字和特殊字符。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("reset-password")]
    public async Task ResetPassword(
        string? email = null,
        bool newPasswordStdin = false,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.ResetMemberPasswordRequest)
            : new ResetMemberPasswordRequest
            {
                Email = Options.Required(email, "--email"),
                NewPassword = newPasswordStdin
                    ? Options.ReadSecretFromStdin("--new-password-stdin")
                    : throw new AdminCli.Core.Errors.UsageException("需要 --new-password-stdin（或在 --body 中提供 newPassword）。"),
            };

        var result = await qoder.Client.Members.ResetMemberPasswordAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.ResetMemberPasswordResponse);
    }

    /// <summary>更新成员名称（写操作）。仅修改显示名称，不影响邮箱、角色或席位；名称允许重复。</summary>
    /// <param name="memberId">组织成员 ID（成员对象的 id，不是 userId）。</param>
    /// <param name="name">新显示名称，1-100 个字符。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("update-name")]
    public async Task UpdateName(
        string memberId,
        string? name = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.UpdateMemberProfileRequest)
            : new UpdateMemberProfileRequest { Name = Options.Required(name, "--name") };

        var result = await qoder.Client.Members.UpdateMemberProfileAsync(qoder.OrgId, memberId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.UpdateMemberProfileResponse);
    }

    /// <summary>更新成员角色（写操作）。至少保留一名管理员；org_config_admin / org_directory 为非计费角色（切换会释放席位），新分配需组织开启 DirectoryRole 灰度。返回更新后的成员详情。</summary>
    /// <param name="memberId">组织成员 ID（成员对象的 id，不是 userId）。</param>
    /// <param name="role">角色：org_admin、org_member、org_config_admin、org_directory。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("update-role")]
    public async Task UpdateRole(
        string memberId,
        string? role = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.UpdateMemberRoleRequest)
            : new UpdateMemberRoleRequest
            {
                Role = Options.ParseEnum(Options.Required(role, "--role"), MemberRoleExtensions.ToEnum, MemberRoleExtensions.ToValueString, "--role")!.Value,
            };

        var member = await qoder.Client.Members.UpdateMemberRoleAsync(qoder.OrgId, memberId, request, QoderContext.Write, cancellationToken);
        output.Write(member, Json.Member);
    }

    private static long? AddOnCapOption(long? addOnCap, bool unlimited) => (addOnCap, unlimited) switch
    {
        (not null, true) => throw new AdminCli.Core.Errors.UsageException("--add-on-cap 与 --unlimited 不能同时使用。"),
        (null, false) => throw new AdminCli.Core.Errors.UsageException("需要 --add-on-cap <非负整数> 或 --unlimited（或使用 --body）。"),
        (< 0, _) => throw new AdminCli.Core.Errors.UsageException("--add-on-cap 必须为非负整数。"),
        _ => addOnCap,
    };

    /// <summary>
    /// The API requires <c>addOnCap</c> to be present (null = unlimited), but the SDK serializer omits null properties.
    /// Re-adding it as extension data makes an explicit <c>"addOnCap": null</c> reach the wire. For a --body
    /// (<paramref name="bodyJson"/> non-null) this only happens when the body itself contains <c>"addOnCap": null</c>,
    /// so an omitted field is still reported by the API instead of silently meaning "unlimited".
    /// </summary>
    private static void KeepExplicitNullAddOnCap(string? bodyJson, long? addOnCap, IDictionary<string, object> additionalProperties)
    {
        if (addOnCap is not null)
        {
            return;
        }
        if (bodyJson is not null)
        {
            using var doc = System.Text.Json.JsonDocument.Parse(bodyJson);
            if (doc.RootElement.ValueKind != System.Text.Json.JsonValueKind.Object
                || !doc.RootElement.TryGetProperty("addOnCap", out var cap)
                || cap.ValueKind != System.Text.Json.JsonValueKind.Null)
            {
                return;
            }
        }
        additionalProperties["addOnCap"] = null!;
    }

    /// <summary>Resolves --body (inline / @file / - for stdin) to its JSON text so it can be inspected and then parsed.</summary>
    private static string ReadBodyText(string body)
    {
        if (body == "-")
        {
            return Console.In.ReadToEnd();
        }
        if (body.StartsWith('@'))
        {
            try
            {
                return File.ReadAllText(body[1..]);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new AdminCli.Core.Errors.UsageException($"无法读取 --body 文件 '{body[1..]}'：{ex.Message}", ex);
            }
        }
        return body;
    }

    private static List<string> RequiredList(string[]? values, string option)
    {
        var list = (values ?? []).Select(v => v.Trim()).Where(v => v.Length > 0).ToList();
        return list.Count > 0 ? list : throw new AdminCli.Core.Errors.UsageException($"缺少必填选项 {option}。");
    }
}
