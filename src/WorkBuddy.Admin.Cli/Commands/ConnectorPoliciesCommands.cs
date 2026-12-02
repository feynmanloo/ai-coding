using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>连接器策略（/openapi/connector-policies）域：按 allow / deny 策略控制连接器或其工具的使用范围。策略接口同样挂在生成的 Connectors 子客户端上。</summary>
internal sealed class ConnectorPoliciesCommands(WorkBuddyContext wb, CliOutput output)
{
    private static T RequireBody<T>(string? body, string command) where T : class
    {
        if (body is null)
        {
            throw new UsageException($"{command} 需要通过 --body 提供 {typeof(T).Name} JSON（内联、@文件 或 - 表示标准输入）。");
        }
        return BodyReader.Read(body, WorkBuddyJson.Request<T>());
    }

    /// <summary>分页查询连接器策略列表，返回每条策略的 ID、名称、类型（allow/deny）、条目与作用范围摘要。</summary>
    /// <param name="keyword">按策略名称模糊匹配。</param>
    /// <param name="policyType">按类型过滤：allow、deny。</param>
    /// <param name="pageNum">页码（从 1 开始，默认 1）。</param>
    /// <param name="pageSize">每页数量（默认 20，最大 200）。</param>
    /// <param name="all">自动翻页聚合所有页。</param>
    /// <param name="maxItems">配合 --all，在达到该数量时停止。</param>
    [Command("list")]
    public async Task List(string? keyword = null, string? policyType = null,
        int? pageNum = null, int? pageSize = null, bool all = false, int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var eid = wb.EnterpriseId;
        var policyTypeValue = Options.ParseEnum(policyType, ListConnectorPoliciesPolicyTypeExtensions.ToEnum,
            ListConnectorPoliciesPolicyTypeExtensions.ToValueString, "--policy-type");

        async Task<ListConnectorPoliciesResponseData> Fetch(int page, CancellationToken ct)
        {
            var resp = await wb.Client.Connectors.ListConnectorPoliciesAsync(eid, keyword, policyTypeValue,
                page, pageSize, WorkBuddyContext.Read, ct);
            return WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data)!;
        }

        if (!all)
        {
            var data = await Fetch(pageNum ?? 1, cancellationToken);
            output.Write(data, WorkBuddyJson.Data<ListConnectorPoliciesResponseData>());
            return;
        }

        var size = pageSize ?? 20;
        var items = await PageNumberPager.CollectAsync(
            Fetch, d => d.Items, size, d => d.Total is { } t ? (int?)((t + size - 1) / size) : null,
            startPage: pageNum ?? 1, maxItems: maxItems, cancellationToken: cancellationToken);
        output.Write(new ListConnectorPoliciesResponseData { Items = items, Total = items.Count },
            WorkBuddyJson.Data<ListConnectorPoliciesResponseData>());
    }

    /// <summary>创建连接器策略（请求体 schema：CreateConnectorPolicyRequest；需提供 name、policyType、items 与 scopes）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("create")]
    public async Task Create(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<CreateConnectorPolicyRequest>(body, "connector-policies create");
        var resp = await wb.Client.Connectors.CreateConnectorPolicyAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<CreateConnectorPolicyResponseData>());
    }

    /// <summary>查询某用户当前生效的连接器权限（POST 只读查询；请求体 schema：QueryConnectorPolicyPermissionRequest，按 userId 或 oneidAliasId）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("permission query")]
    public async Task PermissionQuery(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<QueryConnectorPolicyPermissionRequest>(body, "connector-policies permission query");
        var resp = await wb.Client.Connectors.QueryConnectorPolicyPermissionAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<QueryConnectorPolicyPermissionResponseData>());
    }

    /// <summary>查询单条连接器策略详情。</summary>
    /// <param name="policyId">策略 ID。</param>
    [Command("get")]
    public async Task Get(long policyId, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Connectors.GetConnectorPolicyAsync(wb.EnterpriseId, policyId,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<ConnectorPolicySummary>());
    }

    /// <summary>更新连接器策略（请求体 schema：UpdateConnectorPolicyRequest；name / policyType / items / scopes 均为可选更新字段）。</summary>
    /// <param name="policyId">策略 ID。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("update")]
    public async Task Update(long policyId, string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<UpdateConnectorPolicyRequest>(body, "connector-policies update");
        var resp = await wb.Client.Connectors.UpdateConnectorPolicyAsync(wb.EnterpriseId, policyId, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<UpdateConnectorPolicyResponseData>());
    }

    /// <summary>删除连接器策略（成功响应无内容，输出 {}）。</summary>
    /// <param name="policyId">策略 ID。</param>
    [Command("delete")]
    public async Task Delete(long policyId, CancellationToken cancellationToken = default)
    {
        await wb.Client.Connectors.DeleteConnectorPolicyAsync(wb.EnterpriseId, policyId,
            WorkBuddyContext.Write, cancellationToken);
        output.WriteRaw("{}");
    }
}
