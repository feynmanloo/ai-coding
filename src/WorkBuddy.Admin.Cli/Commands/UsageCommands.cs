using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>企业用量与额度管理（/openapi/usage 路径）。</summary>
internal sealed class UsageCommands(WorkBuddyContext wb, CliOutput output)
{
    /// <summary>查询企业统一额度控制周期：周期类型（cycleMode 决定切片口径）、当前周期起止时间与下一周期起始时间（额度重置时刻）。时间为北京时间（+08:00），精确到秒。</summary>
    [Command("quota-cycle")]
    public async Task GetQuotaCycle(CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Usage.GetUsageQuotaCycleAsync(wb.EnterpriseId, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<GetUsageQuotaCycleResponseData>());
    }

    /// <summary>查询企业默认成员额度配置（周期类型及限量值，cycleLimit=-1 表示不限量）。响应附带的当前周期字段为兼容保留，不可用时整体省略。</summary>
    [Command("default-quota get")]
    public async Task GetDefaultQuota(CancellationToken cancellationToken = default)
    {
        var resp = await wb.Client.Usage.GetUsageDefaultQuotaAsync(wb.EnterpriseId, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<GetUsageDefaultQuotaResponseData>());
    }

    /// <summary>调整企业默认成员额度（请求体 schema：UpdateUsageDefaultQuotaRequest）。仅对尚未单独配置过额度的成员生效；limitType=limited 时必须提供 newLimit，unlimited 时可省略。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("default-quota update")]
    public async Task UpdateDefaultQuota(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<UpdateUsageDefaultQuotaRequest>())
            : throw new UsageException("usage default-quota update 是写操作，请通过 --body 提供 UpdateUsageDefaultQuotaRequest JSON。");
        var resp = await wb.Client.Usage.UpdateUsageDefaultQuotaAsync(wb.EnterpriseId, request, WorkBuddyContext.Write, cancellationToken);
        _ = WorkBuddyEnvelope.Unwrap<object?>(resp.Code, resp.Msg, resp.RequestId, null);
        output.WriteRaw("{}");
    }

    /// <summary>批量查询成员额度与用量（请求体 schema：QueryUsageMembersRequest，POST 读接口）。userIds（UUID）与 userNames 至少提供一个，同时提供时结果合并去重；userNames 单次最多 20 个，推荐使用 userIds。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），可用 pageNum/pageSize 翻页。</param>
    [Command("members query")]
    public async Task QueryMembers(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<QueryUsageMembersRequest>())
            : throw new UsageException("usage members query 需要通过 --body 提供 QueryUsageMembersRequest JSON（userIds 或 userNames 至少一个）。");
        var resp = await wb.Client.Usage.QueryUsageMembersAsync(wb.EnterpriseId, request, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<QueryUsageMembersResponseData>());
    }

    /// <summary>批量查询成员限量配置（请求体 schema：QueryUsageMemberLimitsRequest，POST 读接口，不含用量数据，性能优于 members query）。userIds 与 userNames 至少提供一个；userNames 单次最多 100 个。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），可用 pageNum/pageSize 翻页。</param>
    [Command("members limit-query")]
    public async Task QueryMemberLimits(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<QueryUsageMemberLimitsRequest>())
            : throw new UsageException("usage members limit-query 需要通过 --body 提供 QueryUsageMemberLimitsRequest JSON（userIds 或 userNames 至少一个）。");
        var resp = await wb.Client.Usage.QueryUsageMemberLimitsAsync(wb.EnterpriseId, request, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<QueryUsageMemberLimitsResponseData>());
    }

    /// <summary>批量调整指定成员额度（请求体 schema：UpdateUsageMemberQuotaRequest）。无法匹配的用户名会被忽略，全部无法匹配时 affectedCount=0，推荐使用 userIds（UUID）。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("members quota-update")]
    public async Task UpdateMemberQuota(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<UpdateUsageMemberQuotaRequest>())
            : throw new UsageException("usage members quota-update 是批量写操作，请通过 --body 提供 UpdateUsageMemberQuotaRequest JSON。");
        var resp = await wb.Client.Usage.UpdateUsageMemberQuotaAsync(wb.EnterpriseId, request, WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<UpdateUsageMemberQuotaResponseData>());
    }

    /// <summary>调整部门下所有成员额度（请求体 schema：UpdateUsageDepartmentQuotaRequest）。部门不存在或部门下无成员时返回 affectedCount=0，不会报错。</summary>
    /// <param name="departmentId">部门 ID（路径参数）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("departments quota-update")]
    public async Task UpdateDepartmentQuota(string departmentId, string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<UpdateUsageDepartmentQuotaRequest>())
            : throw new UsageException("usage departments quota-update 是写操作，请通过 --body 提供 UpdateUsageDepartmentQuotaRequest JSON。");
        var resp = await wb.Client.Usage.UpdateUsageDepartmentQuotaAsync(wb.EnterpriseId, departmentId, request,
            WorkBuddyContext.Write, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<UpdateUsageDepartmentQuotaResponseData>());
    }

    /// <summary>按事件逐条查询成员用量明细（请求体 schema：QueryUsageMemberDetailRequest，POST 读接口）。每次只取一页：兼容模式（version 省略/0/1）用 pageNum/pageSize 翻页，游标模式（version=2）用 pageToken/nextPageToken（startTime 不早于 90 天前、单次跨度不超过 31 天）；本命令不自动翻页，翻页请调整请求体。</summary>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("members detail")]
    public async Task QueryMemberDetail(string? body = null, CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, WorkBuddyJson.Request<QueryUsageMemberDetailRequest>())
            : throw new UsageException("usage members detail 需要通过 --body 提供 QueryUsageMemberDetailRequest JSON（timeRange 必填）。");
        var resp = await wb.Client.Usage.QueryUsageMemberDetailAsync(wb.EnterpriseId, request, WorkBuddyContext.Read, cancellationToken);
        var data = WorkBuddyEnvelope.Unwrap(resp.Value1?.Code, resp.Value1?.Msg, resp.Value1?.RequestId, resp.Value2?.Data!);
        output.Write(data, WorkBuddyJson.Data<QueryUsageMemberDetailResponseData>());
    }
}
