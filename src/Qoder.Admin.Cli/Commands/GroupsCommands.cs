using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;

namespace Qoder.Admin.Cli.Commands;

/// <summary>群组（用户组）管理。成员相关操作使用用户 ID（成员 API 返回的 userId），而非组织成员 ID。</summary>
internal sealed class GroupsCommands(QoderContext qoder, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>列出群组（游标分页）。source 为 manual 的群组可写；其他来源（如 scim）只读（isManaged: true）。需 Enterprise 且已开通群组能力。</summary>
    /// <param name="source">精确匹配来源，例如 manual 或 scim。</param>
    /// <param name="externalId">精确匹配外部群组 ID。</param>
    /// <param name="syncType">精确匹配同步类型。</param>
    /// <param name="userId">仅返回包含该用户 ID（userId，非组织成员 ID）的群组。</param>
    /// <param name="keyword">在群组名称或描述中不区分大小写匹配。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("list")]
    public async Task List(
        string? source = null,
        string? externalId = null,
        string? syncType = null,
        string? userId = null,
        string? keyword = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        Task<ListGroupsResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.Groups.ListGroupsAsync(orgId, source, externalId, syncType, userId, keyword, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListGroupsResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Groups, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListGroupsResponse { Groups = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.ListGroupsResponse);
    }

    /// <summary>获取群组。</summary>
    /// <param name="groupId">群组 ID。</param>
    [Command("get")]
    public async Task Get(string groupId, CancellationToken cancellationToken = default)
    {
        var group = await qoder.Client.Groups.GetGroupAsync(qoder.OrgId, groupId, QoderContext.Read, cancellationToken);
        output.Write(group, Json.Group);
    }

    /// <summary>创建群组（写操作）。创建手动管理群组；名称不得与有效手动群组重复（409）；任一用户 ID 无效或非本组织成员则整体失败。</summary>
    /// <param name="displayName">群组名称（去除首尾空格后不能为空）。</param>
    /// <param name="description">群组描述。</param>
    /// <param name="userIds">初始成员的用户 ID（成员 API 返回的 userId，非组织成员 ID），逗号分隔；省略则创建空群组，重复值自动去重。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("create")]
    public async Task Create(
        string? displayName = null,
        string? description = null,
        string[]? userIds = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.CreateGroupRequest)
            : new CreateGroupRequest
            {
                DisplayName = Options.Required(displayName, "--display-name"),
                Description = description,
                UserIds = userIds,
            };

        var created = await qoder.Client.Groups.CreateGroupAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(created, Json.Group);
    }

    /// <summary>更新群组（写操作）。仅手动管理群组可更新（同步/外部托管群组返回 400 OrganizationGroupSCIMReadOnly）；未传字段保持不变。</summary>
    /// <param name="groupId">群组 ID。</param>
    /// <param name="displayName">新名称（去除首尾空格后不能为空；重名可能返回 409）。</param>
    /// <param name="description">新描述；传空字符串可清空。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("update")]
    public async Task Update(
        string groupId,
        string? displayName = null,
        string? description = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.UpdateGroupRequest)
            : new UpdateGroupRequest { DisplayName = displayName, Description = description };

        var updated = await qoder.Client.Groups.UpdateGroupAsync(qoder.OrgId, groupId, request, QoderContext.Write, cancellationToken);
        output.Write(updated, Json.Group);
    }

    /// <summary>删除群组（写操作）。仅手动管理群组可删除；会删除其成员关系及绑定的访问策略，不删除组织成员。</summary>
    /// <param name="groupId">群组 ID。</param>
    [Command("delete")]
    public async Task Delete(string groupId, CancellationToken cancellationToken = default)
    {
        var result = await qoder.Client.Groups.DeleteGroupAsync(qoder.OrgId, groupId, QoderContext.Write, cancellationToken);
        output.Write(result, Json.EmptyObject);
    }

    /// <summary>列出群组成员（游标分页）。返回对象不含成员角色或计费组，如需请使用成员 API。</summary>
    /// <param name="groupId">群组 ID。</param>
    /// <param name="keyword">在成员名称或邮箱中不区分大小写匹配。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("members list")]
    public async Task MembersList(
        string groupId,
        string? keyword = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        Task<ListGroupMembersResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.Groups.ListGroupMembersAsync(orgId, groupId, keyword, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListGroupMembersResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Members, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListGroupMembersResponse { Members = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.ListGroupMembersResponse);
    }

    /// <summary>添加群组成员（写操作）。仅手动管理群组；整批校验，任一 ID 无效或非本组织成员则返回 400 且不添加任何成员；已加入的不会重复。响应最多含前 20 名成员。</summary>
    /// <param name="groupId">群组 ID。</param>
    /// <param name="userIds">用户 ID（成员 API 返回的 userId，非组织成员 ID），逗号分隔，单次 1-100 个。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("members add")]
    public async Task MembersAdd(
        string groupId,
        string[]? userIds = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.AddGroupMembersRequest)
            : new AddGroupMembersRequest { UserIds = RequiredIds(userIds, "--user-ids") };

        var result = await qoder.Client.Groups.AddGroupMembersAsync(qoder.OrgId, groupId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.AddGroupMembersResponse);
    }

    /// <summary>移除群组成员（写操作）。仅删除群组成员关系，不会将用户移出组织；任一 ID 格式错误则返回 400 且不移除任何关系，不在群组中的有效 ID 被忽略。</summary>
    /// <param name="groupId">群组 ID。</param>
    /// <param name="userIds">用户 ID（成员 API 返回的 userId，非组织成员 ID），逗号分隔，单次 1-100 个。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("members remove")]
    public async Task MembersRemove(
        string groupId,
        string[]? userIds = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.RemoveGroupMembersRequest)
            : new RemoveGroupMembersRequest { UserIds = RequiredIds(userIds, "--user-ids") };

        var result = await qoder.Client.Groups.RemoveGroupMembersAsync(qoder.OrgId, groupId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.EmptyObject);
    }

    private static string[] RequiredIds(string[]? values, string option)
    {
        var ids = (values ?? []).Select(v => v.Trim()).Where(v => v.Length > 0).ToArray();
        return ids.Length > 0 ? ids : throw new AdminCli.Core.Errors.UsageException($"缺少必填选项 {option}。");
    }
}
