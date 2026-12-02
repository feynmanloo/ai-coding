using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;
using Trae.Admin;

namespace Trae.Admin.Cli.Commands;

/// <summary>管理审计日志（管理员操作日志与 OpenAPI 调用日志）。时间参数为 Unix 秒时间戳。</summary>
internal sealed class AuditCommands(TraeContext trae, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>查询管理员操作日志（分页）。</summary>
    /// <param name="startTime">开始时间，Unix 秒时间戳。</param>
    /// <param name="endTime">结束时间，Unix 秒时间戳。</param>
    /// <param name="types">操作类型 ID，逗号分隔（如 121,122），取值见接口描述。</param>
    /// <param name="userId">按操作者 ID 过滤（优先级高于 --email）。</param>
    /// <param name="email">按操作者邮箱过滤。</param>
    /// <param name="page">页码，从 1 开始，默认 1。</param>
    /// <param name="pageSize">每页条数，默认 50。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止。</param>
    [Command("admin-logs")]
    public async Task AdminLogs(
        long startTime,
        long endTime,
        string? types = null,
        string? userId = null,
        string? email = null,
        int? page = null,
        int? pageSize = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        Task<ListAdminLogsResponse> Fetch(int pageNumber, CancellationToken ct) =>
            trae.Client.Audit.ListAdminLogsAsync(startTime, endTime, types, userId, email, pageNumber, pageSize, TraeContext.Read, ct);

        ListAdminLogsResponse response;
        if (!all)
        {
            response = await Fetch(page ?? 1, cancellationToken).ConfigureAwait(false);
            TraeEnvelope.Check(response);
            output.Write(response.Data, Json.ListAdminLogsData);
            return;
        }

        TraePagination? lastPagination = null;
        var items = await PageNumberPager.CollectAsync(
            Fetch,
            r => ToCheckedData(r, ref lastPagination)?.Items,
            pageSize ?? 50,
            r => ToCheckedData(r, ref lastPagination)?.Pagination?.TotalPages,
            page ?? 1,
            maxItems,
            cancellationToken).ConfigureAwait(false);
        output.Write(
            new ListAdminLogsData { Items = items, Pagination = lastPagination },
            Json.ListAdminLogsData);
    }

    /// <summary>查询 OpenAPI 调用日志（分页）。</summary>
    /// <param name="startTime">开始时间，Unix 秒时间戳。</param>
    /// <param name="endTime">结束时间，Unix 秒时间戳。</param>
    /// <param name="sourceIp">按来源 IP 过滤日志。</param>
    /// <param name="apiPath">按 API 路径过滤日志（如 /openapi/v1/users）。</param>
    /// <param name="page">页码，从 1 开始，默认 1。</param>
    /// <param name="pageSize">每页条数，默认 50。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止。</param>
    [Command("openapi-logs")]
    public async Task OpenApiLogs(
        long startTime,
        long endTime,
        string? sourceIp = null,
        string? apiPath = null,
        int? page = null,
        int? pageSize = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        Task<ListOpenApiLogsResponse> Fetch(int pageNumber, CancellationToken ct) =>
            trae.Client.Audit.ListOpenApiLogsAsync(startTime, endTime, pageNumber, pageSize, sourceIp, apiPath, TraeContext.Read, ct);

        ListOpenApiLogsResponse response;
        if (!all)
        {
            response = await Fetch(page ?? 1, cancellationToken).ConfigureAwait(false);
            TraeEnvelope.Check(response);
            output.Write(response.Data, Json.ListOpenApiLogsData);
            return;
        }

        TraePagination? lastPagination = null;
        var items = await PageNumberPager.CollectAsync(
            Fetch,
            r => ToCheckedData(r, ref lastPagination)?.Items,
            pageSize ?? 50,
            r => ToCheckedData(r, ref lastPagination)?.Pagination?.TotalPages,
            page ?? 1,
            maxItems,
            cancellationToken).ConfigureAwait(false);
        output.Write(
            new ListOpenApiLogsData { Items = items, Pagination = lastPagination },
            Json.ListOpenApiLogsData);
    }

    /// <summary>Checks the envelope and captures the pagination of the last fetched page (for --all output).</summary>
    private static ListAdminLogsData? ToCheckedData(ListAdminLogsResponse response, ref TraePagination? pagination)
    {
        TraeEnvelope.Check(response);
        pagination = response.Data?.Pagination;
        return response.Data;
    }

    private static ListOpenApiLogsData? ToCheckedData(ListOpenApiLogsResponse response, ref TraePagination? pagination)
    {
        TraeEnvelope.Check(response);
        pagination = response.Data?.Pagination;
        return response.Data;
    }
}
