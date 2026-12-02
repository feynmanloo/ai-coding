using System.Text.Json.Serialization.Metadata;
using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>企业技能（/openapi/skills，内置 + 自建，v5.10.0 起）。</summary>
internal sealed class SkillsCommands(WorkBuddyContext wb, CliOutput output)
{
    // ───────────────────────────── skills ─────────────────────────────

    /// <summary>分页查询技能列表（内置 + 自建）。source 为必填（builtin / custom）；“全部”由调用方分两次请求。</summary>
    /// <param name="source">技能来源：builtin（内置）/ custom（自建）。</param>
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
            ListSkillsSourceExtensions.ToEnum, ListSkillsSourceExtensions.ToValueString, "--source")!.Value;
        var statusValue = Options.ParseEnum(publishStatus,
            ListSkillsPublishStatusExtensions.ToEnum, ListSkillsPublishStatusExtensions.ToValueString, "--publish-status");

        async Task<ListSkillsResponseData> Fetch(int page, CancellationToken ct)
        {
            var resp = await wb.Client.Skills.ListSkillsAsync(eid, sourceValue, keyword, categoryId, statusValue,
                page, pageSize, WorkBuddyContext.Read, ct);
            return WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        }

        if (!all)
        {
            var data = await Fetch(pageNum ?? 1, cancellationToken);
            output.Write(data, WorkBuddyJson.Data<ListSkillsResponseData>());
            return;
        }

        var size = pageSize ?? 20;
        var items = await PageNumberPager.CollectAsync(
            Fetch, d => d.Items, size, d => d.TotalCount is { } tc ? (int?)((tc + size - 1) / size) : null,
            startPage: pageNum ?? 1, maxItems: maxItems, cancellationToken: cancellationToken);
        output.Write(new ListSkillsResponseData { Items = items, TotalCount = items.Count, PageNum = 1, PageSize = size },
            WorkBuddyJson.Data<ListSkillsResponseData>());
    }

    /// <summary>上传自建技能（写操作，multipart）。可选上传技能包 zip（不传则按草稿创建）；publishStatus=published 时 name / displayName / categoryId / package 必填。服务端校验 md5/sha256/size（可选传 expectedMd5 / expectedSha256 预校验）。</summary>
    /// <param name="package">技能包 ZIP 文件路径（可选，省略则按草稿创建）。</param>
    /// <param name="body">元信息 JSON（内联、@文件 或 - 表示标准输入），结构见 UploadSkillRequest：name、displayName 必填，可选 displayNameEn、descriptionZh、descriptionEn、icon、version、publishStatus、categoryId、expectedMd5、expectedSha256。</param>
    [Command("upload")]
    public async Task Upload(string? package = null, string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<UploadSkillRequest>())
            : throw new UsageException("skills upload 需要通过 --body 提供 UploadSkillRequest JSON（name 与 displayName 必填）。");
        var (bytes, fileName) = ReadPackage(package);

        var resp = await wb.Client.Skills.UploadSkillAsync(
            wb.EnterpriseId,
            request.Name,
            request.DisplayName,
            bytes,
            fileName,
            request.DisplayNameEn,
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
        output.Write(data, WorkBuddyJson.Data<UploadSkillResponseData>());
    }

    /// <summary>查询技能详情。</summary>
    /// <param name="skillRef">技能引用（如 sk-123）。</param>
    [Command("get")]
    public async Task Get(string skillRef, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Skills.GetSkillAsync(wb.EnterpriseId, skillRef,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<GetSkillResponseData>());
    }

    /// <summary>更新自建技能（写操作，multipart，可选新包）。仅自建（custom）可更新；patch 语义——仅“出现的”字段被更新；带 --package 则替换包并返回新校验结果。publishStatus 改为 published 时按“发布必填集”做 finalize 校验。</summary>
    /// <param name="skillRef">技能引用（如 sk-123）。</param>
    /// <param name="package">替换用技能包 ZIP 文件路径（可选）。</param>
    /// <param name="body">元信息 JSON（内联、@文件 或 - 表示标准输入），结构见 UpdateSkillRequest：name、displayName、displayNameEn、descriptionZh、descriptionEn、icon、version、publishStatus、status、disabledReason、categoryId、expectedMd5、expectedSha256。</param>
    [Command("update")]
    public async Task Update(string skillRef, string? package = null, string? body = null,
        CancellationToken cancellationToken = default)
    {
        if (package is null && body is null)
        {
            throw new UsageException("skills update 需要至少提供 --package（替换技能包）或 --body（更新元信息）之一。");
        }
        var request = body is not null ? BodyReader.Read(body, WorkBuddyJson.Request<UpdateSkillRequest>()) : new UpdateSkillRequest();
        var (bytes, fileName) = ReadPackage(package);

        var resp = await wb.Client.Skills.UpdateSkillAsync(
            wb.EnterpriseId,
            skillRef,
            bytes,
            fileName,
            request.Name,
            request.DisplayName,
            request.DisplayNameEn,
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
        output.Write(data, WorkBuddyJson.Data<UpdateSkillResponseData>());
    }

    /// <summary>删除自建技能（写操作）。仅自建（custom）；级联删除可见范围 / 策略项；若存在被引用的下发策略，响应中返回需处理的孤儿策略。</summary>
    /// <param name="skillRef">技能引用（如 sk-123）。</param>
    [Command("delete")]
    public async Task Delete(string skillRef, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Skills.DeleteSkillAsync(wb.EnterpriseId, skillRef,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<DeleteSkillResponseData>());
    }

    /// <summary>启用 / 禁用技能（写操作）。内置与自建均可启停；禁用时 disabledReason 必填。</summary>
    /// <param name="skillRef">技能引用（如 sk-123）。</param>
    /// <param name="source">技能来源：builtin（内置）/ custom（自建）。</param>
    /// <param name="enabled">目标状态：true（启用）/ false（禁用）。</param>
    /// <param name="disabledReason">禁用原因，禁用（false）时必填。</param>
    [Command("toggle")]
    public async Task Toggle(string skillRef, string source, string enabled, string? disabledReason = null,
        CancellationToken cancellationToken = default)
    {
        var sourceValue = Options.ParseEnum(Options.Required(source, "--source"),
            ToggleSkillSourceExtensions.ToEnum, ToggleSkillSourceExtensions.ToValueString, "--source")!.Value;
        var enabledValue = Options.Required(enabled, "--enabled").Trim().ToLowerInvariant() switch
        {
            "true" => true,
            "false" => false,
            _ => throw new UsageException("--enabled 取值无效：仅支持 true 或 false。"),
        };
        if (!enabledValue && string.IsNullOrWhiteSpace(disabledReason))
        {
            throw new UsageException("禁用技能时必须提供 --disabled-reason。");
        }

        var resp = await wb.Client.Skills.ToggleSkillAsync(wb.EnterpriseId, skillRef, sourceValue, enabledValue,
            disabledReason, WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    /// <summary>查询技能可见范围（内置 + 自建）。</summary>
    /// <param name="skillRef">技能引用（如 sk-123）。</param>
    /// <param name="source">技能来源：builtin（内置）/ custom（自建）。</param>
    [Command("get-visibility")]
    public async Task GetVisibility(string skillRef, string source, CancellationToken cancellationToken = default)
    {
        var sourceValue = Options.ParseEnum(Options.Required(source, "--source"),
            GetSkillVisibilitySourceExtensions.ToEnum, GetSkillVisibilitySourceExtensions.ToValueString, "--source")!.Value;

        var resp = await wb.Client.Skills.GetSkillVisibilityAsync(wb.EnterpriseId, skillRef, sourceValue,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<GetSkillVisibilityResponseData>());
    }

    /// <summary>设置技能可见范围（写操作）。type=all 全员可见；type=scope_list 按 scopes 指定（scopeType：department / group / user）；配置后客户端可见结果实时生效。</summary>
    /// <param name="skillRef">技能引用（如 sk-123）。</param>
    /// <param name="source">技能来源：builtin（内置）/ custom（自建）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），结构见 SetSkillVisibilityRequest：{"type":"all"} 或 {"type":"scope_list","scopes":[{"scopeType":"department","scopeId":"1"}]}。</param>
    [Command("set-visibility")]
    public async Task SetVisibility(string skillRef, string source, string body,
        CancellationToken cancellationToken = default)
    {
        var sourceValue = Options.ParseEnum(Options.Required(source, "--source"),
            SetSkillVisibilitySourceExtensions.ToEnum, SetSkillVisibilitySourceExtensions.ToValueString, "--source")!.Value;
        var request = BodyReader.Read(body, WorkBuddyJson.Request<SetSkillVisibilityRequest>());

        var resp = await wb.Client.Skills.SetSkillVisibilityAsync(wb.EnterpriseId, skillRef, sourceValue, request,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    // ───────────────────────────── categories ─────────────────────────────

    /// <summary>查询技能分类列表（含每个分类的关联资源数）。</summary>
    [Command("categories list")]
    public async Task CategoriesList(CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Skills.ListSkillCategoriesAsync(wb.EnterpriseId,
            WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<ListSkillCategoriesResponseData>());
    }

    /// <summary>新增技能分类（写操作）。</summary>
    /// <param name="name">分类名称，必填。</param>
    /// <param name="description">分类描述。</param>
    /// <param name="sortOrder">排序值（int32）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("categories create")]
    public async Task CategoriesCreate(string? name = null, string? description = null, int? sortOrder = null,
        string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<CreateSkillCategoryRequest>())
            : new CreateSkillCategoryRequest { Name = Options.Required(name, "--name"), Description = description, SortOrder = sortOrder };

        var resp = await wb.Client.Skills.CreateSkillCategoryAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<CreateSkillCategoryResponseData>());
    }

    /// <summary>更新技能分类（写操作）。patch 语义，仅传的字段被更新。</summary>
    /// <param name="id">分类 ID。</param>
    /// <param name="name">新名称。</param>
    /// <param name="description">新描述。</param>
    /// <param name="sortOrder">新排序值（int32）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("categories update")]
    public async Task CategoriesUpdate(long id, string? name = null, string? description = null, int? sortOrder = null,
        string? body = null, CancellationToken cancellationToken = default)
    {
        UpdateSkillCategoryRequest request;
        if (body is not null)
        {
            request = BodyReader.Read(body, WorkBuddyJson.Request<UpdateSkillCategoryRequest>());
        }
        else
        {
            if (name is null && description is null && sortOrder is null)
            {
                throw new UsageException("至少提供 --name、--description、--sort-order 之一（或使用 --body）。");
            }
            request = new UpdateSkillCategoryRequest { Name = name, Description = description, SortOrder = sortOrder };
        }

        var resp = await wb.Client.Skills.UpdateSkillCategoryAsync(wb.EnterpriseId, id, request,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    /// <summary>删除技能分类（写操作）。分类下仍有资源时返回 HTTP 409 + boundCount（需先迁移 / 解绑）。</summary>
    /// <param name="id">分类 ID。</param>
    [Command("categories delete")]
    public async Task CategoriesDelete(long id, CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Skills.DeleteSkillCategoryAsync(wb.EnterpriseId, id,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!)!;
        output.Write(data, WorkBuddyJson.Data<DeleteSkillCategoryResponseData>());
    }

    /// <summary>重排技能分类（写操作）。</summary>
    /// <param name="body">请求体 JSON（内联、@文件 或 - 表示标准输入），结构见 ReorderSkillCategoriesRequest：{"orderedIds":[10,11,12]}。</param>
    [Command("categories reorder")]
    public async Task CategoriesReorder(string body, CancellationToken cancellationToken = default)
    {
        var request = BodyReader.Read(body, WorkBuddyJson.Request<ReorderSkillCategoriesRequest>());

        var resp = await wb.Client.Skills.ReorderSkillCategoriesAsync(wb.EnterpriseId, request,
            WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    // ───────────────────────────── helpers ─────────────────────────────

    /// <summary>读取要上传的技能包 ZIP（可选路径）；返回 null 表示不上传包。</summary>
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
