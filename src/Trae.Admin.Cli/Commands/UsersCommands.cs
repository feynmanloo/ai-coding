using AdminCli.Core;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;
using Trae.Admin;

namespace Trae.Admin.Cli.Commands;

/// <summary>企业成员管理（增删改查、邀请、密码重置、用量限额）。</summary>
internal sealed class UsersCommands(TraeContext trae, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>列出企业成员（分页）。</summary>
    /// <param name="page">页码，从 1 开始，默认 1。</param>
    /// <param name="pageSize">每页成员数，1-500，默认 100。</param>
    /// <param name="accountType">按账号类型筛选：1 全端账号；2 Work 专属账号。省略返回全部。</param>
    /// <param name="departmentId">目标部门 ID，按部门筛选成员。</param>
    /// <param name="includeSubtree">是否包含子部门的成员（仅在 --department-id 时生效）：true/false，省略为 true。</param>
    /// <param name="includeRemoved">是否包含已移除的成员，默认 false。</param>
    /// <param name="all">自动翻页并合并全部结果（输出单页时保留 pagination）。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止。</param>
    [Command("list")]
    public async Task List(
        int? page = null,
        int? pageSize = null,
        int? accountType = null,
        string? departmentId = null,
        string? includeSubtree = null,
        bool includeRemoved = false,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var subtree = Options.ParseBool(includeSubtree, "--include-subtree");
        Task<ListUsersResponse> Fetch(int pageNumber, CancellationToken ct) =>
            trae.Client.Users.ListUsersAsync(pageNumber, pageSize, accountType, departmentId, subtree, includeRemoved, TraeContext.Read, ct);

        ListUsersResponse response;
        if (!all)
        {
            response = await Fetch(page ?? 1, cancellationToken).ConfigureAwait(false);
            TraeEnvelope.Check(response);
            output.Write(response.Data, Json.ListUsersData);
            return;
        }

        TraePagination? lastPagination = null;
        var items = await PageNumberPager.CollectAsync(
            Fetch,
            r => ToCheckedData(r, ref lastPagination)?.Items,
            pageSize ?? 100,
            r => ToCheckedData(r, ref lastPagination)?.Pagination?.TotalPages,
            page ?? 1,
            maxItems,
            cancellationToken).ConfigureAwait(false);
        output.Write(
            new ListUsersData { Items = items, Pagination = lastPagination },
            Json.ListUsersData);
    }

    /// <summary>批量获取成员详情（POST 读接口）。--user-ids 与 --emails 至少提供一个；返回 items 与未命中的 not_found 列表。</summary>
    /// <param name="userIds">成员用户 ID，逗号分隔。</param>
    /// <param name="emails">成员邮箱，逗号分隔。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("batch-get")]
    public async Task BatchGet(
        string? userIds = null,
        string? emails = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.BatchGetUsersRequest)
            : BuildUserRefList<BatchGetUsersRequest>(userIds, emails, "--user-ids", "--emails");
        var response = await trae.Client.Users.BatchGetUsersAsync(request, TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.BatchGetUsersData);
    }

    /// <summary>添加成员（写操作，批量部分成功）。单成员可直接用选项；批量（≤100）用 --body。不发邀请邮件，需要邮件邀请用 users invite。</summary>
    /// <param name="email">成员邮箱（单成员表单）。</param>
    /// <param name="userName">成员名称（单成员表单）。</param>
    /// <param name="role">角色：admin、member（默认 member）。</param>
    /// <param name="activateMember">添加时直接激活：true（active）；false 仅添加不激活（added）。必填。</param>
    /// <param name="accountType">账号类型：1 全端账号；2 Work 专属账号。</param>
    /// <param name="password">初始密码（激活时必填，建议改用 --password-stdin）。</param>
    /// <param name="passwordStdin">从标准输入第一行读取初始密码（避免出现在进程列表与 shell 历史中）。</param>
    /// <param name="departmentIds">直属部门 ID，逗号分隔。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    /// <returns>0 全部成功；7 存在 failed_items（部分成功，结果仍输出到 stdout）。</returns>
    [Command("add")]
    public async Task<int> Add(
        string? email = null,
        string? userName = null,
        string? role = null,
        string? activateMember = null,
        int? accountType = null,
        string? password = null,
        bool passwordStdin = false,
        string? departmentIds = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.AddUsersRequest)
            : new AddUsersRequest
            {
                Users =
                [
                    new AddUsersItem
                    {
                        Email = Options.Required(email, "--email"),
                        UserName = Options.Required(userName, "--user-name"),
                        Role = Options.ParseEnum(role, AddUsersItemRoleExtensions.ToEnum, AddUsersItemRoleExtensions.ToValueString, "--role") ?? AddUsersItemRole.Member,
                        ActivateMember = Options.ParseBool(activateMember, "--activate-member")
                            ?? throw new AdminCli.Core.Errors.UsageException("需要 --activate-member（true/false，或在 --body 中提供 activate_member）。"),
                        Password = passwordStdin ? Options.ReadSecretFromStdin("--password-stdin") : password,
                        AccountType = accountType,
                        DepartmentIds = Options.SplitList(departmentIds, "--department-ids"),
                    },
                ],
            };
        var response = await trae.Client.Users.AddUsersAsync(request, TraeContext.Write, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.AddUsersData);
        return response.Data?.FailedItems is { Count: > 0 } ? ExitCodes.PartialSuccess : ExitCodes.Success;
    }

    /// <summary>向邮箱发送邀请邮件（写操作，批量部分成功）。单批最多 20 个；支持 --body 批量。</summary>
    /// <param name="emails">受邀邮箱，逗号分隔（未用 --body 时必填）。</param>
    /// <param name="role">角色：admin、member（默认 member）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    /// <returns>0 全部成功；7 存在 failed_items（部分成功，结果仍输出到 stdout）。</returns>
    [Command("invite")]
    public async Task<int> Invite(
        string? emails = null,
        string? role = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.InviteUsersRequest)
            : new InviteUsersRequest
            {
                Users = Options.SplitList(emails, "--emails").Select(e => new InviteUsersItem
                {
                    Email = e,
                    Role = Options.ParseEnum(role, InviteUsersItemRoleExtensions.ToEnum, InviteUsersItemRoleExtensions.ToValueString, "--role") ?? InviteUsersItemRole.Member,
                }).ToList(),
            };
        var response = await trae.Client.Users.InviteUsersAsync(request, TraeContext.Write, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.InviteUsersData);
        return response.Data?.FailedItems is { Count: > 0 } ? ExitCodes.PartialSuccess : ExitCodes.Success;
    }

    /// <summary>更新成员信息（写操作，批量部分成功）。单成员表单需 --user-id 或 --email 定位；批量（≤20）用 --body。</summary>
    /// <param name="userId">待更新成员的用户 ID（单成员表单定位用）。</param>
    /// <param name="email">待更新成员的邮箱（单成员表单定位用）。</param>
    /// <param name="userName">新名称。</param>
    /// <param name="role">新角色：admin、member。</param>
    /// <param name="departmentIds">新的直属部门 ID 列表（全量替换），逗号分隔。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    /// <returns>0 全部成功；7 存在 failed_items（部分成功，结果仍输出到 stdout）。</returns>
    [Command("update")]
    public async Task<int> Update(
        string? userId = null,
        string? email = null,
        string? userName = null,
        string? role = null,
        string? departmentIds = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.UpdateUsersRequest)
            : new UpdateUsersRequest
            {
                Users =
                [
                    new UpdateUsersItem
                    {
                        UserId = userId,
                        Email = email,
                        UserName = userName,
                        Role = Options.ParseEnum(role, UpdateUsersItemRoleExtensions.ToEnum, UpdateUsersItemRoleExtensions.ToValueString, "--role"),
                        DepartmentIds = departmentIds is null ? null : Options.SplitList(departmentIds, "--department-ids"),
                    },
                ],
            };
        if (request.Users is { Count: > 0 } users
            && users.All(u => string.IsNullOrWhiteSpace(u.UserId) && string.IsNullOrWhiteSpace(u.Email)))
        {
            throw new AdminCli.Core.Errors.UsageException("需要 --user-id 或 --email 之一定位成员。");
        }
        var response = await trae.Client.Users.UpdateUsersAsync(request, TraeContext.Write, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.UpdateUsersData);
        return response.Data?.FailedItems is { Count: > 0 } ? ExitCodes.PartialSuccess : ExitCodes.Success;
    }

    /// <summary>移除成员（写操作，DELETE + JSON 请求体，批量部分成功）。--user-ids 与 --emails 至少提供一个。</summary>
    /// <param name="userIds">成员用户 ID，逗号分隔。</param>
    /// <param name="emails">成员邮箱，逗号分隔。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    /// <returns>0 全部成功；7 存在 failed_items（部分成功，结果仍输出到 stdout）。</returns>
    [Command("delete")]
    public async Task<int> Delete(
        string? userIds = null,
        string? emails = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.DeleteUsersRequest)
            : BuildUserRefList<DeleteUsersRequest>(userIds, emails, "--user-ids", "--emails");
        var response = await trae.Client.Users.DeleteUsersAsync(request, TraeContext.Write, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.DeleteUsersData);
        return response.Data?.FailedItems is { Count: > 0 } ? ExitCodes.PartialSuccess : ExitCodes.Success;
    }

    /// <summary>重置成员密码（写操作，批量部分成功）。单成员表单用 --user-id/--email + --password-stdin；批量用 --body。</summary>
    /// <param name="userId">成员用户 ID（与 --email 二选一）。</param>
    /// <param name="email">成员邮箱（与 --user-id 二选一）。</param>
    /// <param name="password">新密码（建议改用 --password-stdin）。</param>
    /// <param name="passwordStdin">从标准输入第一行读取新密码（避免出现在进程列表与 shell 历史中）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    /// <returns>0 全部成功；7 存在 failed_items（部分成功，结果仍输出到 stdout）。</returns>
    [Command("reset-passwords")]
    public async Task<int> ResetPasswords(
        string? userId = null,
        string? email = null,
        string? password = null,
        bool passwordStdin = false,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.ResetUserPasswordsRequest)
            : new ResetUserPasswordsRequest
            {
                Users =
                [
                    new ResetUserPasswordsItem
                    {
                        UserId = userId,
                        Email = email,
                        Password = passwordStdin
                            ? Options.ReadSecretFromStdin("--password-stdin")
                            : Options.Required(password, "--password（或 --password-stdin）"),
                    },
                ],
            };
        if (request.Users is { Count: > 0 } users
            && users.All(u => string.IsNullOrWhiteSpace(u.UserId) && string.IsNullOrWhiteSpace(u.Email)))
        {
            throw new AdminCli.Core.Errors.UsageException("需要 --user-id 或 --email 之一定位成员。");
        }
        var response = await trae.Client.Users.ResetUserPasswordsAsync(request, TraeContext.Write, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.ResetUserPasswordsData);
        return response.Data?.FailedItems is { Count: > 0 } ? ExitCodes.PartialSuccess : ExitCodes.Success;
    }

    /// <summary>查询成员用量限额（POST 读接口）。--user-ids 与 --emails 至少提供一个。</summary>
    /// <param name="userIds">成员用户 ID，逗号分隔。</param>
    /// <param name="emails">成员邮箱，逗号分隔。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("quota get")]
    public async Task QuotaGet(
        string? userIds = null,
        string? emails = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.QueryUserUsageQuotaRequest)
            : BuildUserRefList<QueryUserUsageQuotaRequest>(userIds, emails, "--user-ids", "--emails");
        var response = await trae.Client.Usage.QueryUserUsageQuotaAsync(request, TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.QueryUserUsageQuotaData);
    }

    /// <summary>设置成员用量限额（写操作，批量部分成功）。quota-type 必填；按模型超额限额等复杂结构用 --body。</summary>
    /// <param name="quotaType">Trae 模型额度类型：price（按价格）或 token（按 Token）。</param>
    /// <param name="basicQuota">基础池额度（非负；0 表示禁用）。</param>
    /// <param name="totalExcessQuota">总超额额度上限。</param>
    /// <param name="userIds">成员用户 ID，逗号分隔（未用 --body 时与 --emails 至少提供一个）。</param>
    /// <param name="emails">成员邮箱，逗号分隔。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    /// <returns>0 全部成功；7 存在 failed_users（部分成功，结果仍输出到 stdout）。</returns>
    [Command("quota set")]
    public async Task<int> QuotaSet(
        string? quotaType = null,
        long? basicQuota = null,
        long? totalExcessQuota = null,
        string? userIds = null,
        string? emails = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.SetUserUsageQuotaRequest)
            : new SetUserUsageQuotaRequest
            {
                TraeModelQuotaType = Options.ParseEnum(quotaType, QuotaTraeModelQuotaTypeExtensions.ToEnum, QuotaTraeModelQuotaTypeExtensions.ToValueString, "--quota-type")
                    ?? throw new AdminCli.Core.Errors.UsageException("缺少必填选项 --quota-type（price 或 token）。"),
                BasicQuota = basicQuota,
                TotalExcessQuota = totalExcessQuota,
                UserIds = Options.SplitList(userIds, "--user-ids"),
                Emails = Options.SplitList(emails, "--emails"),
            };
        if ((request.UserIds?.Count ?? 0) == 0 && (request.Emails?.Count ?? 0) == 0)
        {
            throw new AdminCli.Core.Errors.UsageException("需要 --user-ids 或 --emails 之一。");
        }
        var response = await trae.Client.Usage.SetUserUsageQuotaAsync(request, TraeContext.Write, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.SetUserUsageQuotaData);
        return response.Data?.FailedUsers is { Count: > 0 } ? ExitCodes.PartialSuccess : ExitCodes.Success;
    }

    /// <summary>Builds the users/emails reference list shared by batch-get / delete / quota queries.</summary>
    private static T BuildUserRefList<T>(string? userIds, string? emails, string userIdsOption, string emailsOption)
        where T : IUserRefList, new()
    {
        var ids = Options.SplitList(userIds, userIdsOption);
        var mails = Options.SplitList(emails, emailsOption);
        if (ids.Count == 0 && mails.Count == 0)
        {
            throw new AdminCli.Core.Errors.UsageException($"需要 {userIdsOption} 或 {emailsOption} 之一。");
        }
        return new T { UserIds = ids, Emails = mails };
    }

    /// <summary>Checks the envelope and captures the pagination of the last fetched page (for --all output).</summary>
    private static ListUsersData? ToCheckedData(ListUsersResponse response, ref TraePagination? pagination)
    {
        TraeEnvelope.Check(response);
        pagination = response.Data?.Pagination;
        return response.Data;
    }
}
