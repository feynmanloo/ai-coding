using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>企业成员（/users 旧路径，单成员操作）。</summary>
internal sealed class UsersCommands(WorkBuddyContext wb, CliOutput output)
{
    /// <summary>查询企业成员列表（旧 /users 路径）。</summary>
    /// <param name="page">页码，默认 1。</param>
    /// <param name="pageSize">每页大小，默认 10。</param>
    /// <param name="keyword">按 uid 或企业昵称模糊匹配。</param>
    /// <param name="dep">部门 ID 过滤。</param>
    /// <param name="includeSubtree">true/false：是否包含子部门成员。</param>
    /// <param name="isRoot">true/false：是否查询根部门/无部门成员。</param>
    /// <param name="pluginEnabled">插件启用状态：0 未启用 / 1 已启用。</param>
    /// <param name="useCache">true/false：是否使用缓存。</param>
    /// <param name="exactMatch">true/false：keyword 是否精确匹配。</param>
    /// <param name="all">自动翻页聚合所有页。</param>
    /// <param name="maxItems">配合 --all，在达到该数量时停止。</param>
    [Command("list")]
    public async Task List(int? page = null, int? pageSize = null, string? keyword = null,
        string? dep = null, string? includeSubtree = null, string? isRoot = null,
        int? pluginEnabled = null, string? useCache = null, string? exactMatch = null,
        bool all = false, int? maxItems = null, CancellationToken cancellationToken = default)
    {
        var eid = wb.EnterpriseId;
        bool? includeSubtreeValue = Options.ParseBool(includeSubtree, "--include-subtree");
        bool? isRootValue = Options.ParseBool(isRoot, "--is-root");
        bool? useCacheValue = Options.ParseBool(useCache, "--use-cache");
        bool? exactMatchValue = Options.ParseBool(exactMatch, "--exact-match");

        async Task<ListEnterpriseUsersResponseData> Fetch(int p, CancellationToken ct)
        {
            var resp = await wb.Client.Members.ListEnterpriseUsersAsync(eid, p, pageSize, keyword, dep,
                includeSubtreeValue, isRootValue, pluginEnabled, useCacheValue, exactMatchValue, WorkBuddyContext.Read, ct);
            return WorkBuddyEnvelope.Unwrap(resp.Code, resp.Msg, resp.RequestId, resp.Data!)!;
        }

        if (!all)
        {
            var data = await Fetch(page ?? 1, cancellationToken);
            output.Write(data, WorkBuddyJson.Data<ListEnterpriseUsersResponseData>());
            return;
        }

        var size = pageSize ?? 10;
        var items = await PageNumberPager.CollectAsync(
            Fetch, d => d.Users, size, startPage: page ?? 1, maxItems: maxItems, cancellationToken: cancellationToken);
        output.Write(new ListEnterpriseUsersResponseData { Users = items }, WorkBuddyJson.Data<ListEnterpriseUsersResponseData>());
    }

    /// <summary>修改企业用户信息（请求体 schema：UpdateEnterpriseUserRequest）。</summary>
    /// <param name="userId">企业用户 ID。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("update")]
    public async Task Update(string userId, string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<UpdateEnterpriseUserRequest>())
            : throw new UsageException("users update 需要通过 --body 提供 UpdateEnterpriseUserRequest JSON。");
        var resp = await wb.Client.Members.UpdateEnterpriseUserAsync(wb.EnterpriseId, userId, request,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    /// <summary>删除企业用户。</summary>
    /// <param name="userId">企业用户 ID。</param>
    [Command("delete")]
    public async Task Delete(string userId, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Members.DeleteEnterpriseUserAsync(wb.EnterpriseId, userId,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    /// <summary>修改企业用户密码。</summary>
    /// <param name="userId">企业用户 ID。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("set-password")]
    public async Task SetPassword(string userId, string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<UpdateEnterpriseUserPasswordRequest>())
            : throw new UsageException("users set-password 需要通过 --body 提供 UpdateEnterpriseUserPasswordRequest JSON。");
        var resp = await wb.Client.Members.UpdateEnterpriseUserPasswordAsync(wb.EnterpriseId, userId, request,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }
}
