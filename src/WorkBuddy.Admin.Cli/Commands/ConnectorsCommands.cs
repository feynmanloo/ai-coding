using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>连接器（/openapi/connectors）域：MCP 连接器的增删改查、启停、可见范围、认证凭据、MCP 与网关配置。连接器管理域要求企业应用 API Key（个人 Key 返回 403）。</summary>
internal sealed class ConnectorsCommands(WorkBuddyContext wb, CliOutput output)
{
    private static T RequireBody<T>(string? body, string command) where T : class
    {
        if (body is null)
        {
            throw new UsageException($"{command} 是写操作，请通过 --body 提供 {typeof(T).Name} JSON（内联、@文件 或 - 表示标准输入）。");
        }
        return BodyReader.Read(body, WorkBuddyJson.Request<T>());
    }

    private static bool ParseBool(string value, string option) =>
        bool.TryParse(value.Trim(), out var parsed) ? parsed
            : throw new UsageException($"{option} 取值无效：'{value}'。可选值：true、false。");

    /// <summary>分页查询连接器列表，返回每个连接器的标识、名称、来源（builtin/custom）、启用状态与可见范围摘要。</summary>
    /// <param name="source">按来源过滤：all、builtin、custom。</param>
    /// <param name="keyword">按名称模糊匹配。</param>
    /// <param name="status">按状态过滤：active、disabled。</param>
    /// <param name="pageNum">页码（从 1 开始，默认 1）。</param>
    /// <param name="pageSize">每页数量（默认 20，最大 500）。</param>
    /// <param name="all">自动翻页聚合所有页。</param>
    /// <param name="maxItems">配合 --all，在达到该数量时停止。</param>
    [Command("list")]
    public async Task List(string? source = null, string? keyword = null, string? status = null,
        int? pageNum = null, int? pageSize = null, bool all = false, int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var eid = wb.EnterpriseId;
        var sourceValue = Options.ParseEnum(source, ListConnectorsSourceExtensions.ToEnum,
            ListConnectorsSourceExtensions.ToValueString, "--source");
        var statusValue = Options.ParseEnum(status, ListConnectorsStatusExtensions.ToEnum,
            ListConnectorsStatusExtensions.ToValueString, "--status");

        async Task<ListConnectorsResponseData> Fetch(int page, CancellationToken ct)
        {
            var resp = await wb.Client.Connectors.ListConnectorsAsync(eid, sourceValue, keyword, statusValue,
                page, pageSize, WorkBuddyContext.Read, ct);
            return WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data)!;
        }

        if (!all)
        {
            var data = await Fetch(pageNum ?? 1, cancellationToken);
            output.Write(data, WorkBuddyJson.Data<ListConnectorsResponseData>());
            return;
        }

        var size = pageSize ?? 20;
        var items = await PageNumberPager.CollectAsync(
            Fetch, d => d.Items, size, d => d.Total is { } t ? (int?)((t + size - 1) / size) : null,
            startPage: pageNum ?? 1, maxItems: maxItems, cancellationToken: cancellationToken);
        output.Write(new ListConnectorsResponseData { Items = items, Total = items.Count },
            WorkBuddyJson.Data<ListConnectorsResponseData>());
    }

    /// <summary>创建自建连接器（请求体 schema：CreateConnectorRequest；需提供 name 与 authType，可选 MCP / 网关配置）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("create")]
    public async Task Create(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<CreateConnectorRequest>(body, "connectors create");
        var resp = await wb.Client.Connectors.CreateConnectorAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<CreateConnectorResponseData>());
    }

    /// <summary>获取 OAuth 授权跳转链接（仅 authType 为 oauth 的连接器），用于引导用户完成第三方授权。</summary>
    /// <param name="connectorRef">连接器标识（内置为 connectorId，自建为 registry name）。</param>
    [Command("oauth-redirect-url")]
    public async Task OauthRedirectUrl(string connectorRef, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Connectors.GetConnectorOauthRedirectUrlAsync(wb.EnterpriseId, connectorRef,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<GetConnectorOauthRedirectUrlResponseData>());
    }

    /// <summary>批量启停连接器（请求体 schema：BatchToggleConnectorsRequest；单条失败不影响其余条目，结果含失败明细）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("batch-toggle")]
    public async Task BatchToggle(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<BatchToggleConnectorsRequest>(body, "connectors batch-toggle");
        var resp = await wb.Client.Connectors.BatchToggleConnectorsAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<BatchToggleConnectorsResponseData>());
    }

    /// <summary>查询单个连接器详情（含认证、MCP、网关配置摘要）。</summary>
    /// <param name="connectorRef">连接器标识（内置为 connectorId，自建为 registry name）。</param>
    [Command("get")]
    public async Task Get(string connectorRef, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Connectors.GetConnectorAsync(wb.EnterpriseId, connectorRef,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<GetConnectorResponseData>());
    }

    /// <summary>更新自建连接器（请求体 schema：UpdateConnectorRequest；内置连接器仅支持部分字段更新）。</summary>
    /// <param name="connectorRef">连接器标识（内置为 connectorId，自建为 registry name）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("update")]
    public async Task Update(string connectorRef, string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<UpdateConnectorRequest>(body, "connectors update");
        var resp = await wb.Client.Connectors.UpdateConnectorAsync(wb.EnterpriseId, connectorRef, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<UpdateConnectorResponseData>());
    }

    /// <summary>删除自建连接器（内置连接器返回 400；成功响应无内容，输出 {}）。</summary>
    /// <param name="connectorRef">连接器标识（自建为 registry name）。</param>
    [Command("delete")]
    public async Task Delete(string connectorRef, CancellationToken cancellationToken = default)
    {
        await wb.Client.Connectors.DeleteConnectorAsync(wb.EnterpriseId, connectorRef,
            WorkBuddyContext.Write, cancellationToken);
        output.WriteRaw("{}");
    }

    /// <summary>启停单个连接器。</summary>
    /// <param name="connectorRef">连接器标识（内置为 connectorId，自建为 registry name）。</param>
    /// <param name="enabled">目标状态：true 启用 / false 停用。</param>
    [Command("toggle")]
    public async Task Toggle(string connectorRef, string enabled, CancellationToken cancellationToken = default)
    {
        var enabledValue = ParseBool(enabled, "--enabled");
        var resp = await wb.Client.Connectors.ToggleConnectorAsync(wb.EnterpriseId, connectorRef, enabledValue,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<ToggleConnectorResponseData>());
    }

    /// <summary>查询连接器的可见范围（哪些部门 / 成员可以使用该连接器）。</summary>
    /// <param name="connectorRef">连接器标识（内置为 connectorId，自建为 registry name）。</param>
    [Command("get-visibility")]
    public async Task GetVisibility(string connectorRef, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Connectors.GetConnectorVisibilityAsync(wb.EnterpriseId, connectorRef,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<GetConnectorVisibilityResponseData>());
    }

    /// <summary>设置连接器的可见范围（请求体 schema：SetConnectorVisibilityRequest；visibilityType + scopes）。</summary>
    /// <param name="connectorRef">连接器标识（内置为 connectorId，自建为 registry name）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("set-visibility")]
    public async Task SetVisibility(string connectorRef, string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<SetConnectorVisibilityRequest>(body, "connectors set-visibility");
        var resp = await wb.Client.Connectors.SetConnectorVisibilityAsync(wb.EnterpriseId, connectorRef, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<SetConnectorVisibilityResponseData>());
    }

    /// <summary>查询连接器认证凭据的只读视图（敏感值固定脱敏为 ********）。</summary>
    /// <param name="connectorRef">连接器标识（内置为 connectorId，自建为 registry name）。</param>
    [Command("get-credential")]
    public async Task GetCredential(string connectorRef, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Connectors.GetConnectorCredentialAsync(wb.EnterpriseId, connectorRef,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<ConnectorCredential>());
    }

    /// <summary>更新连接器认证凭据（请求体 schema：UpdateConnectorCredentialRequest；返回更新后的只读视图）。</summary>
    /// <param name="connectorRef">连接器标识（内置为 connectorId，自建为 registry name）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("set-credential")]
    public async Task SetCredential(string connectorRef, string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<UpdateConnectorCredentialRequest>(body, "connectors set-credential");
        var resp = await wb.Client.Connectors.UpdateConnectorCredentialAsync(wb.EnterpriseId, connectorRef, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<ConnectorCredential>());
    }

    /// <summary>查询连接器的 MCP 配置（传输方式、命令 / URL、环境变量等）。</summary>
    /// <param name="connectorRef">连接器标识（内置为 connectorId，自建为 registry name）。</param>
    [Command("get-mcp")]
    public async Task GetMcp(string connectorRef, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Connectors.GetConnectorMcpAsync(wb.EnterpriseId, connectorRef,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<ConnectorMCPConfig>());
    }

    /// <summary>更新连接器的 MCP 配置（请求体 schema：UpdateConnectorMcpRequest；仅支持自建连接器，返回更新后的配置）。</summary>
    /// <param name="connectorRef">连接器标识（自建为 registry name）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("set-mcp")]
    public async Task SetMcp(string connectorRef, string? body = null, CancellationToken cancellationToken = default)
    {
        var request = RequireBody<UpdateConnectorMcpRequest>(body, "connectors set-mcp");
        var resp = await wb.Client.Connectors.UpdateConnectorMcpAsync(wb.EnterpriseId, connectorRef, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<ConnectorMCPConfig>());
    }

    /// <summary>查询连接器的网关配置（路由解析结果；修改后建议调用本命令确认解析结果）。</summary>
    /// <param name="connectorRef">连接器标识（内置为 connectorId，自建为 registry name）。</param>
    [Command("get-gateway")]
    public async Task GetGateway(string connectorRef, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Connectors.GetConnectorGatewayAsync(wb.EnterpriseId, connectorRef,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data);
        output.Write(data, WorkBuddyJson.Data<ConnectorGatewayConfig>());
    }
}
