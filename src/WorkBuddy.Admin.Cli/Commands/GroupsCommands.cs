using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>用户组管理（/openapi/groups 路径）。注意：席位/权限已开始或已完成迁至 OneID 的企业，写接口返回 HTTP 403（业务码 10108），请改用 OneID 管理用户组。</summary>
internal sealed class GroupsCommands(WorkBuddyContext wb, CliOutput output)
{
    /// <summary>分页查询企业内的用户组列表，支持按名称模糊匹配。</summary>
    /// <param name="page">页码，默认 1。</param>
    /// <param name="pageSize">每页大小，默认 20。</param>
    /// <param name="keyword">按组名模糊匹配。</param>
    /// <param name="all">自动翻页聚合所有页。</param>
    /// <param name="maxItems">配合 --all，在达到该数量时停止。</param>
    [Command("list")]
    public async Task List(int? page = null, int? pageSize = null, string? keyword = null,
        bool all = false, int? maxItems = null, CancellationToken cancellationToken = default)
    {
        var eid = wb.EnterpriseId;

        async Task<ListGroupsResponseData?> Fetch(int p, CancellationToken ct)
        {
            var resp = await wb.Client.Groups.ListGroupsAsync(eid, p, pageSize, keyword, WorkBuddyContext.Read, ct);
            return WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        }

        if (!all)
        {
            var data = await Fetch(page ?? 1, cancellationToken);
            output.Write(data, WorkBuddyJson.Data<ListGroupsResponseData>());
            return;
        }

        var size = pageSize ?? 20;
        var items = await PageNumberPager.CollectAsync(
            Fetch, d => d?.Items, size, d => d?.TotalCount is { } tc ? (int?)((tc + size - 1) / size) : null,
            startPage: page ?? 1, maxItems: maxItems, cancellationToken: cancellationToken);
        output.Write(new ListGroupsResponseData { Items = items, TotalCount = items.Count, Page = page ?? 1, PageSize = size },
            WorkBuddyJson.Data<ListGroupsResponseData>());
    }

    /// <summary>查询用户组详情（组 ID、名称、描述、成员数、关联部门节点）。</summary>
    /// <param name="groupId">用户组 ID。</param>
    [Command("get")]
    public async Task Get(string groupId, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Groups.GetGroupAsync(wb.EnterpriseId, groupId, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<GetGroupResponseData>());
    }

    /// <summary>分页查询用户组成员列表。</summary>
    /// <param name="groupId">用户组 ID。</param>
    /// <param name="page">页码，默认 1。</param>
    /// <param name="pageSize">每页大小，默认 20。</param>
    /// <param name="keyword">按成员名称模糊匹配。</param>
    /// <param name="all">自动翻页聚合所有页。</param>
    /// <param name="maxItems">配合 --all，在达到该数量时停止。</param>
    [Command("members list")]
    public async Task ListMembers(string groupId, int? page = null, int? pageSize = null, string? keyword = null,
        bool all = false, int? maxItems = null, CancellationToken cancellationToken = default)
    {
        var eid = wb.EnterpriseId;

        async Task<ListGroupMembersResponseData?> Fetch(int p, CancellationToken ct)
        {
            var resp = await wb.Client.Groups.ListGroupMembersAsync(eid, groupId, p, pageSize, keyword, WorkBuddyContext.Read, ct);
            return WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        }

        if (!all)
        {
            var data = await Fetch(page ?? 1, cancellationToken);
            output.Write(data, WorkBuddyJson.Data<ListGroupMembersResponseData>());
            return;
        }

        var size = pageSize ?? 20;
        var items = await PageNumberPager.CollectAsync(
            Fetch, d => d?.Items, size, d => d?.TotalCount is { } tc ? (int?)((tc + size - 1) / size) : null,
            startPage: page ?? 1, maxItems: maxItems, cancellationToken: cancellationToken);
        output.Write(new ListGroupMembersResponseData { Items = items, TotalCount = items.Count },
            WorkBuddyJson.Data<ListGroupMembersResponseData>());
    }

    /// <summary>批量添加用户组成员或部门（请求体 schema：AddGroupMembersRequest，支持 userIds / oneidAliasIds / orgNodeIds）。已迁 OneID 的企业返回 403（业务码 10108）。</summary>
    /// <param name="groupId">用户组 ID。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("members add")]
    public async Task AddMembers(string groupId, string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<AddGroupMembersRequest>())
            : throw new UsageException("groups members add 是批量写操作，请通过 --body 提供 AddGroupMembersRequest JSON。");
        var resp = await wb.Client.Groups.AddGroupMembersAsync(wb.EnterpriseId, groupId, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<AddGroupMembersResponseData>());
    }

    /// <summary>批量移除用户组成员或部门（请求体 schema：RemoveGroupMembersRequest，支持 userIds / oneidAliasIds / orgNodeIds）。已迁 OneID 的企业返回 403（业务码 10108）。</summary>
    /// <param name="groupId">用户组 ID。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("members remove")]
    public async Task RemoveMembers(string groupId, string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<RemoveGroupMembersRequest>())
            : throw new UsageException("groups members remove 是批量写操作，请通过 --body 提供 RemoveGroupMembersRequest JSON。");
        var resp = await wb.Client.Groups.RemoveGroupMembersAsync(wb.EnterpriseId, groupId, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<RemoveGroupMembersResponseData>());
    }

    /// <summary>将用户组当前成员全量替换为指定成员列表（请求体 schema：ReplaceGroupMembersRequest）。code=0 不代表全部成功，请检查响应中的 failedItems；已迁 OneID 的企业返回 403（业务码 10108）。</summary>
    /// <param name="groupId">用户组 ID。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("members replace")]
    public async Task ReplaceMembers(string groupId, string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<ReplaceGroupMembersRequest>())
            : throw new UsageException("groups members replace 是批量写操作，请通过 --body 提供 ReplaceGroupMembersRequest JSON。");
        var resp = await wb.Client.Groups.ReplaceGroupMembersAsync(wb.EnterpriseId, groupId, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<ReplaceGroupMembersResponseData>());
    }
}
