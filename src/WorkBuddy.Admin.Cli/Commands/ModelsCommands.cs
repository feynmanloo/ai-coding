using System.Text.Json.Serialization.Metadata;
using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>模型管理（/openapi/models 域：内置 / 自定义 / 统一模型与可见范围）。</summary>
internal sealed class ModelsCommands(WorkBuddyContext wb, CliOutput output)
{
    /// <summary>查询企业内置模型列表（含启停状态、可见范围与白名单）。</summary>
    [Command("builtin list")]
    public async Task BuiltinList(CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Models.ListBuiltinModelsAsync(wb.EnterpriseId,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId,
            resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<ListBuiltinModelsResponseData>());
    }

    /// <summary>启用或禁用指定的内置模型（UPSERT 语义，首次调用自动创建覆盖配置；变更 1~5 分钟内生效）。</summary>
    /// <param name="modelId">内置模型 ID，如 gpt-4o。</param>
    /// <param name="enabled">目标状态：true 或 false（必填）。</param>
    [Command("builtin toggle")]
    public async Task BuiltinToggle(string modelId, string enabled, CancellationToken cancellationToken = default)
    {
        var value = ParseBool(Options.Required(enabled, "--enabled"), "--enabled");
        var resp = await wb.Client.Models.ToggleBuiltinModelAsync(wb.EnterpriseId, modelId, value,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    /// <summary>设置内置模型的可见范围（事务式先删后插；请求体 schema：SetBuiltinModelVisibilityRequest）。</summary>
    /// <param name="modelId">内置模型 ID，如 gpt-4o。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("builtin set-visibility")]
    public async Task BuiltinSetVisibility(string modelId, string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<SetBuiltinModelVisibilityRequest>())
            : throw new UsageException("models builtin set-visibility 需要通过 --body 提供 SetBuiltinModelVisibilityRequest JSON。");
        var resp = await wb.Client.Models.SetBuiltinModelVisibilityAsync(wb.EnterpriseId, modelId, request,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    /// <summary>分页查询企业自定义模型列表（列表不含 apiKey；脱敏后的 apiKey 需调用详情接口）。</summary>
    /// <param name="pageNum">页码，默认 1。</param>
    /// <param name="pageSize">每页大小，默认 20。</param>
    /// <param name="all">自动翻页聚合所有页。</param>
    /// <param name="maxItems">配合 --all，在达到该数量时停止。</param>
    [Command("custom list")]
    public async Task CustomList(int? pageNum = null, int? pageSize = null, bool all = false,
        int? maxItems = null, CancellationToken cancellationToken = default)
    {
        var eid = wb.EnterpriseId;

        async Task<ListCustomModelsResponseData> Fetch(int page, CancellationToken ct)
        {
            var resp = await wb.Client.Models.ListCustomModelsAsync(eid, page, pageSize,
                WorkBuddyContext.Read, ct);
            return WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId,
                resp.Value2?.Data!)!;
        }

        if (!all)
        {
            var data = await Fetch(pageNum ?? 1, cancellationToken);
            output.Write(data, WorkBuddyJson.Data<ListCustomModelsResponseData>());
            return;
        }

        var size = pageSize ?? 20;
        var items = await PageNumberPager.CollectAsync(
            Fetch, d => d.Items, size, d => d.TotalCount is { } tc ? (int?)((tc + size - 1) / size) : null,
            startPage: pageNum ?? 1, maxItems: maxItems, cancellationToken: cancellationToken);
        output.Write(new ListCustomModelsResponseData { Items = items, TotalCount = items.Count, PageNum = 1, PageSize = size },
            WorkBuddyJson.Data<ListCustomModelsResponseData>());
    }

    /// <summary>新增自定义模型（请求体 schema：CreateCustomModelRequest；创建前会对 baseUrl/apiKey 做连通性测试）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("custom create")]
    public async Task CustomCreate(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<CreateCustomModelRequest>())
            : throw new UsageException("models custom create 是写操作，请通过 --body 提供 CreateCustomModelRequest JSON。");
        var resp = await wb.Client.Models.CreateCustomModelAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId,
            resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<CreateCustomModelResponseData>());
    }

    /// <summary>查询单个自定义模型详情（含脱敏后的 apiKeyMasked；模型不存在时返回 404）。</summary>
    /// <param name="modelId">自定义模型 ID。</param>
    [Command("custom get")]
    public async Task CustomGet(string modelId, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Models.GetCustomModelAsync(wb.EnterpriseId, modelId,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId,
            resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<GetCustomModelResponseData>());
    }

    /// <summary>删除自定义模型（同时清理其可见范围白名单；模型不存在时返回 404）。</summary>
    /// <param name="modelId">自定义模型 ID。</param>
    [Command("custom delete")]
    public async Task CustomDelete(string modelId, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Models.DeleteCustomModelAsync(wb.EnterpriseId, modelId,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    /// <summary>设置自定义模型的可见范围（请求体 schema：SetCustomModelVisibilityRequest）。</summary>
    /// <param name="modelId">自定义模型 ID。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("custom set-visibility")]
    public async Task CustomSetVisibility(string modelId, string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<SetCustomModelVisibilityRequest>())
            : throw new UsageException("models custom set-visibility 需要通过 --body 提供 SetCustomModelVisibilityRequest JSON。");
        var resp = await wb.Client.Models.SetCustomModelVisibilityAsync(wb.EnterpriseId, modelId, request,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    /// <summary>查询指定用户在当前企业下最终可用的模型列表（综合内置/自定义模型管控与模型策略）。</summary>
    /// <param name="userId">用户 UUID；用户不存在或无可用模型时返回空列表。</param>
    [Command("available")]
    public async Task Available(string userId, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Models.ListAvailableModelsAsync(wb.EnterpriseId, userId,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId,
            resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<ListAvailableModelsResponseData>());
    }

    /// <summary>分页查询统一模型列表（内置 + 自定义，可按来源 / 启停 / 厂商过滤）。</summary>
    /// <param name="source">模型来源过滤：all / builtin / custom，默认不过滤。</param>
    /// <param name="pageNum">页码，默认 1。</param>
    /// <param name="pageSize">每页大小，默认 20。</param>
    /// <param name="enabled">启停状态过滤：true 或 false，默认不过滤。</param>
    /// <param name="provider">按模型厂商（如 openai / azure / other）过滤。</param>
    /// <param name="all">自动翻页聚合所有页。</param>
    /// <param name="maxItems">配合 --all，在达到该数量时停止。</param>
    [Command("list")]
    public async Task List(string? source = null, int? pageNum = null, int? pageSize = null,
        string? enabled = null, string? provider = null, bool all = false, int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var eid = wb.EnterpriseId;
        var sourceValue = Options.ParseEnum(source, ListModelsSourceExtensions.ToEnum,
            ListModelsSourceExtensions.ToValueString, "--source");
        bool? enabledValue = string.IsNullOrWhiteSpace(enabled)
            ? null
            : ParseBool(Options.Required(enabled, "--enabled"), "--enabled");

        async Task<ListModelsResponseData> Fetch(int page, CancellationToken ct)
        {
            var resp = await wb.Client.Models.ListModelsAsync(eid, sourceValue, page, pageSize, enabledValue, provider,
                WorkBuddyContext.Read, ct);
            return WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId,
                resp.Value2?.Data!)!;
        }

        if (!all)
        {
            var data = await Fetch(pageNum ?? 1, cancellationToken);
            output.Write(data, WorkBuddyJson.Data<ListModelsResponseData>());
            return;
        }

        var size = pageSize ?? 20;
        var items = await PageNumberPager.CollectAsync(
            Fetch, d => d.Items, size, d => d.TotalCount is { } tc ? (int?)((tc + size - 1) / size) : null,
            startPage: pageNum ?? 1, maxItems: maxItems, cancellationToken: cancellationToken);
        output.Write(new ListModelsResponseData { Items = items, TotalCount = items.Count, PageNum = 1, PageSize = size },
            WorkBuddyJson.Data<ListModelsResponseData>());
    }

    /// <summary>查询单个模型详情（按 modelId，支持内置与自定义模型）。</summary>
    /// <param name="modelId">模型 ID。</param>
    [Command("get")]
    public async Task Get(string modelId, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Models.GetModelAsync(wb.EnterpriseId, modelId,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId,
            resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<GetModelResponseData>());
    }

    /// <summary>启用或禁用指定模型（按 modelId，支持内置与自定义模型）。</summary>
    /// <param name="modelId">模型 ID。</param>
    /// <param name="enabled">目标状态：true 或 false（必填）。</param>
    [Command("toggle")]
    public async Task Toggle(string modelId, string enabled, CancellationToken cancellationToken = default)
    {
        var value = ParseBool(Options.Required(enabled, "--enabled"), "--enabled");
        var resp = await wb.Client.Models.ToggleModelAsync(wb.EnterpriseId, modelId, value,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    /// <summary>设置指定模型的可见范围（按 modelId，支持内置与自定义模型；请求体 schema：SetModelVisibilityRequest）。</summary>
    /// <param name="modelId">模型 ID。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("set-visibility")]
    public async Task SetVisibility(string modelId, string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<SetModelVisibilityRequest>())
            : throw new UsageException("models set-visibility 需要通过 --body 提供 SetModelVisibilityRequest JSON。");
        var resp = await wb.Client.Models.SetModelVisibilityAsync(wb.EnterpriseId, modelId, request,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    private static bool ParseBool(string value, string option) => value.ToLowerInvariant() switch
    {
        "true" => true,
        "false" => false,
        _ => throw new UsageException($"{option} 取值无效：'{value}'。可选值：true, false。"),
    };
}
