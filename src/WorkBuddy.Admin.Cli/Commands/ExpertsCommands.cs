using System.Text.Json.Serialization.Metadata;
using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>企业专家（/openapi/experts，内置 + 自建，v5.10.0 起）。</summary>
internal sealed class ExpertsCommands(WorkBuddyContext wb, CliOutput output)
{
    // ───────────────────────────── experts ─────────────────────────────

    /// <summary>分页查询专家列表（内置 + 自建）。source 为必填（builtin / custom）；“全部”由调用方分两次请求。</summary>
    /// <param name="source">专家来源：builtin（内置）/ custom（自建）。</param>
    /// <param name="keyword">按名称模糊匹配。</param>
    /// <param name="categoryId">按分类 ID 过滤。</param>
    /// <param name="publishStatus">按发布状态过滤：draft / published。</param>
    /// <param name="pageNum">页码，从 1 开始，默认 1。</param>
    /// <param name="pageSize">每页大小，默认 20。</param>
    /// <param name="all">自动翻页聚合所有页。</param>
    /// <param name="maxItems">配合 --all，在达到该数量时停止。</param>
    [Command("list")]
    public async Task List(string source, string? keyword = null, long? categoryId = null,
        string? publishStatus = null, int? pageNum = null, int? pageSize = null,
        bool all = false, int? maxItems = null, CancellationToken cancellationToken = default)
    {
        var eid = wb.EnterpriseId;
        var sourceValue = Options.ParseEnum(Options.Required(source, "--source"),
            ListExpertsSourceExtensions.ToEnum, ListExpertsSourceExtensions.ToValueString, "--source")!.Value;
        var statusValue = Options.ParseEnum(publishStatus,
            ListExpertsPublishStatusExtensions.ToEnum, ListExpertsPublishStatusExtensions.ToValueString, "--publish-status");

        async Task<ListExpertsResponseData> Fetch(int page, CancellationToken ct)
        {
            var resp = await wb.Client.Experts.ListExpertsAsync(eid, sourceValue, keyword, categoryId, statusValue,
                page, pageSize, WorkBuddyContext.Read, ct);
            return WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        }

        if (!all)
        {
            var data = await Fetch(pageNum ?? 1, cancellationToken);
            output.Write(data, WorkBuddyJson.Data<ListExpertsResponseData>());
            return;
        }

        var size = pageSize ?? 20;
        var items = await PageNumberPager.CollectAsync(
            Fetch, d => d.Items, size, d => d.TotalCount is { } tc ? (int?)((tc + size - 1) / size) : null,
            startPage: pageNum ?? 1, maxItems: maxItems, cancellationToken: cancellationToken);
        output.Write(new ListExpertsResponseData { Items = items, TotalCount = items.Count, PageNum = 1, PageSize = size },
            WorkBuddyJson.Data<ListExpertsResponseData>());
    }

    /// <summary>上传自建专家（写操作，multipart）。可选上传专家包 zip（不传则按草稿创建）；publishStatus=published 时 name / displayName / categoryId / package 必填。服务端强校验 md5/sha256/size（可选传 expectedMd5 / expectedSha256 预校验）。</summary>
    /// <param name="package">专家包 ZIP 文件路径（可选，省略则按草稿创建）。</param>
    /// <param name="body">元信息 JSON（内联、@文件 或 - 表示标准输入），结构见 UploadExpertRequest：name、displayName 必填，可选 displayNameEn、professionZh、professionEn、agentName、descriptionZh、descriptionEn、icon、version、publishStatus、categoryId、expectedMd5、expectedSha256。</param>
    [Command("upload")]
    public async Task Upload(string? package = null, string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<UploadExpertRequest>())
            : throw new UsageException("experts upload 需要通过 --body 提供 UploadExpertRequest JSON（name 与 displayName 必填）。");
        var (bytes, fileName) = ReadPackage(package);

        var resp = await wb.Client.Experts.UploadExpertAsync(
            wb.EnterpriseId,
            request.Name,
            request.DisplayName,
            bytes,
            fileName,
            request.DisplayNameEn,
            request.ProfessionZh,
            request.ProfessionEn,
            request.AgentName,
            request.DescriptionZh,
            request.DescriptionEn,
            request.Icon,
            request.Version,
            request.PublishStatus,
            request.CategoryId,
            request.ExpectedMd5,
            request.ExpectedSha256,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<UploadExpertResponseData>());
    }

    /// <summary>查询自建专家详情。detail 仅对自建（custom）开放。</summary>
    /// <param name="expertRef">专家引用。</param>
    [Command("get")]
    public async Task Get(string expertRef, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Experts.GetExpertAsync(wb.EnterpriseId, expertRef,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<GetExpertResponseData>());
    }

    /// <summary>更新自建专家（写操作，multipart，可选新包）。仅自建（custom）可更新；patch 语义——仅“出现的”字段被更新；带 --package 则替换包。publishStatus 改为 published 时按“发布必填集”finalize。</summary>
    /// <param name="expertRef">专家引用。</param>
    /// <param name="package">替换用专家包 ZIP 文件路径（可选）。</param>
    /// <param name="body">元信息 JSON（内联、@文件 或 - 表示标准输入），结构见 UpdateExpertRequest：name、displayName、displayNameEn、professionZh、professionEn、agentName、descriptionZh、descriptionEn、icon、version、publishStatus、status、disabledReason、categoryId、expectedMd5、expectedSha256。</param>
    [Command("update")]
    public async Task Update(string expertRef, string? package = null, string? body = null,
        CancellationToken cancellationToken = default)
    {
        if (package is null && body is null)
        {
            throw new UsageException("experts update 需要至少提供 --package（替换专家包）或 --body（更新元信息）之一。");
        }
        var request = body is not null ? BodyReader.Read(body, WorkBuddyJson.Request<UpdateExpertRequest>()) : new UpdateExpertRequest();
        var (bytes, fileName) = ReadPackage(package);

        var resp = await wb.Client.Experts.UpdateExpertAsync(
            wb.EnterpriseId,
            expertRef,
            bytes,
            fileName,
            request.Name,
            request.DisplayName,
            request.DisplayNameEn,
            request.ProfessionZh,
            request.ProfessionEn,
            request.AgentName,
            request.DescriptionZh,
            request.DescriptionEn,
            request.Icon,
            request.Version,
            request.PublishStatus,
            request.Status,
            request.DisabledReason,
            request.CategoryId,
            request.ExpectedMd5,
            request.ExpectedSha256,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<UpdateExpertResponseData>());
    }

    /// <summary>删除自建专家（写操作）。仅自建（custom）；级联删除可见范围 / 策略项；若存在被引用的下发策略，响应中返回需处理的孤儿策略。</summary>
    /// <param name="expertRef">专家引用。</param>
    [Command("delete")]
    public async Task Delete(string expertRef, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Experts.DeleteExpertAsync(wb.EnterpriseId, expertRef,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<DeleteExpertResponseData>());
    }

    /// <summary>启用 / 禁用专家（写操作）。内置与自建均可启停；禁用时 disabledReason 必填。</summary>
    /// <param name="expertRef">专家引用。</param>
    /// <param name="source">专家来源：builtin（内置）/ custom（自建）。</param>
    /// <param name="enabled">目标状态：true（启用）/ false（禁用）。</param>
    /// <param name="disabledReason">禁用原因，禁用（false）时必填。</param>
    [Command("toggle")]
    public async Task Toggle(string expertRef, string source, string enabled, string? disabledReason = null,
        CancellationToken cancellationToken = default)
    {
        var sourceValue = Options.ParseEnum(Options.Required(source, "--source"),
            ToggleExpertSourceExtensions.ToEnum, ToggleExpertSourceExtensions.ToValueString, "--source")!.Value;
        var enabledValue = Options.Required(enabled, "--enabled").Trim().ToLowerInvariant() switch
        {
            "true" => true,
            "false" => false,
            _ => throw new UsageException("--enabled 取值无效：仅支持 true 或 false。"),
        };
        if (!enabledValue && string.IsNullOrWhiteSpace(disabledReason))
        {
            throw new UsageException("禁用专家时必须提供 --disabled-reason。");
        }

        var resp = await wb.Client.Experts.ToggleExpertAsync(wb.EnterpriseId, expertRef, sourceValue, enabledValue,
            disabledReason, WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    /// <summary>查询专家可见范围（内置 + 自建）。</summary>
    /// <param name="expertRef">专家引用。</param>
    /// <param name="source">专家来源：builtin（内置）/ custom（自建）。</param>
    [Command("get-visibility")]
    public async Task GetVisibility(string expertRef, string source, CancellationToken cancellationToken = default)
    {
        var sourceValue = Options.ParseEnum(Options.Required(source, "--source"),
            GetExpertVisibilitySourceExtensions.ToEnum, GetExpertVisibilitySourceExtensions.ToValueString, "--source")!.Value;

        var resp = await wb.Client.Experts.GetExpertVisibilityAsync(wb.EnterpriseId, expertRef, sourceValue,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<GetExpertVisibilityResponseData>());
    }

    /// <summary>设置专家可见范围（写操作）。type=all 全员可见；type=scope_list 按 scopes 指定（scopeType：department / group / user）；配置后实时生效。</summary>
    /// <param name="expertRef">专家引用。</param>
    /// <param name="source">专家来源：builtin（内置）/ custom（自建）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），结构见 SetExpertVisibilityRequest：{"type":"all"} 或 {"type":"scope_list","scopes":[{"scopeType":"department","scopeId":"1"}]}。</param>
    [Command("set-visibility")]
    public async Task SetVisibility(string expertRef, string source, string body,
        CancellationToken cancellationToken = default)
    {
        var sourceValue = Options.ParseEnum(Options.Required(source, "--source"),
            SetExpertVisibilitySourceExtensions.ToEnum, SetExpertVisibilitySourceExtensions.ToValueString, "--source")!.Value;
        var request = BodyReader.Read(body, WorkBuddyJson.Request<SetExpertVisibilityRequest>());

        var resp = await wb.Client.Experts.SetExpertVisibilityAsync(wb.EnterpriseId, expertRef, sourceValue, request,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    // ───────────────────────────── categories ─────────────────────────────

    /// <summary>查询专家分类列表（含每个分类的关联资源数）。</summary>
    [Command("categories list")]
    public async Task CategoriesList(CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Experts.ListExpertCategoriesAsync(wb.EnterpriseId,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<ListExpertCategoriesResponseData>());
    }

    /// <summary>新增专家分类（写操作）。</summary>
    /// <param name="name">分类名称，必填。</param>
    /// <param name="description">分类描述。</param>
    /// <param name="sortOrder">排序值（int32）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("categories create")]
    public async Task CategoriesCreate(string? name = null, string? description = null, int? sortOrder = null,
        string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<CreateExpertCategoryRequest>())
            : new CreateExpertCategoryRequest { Name = Options.Required(name, "--name"), Description = description, SortOrder = sortOrder };

        var resp = await wb.Client.Experts.CreateExpertCategoryAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<CreateExpertCategoryResponseData>());
    }

    /// <summary>更新专家分类（写操作）。patch 语义，仅传的字段被更新。</summary>
    /// <param name="id">分类 ID。</param>
    /// <param name="name">新名称。</param>
    /// <param name="description">新描述。</param>
    /// <param name="sortOrder">新排序值（int32）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("categories update")]
    public async Task CategoriesUpdate(long id, string? name = null, string? description = null, int? sortOrder = null,
        string? body = null, CancellationToken cancellationToken = default)
    {
        UpdateExpertCategoryRequest request;
        if (body is not null)
        {
            request = BodyReader.Read(body, WorkBuddyJson.Request<UpdateExpertCategoryRequest>());
        }
        else
        {
            if (name is null && description is null && sortOrder is null)
            {
                throw new UsageException("至少提供 --name、--description、--sort-order 之一（或使用 --body）。");
            }
            request = new UpdateExpertCategoryRequest { Name = name, Description = description, SortOrder = sortOrder };
        }

        var resp = await wb.Client.Experts.UpdateExpertCategoryAsync(wb.EnterpriseId, id, request,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    /// <summary>删除专家分类（写操作）。分类下仍有资源时返回 HTTP 409 + boundCount（需先迁移 / 解绑）。</summary>
    /// <param name="id">分类 ID。</param>
    [Command("categories delete")]
    public async Task CategoriesDelete(long id, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Experts.DeleteExpertCategoryAsync(wb.EnterpriseId, id,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<DeleteExpertCategoryResponseData>());
    }

    /// <summary>重排专家分类（写操作）。</summary>
    /// <param name="body">请求体 JSON（内联、@文件 或 - 表示标准输入），结构见 ReorderExpertCategoriesRequest：{"orderedIds":[10,11,12]}。</param>
    [Command("categories reorder")]
    public async Task CategoriesReorder(string body, CancellationToken cancellationToken = default)
    {
        var request = BodyReader.Read(body, WorkBuddyJson.Request<ReorderExpertCategoriesRequest>());

        var resp = await wb.Client.Experts.ReorderExpertCategoriesAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    // ───────────────────────────── helpers ─────────────────────────────

    /// <summary>读取要上传的专家包 ZIP（可选路径）；返回 null 表示不上传包。</summary>
    private static (byte[]? Bytes, string? FileName) ReadPackage(string? package)
    {
        if (package is null)
        {
            return (null, null);
        }
        if (!File.Exists(package))
        {
            throw new UsageException($"--package 文件不存在：'{package}'。");
        }
        try
        {
            return (File.ReadAllBytes(package), Path.GetFileName(package));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new UsageException($"无法读取 --package 文件 '{package}'：{ex.Message}", ex);
        }
    }
}
