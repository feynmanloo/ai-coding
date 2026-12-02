using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>企业成员（/openapi/members 现代路径）。</summary>
internal sealed class MembersCommands(WorkBuddyContext wb, CliOutput output)
{
    /// <summary>分页查询企业成员列表，返回每个成员的 userId、企业用户名、邮箱、所属部门及加入时间。</summary>
    /// <param name="pageNum">页码，从 1 开始。</param>
    /// <param name="pageSize">每页大小（最大 200）。</param>
    /// <param name="keyword">按用户名/邮箱模糊匹配。</param>
    /// <param name="oneidAliasIds">逗号分隔的 OneID alias ID 列表。</param>
    /// <param name="all">自动翻页聚合所有页。</param>
    /// <param name="maxItems">配合 --all，在达到该数量时停止。</param>
    [Command("list")]
    public async Task List(int? pageNum = null, int? pageSize = null, string? keyword = null,
        string? oneidAliasIds = null, bool all = false, int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var eid = wb.EnterpriseId;
        IList<string>? aliases = oneidAliasIds?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        async Task<ListOpenApiMembersResponseData> Fetch(int page, CancellationToken ct)
        {
            var resp = await wb.Client.Members.ListOpenApiMembersAsync(eid, page, pageSize, keyword, aliases,
                WorkBuddyContext.Read, ct);
            return WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        }

        if (!all)
        {
            var data = await Fetch(pageNum ?? 1, cancellationToken);
            output.Write(data, WorkBuddyJson.Data<ListOpenApiMembersResponseData>());
            return;
        }

        var size = pageSize ?? 20;
        var items = await PageNumberPager.CollectAsync(
            Fetch, d => d.Items, size, d => d.TotalCount is { } tc ? (int?)((tc + size - 1) / size) : null,
            startPage: pageNum ?? 1, maxItems: maxItems, cancellationToken: cancellationToken);
        output.Write(new ListOpenApiMembersResponseData { Items = items, TotalCount = items.Count, PageSize = size },
            WorkBuddyJson.Data<ListOpenApiMembersResponseData>());
    }

    /// <summary>批量添加企业成员（请求体 schema：AddOpenApiMembersRequest）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    /// <param name="grantLicense">true/false：是否同时为新成员授予 License（--body 中已有该字段时忽略）。</param>
    [Command("add")]
    public async Task Add(string? body = null, string? grantLicense = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<AddOpenApiMembersRequest>())
            : throw new UsageException("members add 是批量写操作，请通过 --body 提供 AddOpenApiMembersRequest JSON。");
        if (Options.ParseBool(grantLicense, "--grant-license") is { } g && request.GrantLicense is null)
        {
            request.GrantLicense = g;
        }

        var resp = await wb.Client.Members.AddOpenApiMembersAsync(wb.EnterpriseId, request, WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<AddOpenApiMembersResponseData>());
    }
}
