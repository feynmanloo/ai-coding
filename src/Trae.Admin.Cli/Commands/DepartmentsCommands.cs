using AdminCli.Core;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;
using Trae.Admin;

namespace Trae.Admin.Cli.Commands;

/// <summary>企业部门管理（创建/更新/删除、批量操作、按关键字搜索）。</summary>
internal sealed class DepartmentsCommands(TraeContext trae, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>创建部门（写操作）。省略 --parent-department-id 时在根部门（"0"）下创建。</summary>
    /// <param name="name">部门名称（同一父部门下不能重名）。</param>
    /// <param name="parentDepartmentId">父部门 ID，"0" 表示企业根部门（默认）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("create")]
    public async Task Create(
        string? name = null,
        string? parentDepartmentId = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.CreateDepartmentRequest)
            : new CreateDepartmentRequest
            {
                Name = Options.Required(name, "--name"),
                ParentDepartmentId = string.IsNullOrWhiteSpace(parentDepartmentId) ? "0" : parentDepartmentId.Trim(),
            };
        var response = await trae.Client.Departments.CreateDepartmentAsync(request, TraeContext.Write, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.CreateDepartmentData);
    }

    /// <summary>批量创建部门（写操作，批量部分成功）。每项需 parent_department_id 与 name，用 --body 传入。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），departments 数组每项含 parent_department_id 与 name。</param>
    /// <returns>0 全部成功；7 存在 failed_items（部分成功，结果仍输出到 stdout）。</returns>
    [Command("batch-create")]
    public async Task<int> BatchCreate(string body, CancellationToken cancellationToken = default)
    {
        var request = BodyReader.Read(body, Json.BatchCreateDepartmentsRequest);
        var response = await trae.Client.Departments.BatchCreateDepartmentsAsync(request, TraeContext.Write, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.BatchCreateDepartmentsData);
        return response.Data?.FailedItems is { Count: > 0 } ? ExitCodes.PartialSuccess : ExitCodes.Success;
    }

    /// <summary>获取部门详情。</summary>
    /// <param name="departmentId">部门 ID。可通过 departments list-children 或 departments search 获取。</param>
    [Command("get")]
    public async Task Get(string departmentId, CancellationToken cancellationToken = default)
    {
        var response = await trae.Client.Departments.GetDepartmentAsync(departmentId, TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.DepartmentDetail);
    }

    /// <summary>批量获取部门信息（POST 读接口）。返回 items 与未命中的 not_found_department_ids。</summary>
    /// <param name="departmentIds">部门 ID，逗号分隔。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("batch-get")]
    public async Task BatchGet(
        string? departmentIds = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.BatchGetDepartmentsRequest)
            : new BatchGetDepartmentsRequest
            {
                DepartmentIds = Options.SplitList(departmentIds, "--department-ids")
                    is { Count: > 0 } ids
                    ? ids
                    : throw new AdminCli.Core.Errors.UsageException("缺少必填选项 --department-ids。"),
            };
        var response = await trae.Client.Departments.BatchGetDepartmentsAsync(request, TraeContext.Read, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.BatchGetDepartmentsData);
    }

    /// <summary>列出父部门的子部门（分页）。</summary>
    /// <param name="departmentId">父部门 ID，"0" 表示企业根部门。</param>
    /// <param name="recursive">true 返回全部后代部门；默认仅直属一级子部门。</param>
    /// <param name="page">页码，从 1 开始，默认 1。</param>
    /// <param name="pageSize">每页部门数，1-500，默认 100。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止。</param>
    [Command("list-children")]
    public async Task ListChildren(
        string departmentId,
        bool recursive = false,
        int? page = null,
        int? pageSize = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        Task<ListChildDepartmentsResponse> Fetch(int pageNumber, CancellationToken ct) =>
            trae.Client.Departments.ListChildDepartmentsAsync(departmentId, recursive, pageNumber, pageSize, TraeContext.Read, ct);

        ListChildDepartmentsResponse response;
        if (!all)
        {
            response = await Fetch(page ?? 1, cancellationToken).ConfigureAwait(false);
            TraeEnvelope.Check(response);
            output.Write(response.Data, Json.ListChildDepartmentsData);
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
            new ListChildDepartmentsData { Items = items, Pagination = lastPagination },
            Json.ListChildDepartmentsData);
    }

    /// <summary>更新部门信息（写操作）。--name 与 --parent-department-id 至少提供一个。</summary>
    /// <param name="departmentId">部门 ID。</param>
    /// <param name="name">新部门名称。</param>
    /// <param name="parentDepartmentId">新的父部门 ID（移动部门）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("update")]
    public async Task Update(
        string departmentId,
        string? name = null,
        string? parentDepartmentId = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.UpdateDepartmentRequest)
            : new UpdateDepartmentRequest
            {
                Name = name,
                ParentDepartmentId = parentDepartmentId,
            };
        if (string.IsNullOrWhiteSpace(request.Name) && string.IsNullOrWhiteSpace(request.ParentDepartmentId))
        {
            throw new AdminCli.Core.Errors.UsageException("需要 --name 或 --parent-department-id 之一（或在 --body 中提供）。");
        }
        var response = await trae.Client.Departments.UpdateDepartmentAsync(departmentId, request, TraeContext.Write, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.DepartmentOperationResult);
    }

    /// <summary>批量删除部门（写操作，DELETE + JSON 请求体）。删除有成员的部门前通常需先转移成员。</summary>
    /// <param name="departmentIds">部门 ID，逗号分隔。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("delete")]
    public async Task Delete(
        string? departmentIds = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.BatchDeleteDepartmentsRequest)
            : new BatchDeleteDepartmentsRequest
            {
                DepartmentIds = Options.SplitList(departmentIds, "--department-ids")
                    is { Count: > 0 } ids
                    ? ids
                    : throw new AdminCli.Core.Errors.UsageException("缺少必填选项 --department-ids。"),
            };
        var response = await trae.Client.Departments.BatchDeleteDepartmentsAsync(request, TraeContext.Write, cancellationToken).ConfigureAwait(false);
        TraeEnvelope.Check(response);
        output.Write(response.Data, Json.DepartmentOperationResult);
    }

    /// <summary>按关键字搜索部门（分页）。按名称与完整路径不区分大小写模糊匹配；空关键字返回空列表。</summary>
    /// <param name="keyword">搜索关键字，最长 64 个 Unicode 字符，可为空字符串。</param>
    /// <param name="page">页码，从 1 开始，默认 1。</param>
    /// <param name="pageSize">每页部门数，1-500，默认 100。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止。</param>
    [Command("search")]
    public async Task Search(
        string keyword = "",
        int? page = null,
        int? pageSize = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        Task<SearchDepartmentsResponse> Fetch(int pageNumber, CancellationToken ct) =>
            trae.Client.Departments.SearchDepartmentsAsync(keyword, pageNumber, pageSize, TraeContext.Read, ct);

        SearchDepartmentsResponse response;
        if (!all)
        {
            response = await Fetch(page ?? 1, cancellationToken).ConfigureAwait(false);
            TraeEnvelope.Check(response);
            output.Write(response.Data, Json.SearchDepartmentsData);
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
            new SearchDepartmentsData { Items = items, Pagination = lastPagination },
            Json.SearchDepartmentsData);
    }

    /// <summary>Checks the envelope and captures the pagination of the last fetched page (for --all output).</summary>
    private static ListChildDepartmentsData? ToCheckedData(ListChildDepartmentsResponse response, ref TraePagination? pagination)
    {
        TraeEnvelope.Check(response);
        pagination = response.Data?.Pagination;
        return response.Data;
    }

    private static SearchDepartmentsData? ToCheckedData(SearchDepartmentsResponse response, ref TraePagination? pagination)
    {
        TraeEnvelope.Check(response);
        pagination = response.Data?.Pagination;
        return response.Data;
    }
}
