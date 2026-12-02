using System.Globalization;
using System.Text.Json;
using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Paging;
using ConsoleAppFramework;

namespace Qoder.Admin.Cli.Commands;

/// <summary>服务账号、长期 Key、短期 Token 与服务账号用量。</summary>
internal sealed class ServiceAccountsCommands(QoderContext qoder, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>
    /// 列出服务账号及所选账期的 Credits 用量与上限（游标分页）。不指定账期时使用最新账期；账期边界必须原样取自 `service-accounts usage periods`（保留最多 9 位小数秒）。
    /// 注意：输出中的 selectedPeriod 可能丢失小数秒精度，不要用它回传账期。
    /// </summary>
    /// <param name="periodStart">账期开始时间（RFC 3339 字符串，原样取自 `service-accounts usage periods` 的 periodStart，保留小数秒，最多 9 位）；须与 --period-end 同时提供。</param>
    /// <param name="periodEnd">账期结束时间（原样取自 `service-accounts usage periods` 的 periodEnd）；须与 --period-start 同时提供。</param>
    /// <param name="status">当前账号状态：active 或 archived；省略时返回有效账号及该账期有正用量的已归档账号。</param>
    /// <param name="keyword">匹配名称或描述的关键字，不区分大小写，最长 500 字符。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续（须保持账期、状态、关键字与 --max-results 不变，并显式传入账期）。</param>
    /// <param name="all">自动翻页并合并全部结果（未指定账期时自动锁定最新账期以保证翻页一致）。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("list")]
    public async Task List(
        string? periodStart = null,
        string? periodEnd = null,
        string? status = null,
        string? keyword = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        var statusValue = Options.ParseEnum(status, ListServiceAccountsStatusExtensions.ToEnum, ListServiceAccountsStatusExtensions.ToValueString, "--status");
        if (string.IsNullOrWhiteSpace(periodStart) != string.IsNullOrWhiteSpace(periodEnd))
        {
            throw new UsageException("--period-start 与 --period-end 必须同时提供。");
        }

        string? start = periodStart?.Trim();
        string? end = periodEnd?.Trim();
        if (all && string.IsNullOrEmpty(start))
        {
            // Later pages must carry the selected period explicitly; the SDK models it as DateTime (losing sub-second
            // digits), so pin the latest period verbatim from the periods list — the same one the server defaults to.
            var periods = await qoder.Client.Usage.ListServiceAccountUsagePeriodsAsync(orgId, QoderContext.Read, cancellationToken);
            var latest = periods.Periods?.FirstOrDefault();
            if (latest is { PeriodStart: { Length: > 0 } ps, PeriodEnd: { Length: > 0 } pe })
            {
                (start, end) = (ps, pe);
            }
        }

        var requestOptions = PeriodRequestOptions(start, end);
        Task<ListServiceAccountsResponse> Fetch(string? token, CancellationToken ct) =>
            // Period bounds go through QueryParameters: the generated DateTime parameters would truncate fractional seconds.
            qoder.Client.ServiceAccounts.ListServiceAccountsAsync(orgId, null, null, statusValue, keyword, maxResults, token, requestOptions, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListServiceAccountsResponse);
            return;
        }

        ServiceAccountPeriod? selectedPeriod = null;
        async Task<ListServiceAccountsResponse> FetchTracking(string? token, CancellationToken ct)
        {
            var page = await Fetch(token, ct);
            selectedPeriod ??= page.SelectedPeriod;
            return page;
        }

        var result = await CursorPager.CollectAsync(FetchTracking, p => p.ServiceAccounts, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListServiceAccountsResponse
            {
                ServiceAccounts = result.Items,
                MaxResults = maxResults,
                NextToken = result.NextToken,
                SelectedPeriod = selectedPeriod,
            },
            Json.ListServiceAccountsResponse);
    }

    /// <summary>获取服务账号详情。</summary>
    /// <param name="serviceAccountId">服务账号 ID。</param>
    [Command("get")]
    public async Task Get(string serviceAccountId, CancellationToken cancellationToken = default)
    {
        var account = await qoder.Client.ServiceAccounts.GetServiceAccountAsync(qoder.OrgId, serviceAccountId, QoderContext.Read, cancellationToken);
        output.Write(account, Json.ServiceAccount);
    }

    /// <summary>创建服务账号（写操作）。服务账号供应用/服务调用 Qoder，不占成员席位；名称组织内唯一（冲突 409），组织默认最多 100 个有效服务账号。</summary>
    /// <param name="name">名称，去除首尾空白后 1-100 字符，组织内唯一。</param>
    /// <param name="description">描述。</param>
    /// <param name="limitAmount">当前账期 Credits 上限：省略或 -1 不设独立上限；0 冻结新增消耗；大于 0 为上限值。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("create")]
    public async Task Create(
        string? name = null,
        string? description = null,
        double? limitAmount = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.CreateServiceAccountRequest)
            : new CreateServiceAccountRequest
            {
                Name = Options.Required(name, "--name"),
                Description = description,
                LimitAmount = limitAmount,
            };

        var created = await qoder.Client.ServiceAccounts.CreateServiceAccountAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(created, Json.ServiceAccount);
    }

    /// <summary>更新服务账号（写操作）。至少提供 --name、--description、--limit-amount 之一，省略的字段保持原值；名称冲突返回 409。</summary>
    /// <param name="serviceAccountId">服务账号 ID。</param>
    /// <param name="name">新名称，1-100 字符，组织内唯一。</param>
    /// <param name="description">新描述；传空字符串（--description ""）清空描述。</param>
    /// <param name="limitAmount">当前账期 Credits 上限：-1 不设独立上限；0 冻结新增消耗；大于 0 为上限值。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("update")]
    public async Task Update(
        string serviceAccountId,
        string? name = null,
        string? description = null,
        double? limitAmount = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        UpdateServiceAccountRequest request;
        if (body is not null)
        {
            request = BodyReader.Read(body, Json.UpdateServiceAccountRequest);
        }
        else
        {
            if (name is null && description is null && limitAmount is null)
            {
                throw new UsageException("至少需要 --name、--description、--limit-amount 之一（或 --body）。");
            }
            request = new UpdateServiceAccountRequest { Name = name, Description = description, LimitAmount = limitAmount };
        }

        var updated = await qoder.Client.ServiceAccounts.UpdateServiceAccountAsync(qoder.OrgId, serviceAccountId, request, QoderContext.Write, cancellationToken);
        output.Write(updated, Json.ServiceAccount);
    }

    /// <summary>归档服务账号（写操作，不可撤销）。归档后级联吊销全部长期 Key，不能再创建或轮转 Key；历史用量仍可查询；已签发的短期 Token 可能短暂继续有效。</summary>
    /// <param name="serviceAccountId">服务账号 ID。</param>
    [Command("archive")]
    public async Task Archive(string serviceAccountId, CancellationToken cancellationToken = default)
    {
        var archived = await qoder.Client.ServiceAccounts.ArchiveServiceAccountAsync(qoder.OrgId, serviceAccountId, QoderContext.Write, cancellationToken);
        output.Write(archived, Json.ServiceAccount);
    }

    /// <summary>
    /// 创建长期 Key（写操作）。响应中的明文 token 只返回这一次（之后仅能看到脱敏的 tokenDisplay），请立即安全保存到密钥系统，勿写入日志或源码。
    /// 单个服务账号默认最多 5 个有效 Key；已归档账号不能创建。
    /// </summary>
    /// <param name="serviceAccountId">服务账号 ID。</param>
    /// <param name="name">Key 名称。</param>
    /// <param name="scope">Scope，空格分隔，最多 20 个、每个最长 100 字符、不得重复；可用 Scope 请与 Qoder 实施团队确认。</param>
    /// <param name="expiresAt">过期时间，RFC 3339（如 2027-07-20T00:00:00Z）；省略则不过期。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("keys create")]
    public async Task KeysCreate(
        string serviceAccountId,
        string? name = null,
        string? scope = null,
        string? expiresAt = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.CreateServiceAccountKeyRequest)
            : new CreateServiceAccountKeyRequest
            {
                Name = Options.Required(name, "--name"),
                Scope = Options.Required(scope, "--scope"),
                ExpiresAt = ParseUtc(expiresAt, "--expires-at"),
            };

        var key = await qoder.Client.ServiceAccounts.CreateServiceAccountKeyAsync(qoder.OrgId, serviceAccountId, request, QoderContext.Write, cancellationToken);
        output.Write(key, Json.ServiceAccountKeyWithToken2);
    }

    /// <summary>列出服务账号的长期 Key（游标分页）。不返回明文 token，仅返回脱敏的 tokenDisplay。</summary>
    /// <param name="serviceAccountId">服务账号 ID。</param>
    /// <param name="status">active 或 revoked；默认返回全部。</param>
    /// <param name="maxResults">每页条数，1-100，默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("keys list")]
    public async Task KeysList(
        string serviceAccountId,
        string? status = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        var statusValue = Options.ParseEnum(status, ListServiceAccountKeysStatusExtensions.ToEnum, ListServiceAccountKeysStatusExtensions.ToValueString, "--status");
        Task<ListServiceAccountKeysResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.ServiceAccounts.ListServiceAccountKeysAsync(orgId, serviceAccountId, statusValue, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListServiceAccountKeysResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Keys, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListServiceAccountKeysResponse { Keys = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.ListServiceAccountKeysResponse);
    }

    /// <summary>吊销长期 Key（写操作）。重复吊销仍返回成功；已签发的短期 Token 可能短暂继续有效。API 无响应体，成功时输出 {"serviceAccountId","keyId","revoked":true}。</summary>
    /// <param name="serviceAccountId">服务账号 ID。</param>
    /// <param name="keyId">长期 Key ID。</param>
    [Command("keys revoke")]
    public async Task KeysRevoke(string serviceAccountId, string keyId, CancellationToken cancellationToken = default)
    {
        await qoder.Client.ServiceAccounts.RevokeServiceAccountKeyAsync(qoder.OrgId, serviceAccountId, keyId, QoderContext.Write, cancellationToken);
        output.WriteRaw(
            $"{{\"serviceAccountId\":\"{JsonEncodedText.Encode(serviceAccountId)}\",\"keyId\":\"{JsonEncodedText.Encode(keyId)}\",\"revoked\":true}}");
    }

    /// <summary>
    /// 轮转长期 Key（写操作）：新建继承原名称、Scope 与过期时间的 Key 并吊销原 Key。响应中新 Key 的明文 token 只返回这一次，请立即安全保存。
    /// 已吊销/已过期的 Key 或已归档账号不能轮转。
    /// </summary>
    /// <param name="serviceAccountId">服务账号 ID。</param>
    /// <param name="keyId">要轮转的长期 Key ID。</param>
    [Command("keys rotate")]
    public async Task KeysRotate(string serviceAccountId, string keyId, CancellationToken cancellationToken = default)
    {
        var key = await qoder.Client.ServiceAccounts.RotateServiceAccountKeyAsync(qoder.OrgId, serviceAccountId, keyId, QoderContext.Write, cancellationToken);
        output.Write(key, Json.ServiceAccountKeyWithToken2);
    }

    /// <summary>
    /// 签发短期 Token（写操作，非幂等，每次调用签发新 Token）。本接口须用该服务账号自己的长期 Key 认证，而不是组织 API Key：
    /// 运行本命令时请把 QODER_API_KEY 设置为该服务账号的长期 Key。响应中的 accessToken 仅返回一次，请安全保存、勿写入日志。
    /// </summary>
    /// <param name="serviceAccountId">服务账号 ID（必须是 QODER_API_KEY 中长期 Key 所属的账号，否则 403）。</param>
    /// <param name="scope">Scope，空格分隔；必须是来源长期 Key Scope 的子集。</param>
    /// <param name="expirationSeconds">有效期（秒）；省略或 0 时默认 3600。</param>
    /// <param name="customId">自定义标识（如部署 ID）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项；只接受 scope、expirationSeconds、customId，不允许显式 null。</param>
    [Command("token create")]
    public async Task TokenCreate(
        string serviceAccountId,
        string? scope = null,
        int? expirationSeconds = null,
        string? customId = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.CreateServiceAccountTokenRequest)
            : new CreateServiceAccountTokenRequest
            {
                Scope = Options.Required(scope, "--scope"),
                ExpirationSeconds = expirationSeconds,
                CustomId = customId,
            };

        var token = await qoder.Client.ServiceAccounts.CreateServiceAccountTokenAsync(qoder.OrgId, serviceAccountId, request, QoderContext.Write, cancellationToken);
        output.Write(token, Json.CreateServiceAccountTokenResponse);
    }

    /// <summary>查询服务账号专属资源包（big_model_credits，单位 credits，游标分页）。按到期时间升序；targetId 为空的包为多个服务账号共享，usedValue 为共同消费。</summary>
    /// <param name="status">按状态过滤：active、exhausted、expired、suspended、refunded；不传则不过滤。</param>
    /// <param name="maxResults">每页条数，建议 1-100，默认 20；大于 100 按 100。</param>
    /// <param name="nextToken">从上一页返回的游标继续（保持筛选与 --max-results 不变）。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("resource-packages")]
    public async Task ResourcePackages(
        string? status = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        var statusValue = Options.ParseEnum(
            status, ListServiceAccountResourcePackagesStatusExtensions.ToEnum, ListServiceAccountResourcePackagesStatusExtensions.ToValueString, "--status");
        Task<ListServiceAccountResourcePackagesResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.Usage.ListServiceAccountResourcePackagesAsync(orgId, statusValue, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListServiceAccountResourcePackagesResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.ResourcePackages, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListServiceAccountResourcePackagesResponse { ResourcePackages = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.ListServiceAccountResourcePackagesResponse);
    }

    /// <summary>列出服务账号用量事件（按事件开始时间倒序，游标分页）。必须同时提供起止时间，范围不超过 7 天，包含两端边界（分段查询时避免重复）；不含负向冲正；金额单位美元。</summary>
    /// <param name="serviceAccountId">服务账号 ID。</param>
    /// <param name="startDate">开始时间（必填），RFC 3339（如 2026-07-01T00:00:00Z）或正数 Unix 毫秒时间戳，原样传给 API；须早于 --end-date。</param>
    /// <param name="endDate">结束时间（必填），RFC 3339 或正数 Unix 毫秒时间戳；与开始时间相差不得超过 7 天。</param>
    /// <param name="sources">来源列表，逗号分隔，如 IDE,CLI（常见：IDE、CLI、JetBrains Plugin、Web、Qoder、QoderWake）；默认全部。</param>
    /// <param name="operations">操作列表，逗号分隔，如 Ask,Agent；默认全部。</param>
    /// <param name="modelTiers">模型等级列表，逗号分隔；默认全部。</param>
    /// <param name="sessionId">会话 ID，精确匹配。</param>
    /// <param name="maxResults">每页条数，1-100（超出返回 400），默认 20。</param>
    /// <param name="nextToken">从上一页返回的游标继续（沿用原查询条件）。</param>
    /// <param name="all">自动翻页并合并全部结果。</param>
    /// <param name="maxItems">配合 --all：累计达到该数量后在当前页结束处停止，并返回可继续的 nextToken。</param>
    [Command("usage events")]
    public async Task UsageEvents(
        string serviceAccountId,
        string startDate,
        string endDate,
        string? sources = null,
        string? operations = null,
        string? modelTiers = null,
        string? sessionId = null,
        int? maxResults = null,
        string? nextToken = null,
        bool all = false,
        int? maxItems = null,
        CancellationToken cancellationToken = default)
    {
        var orgId = qoder.OrgId;
        Task<ListServiceAccountUsageEventsResponse> Fetch(string? token, CancellationToken ct) =>
            qoder.Client.Usage.ListServiceAccountUsageEventsAsync(
                orgId, serviceAccountId, startDate, endDate, sources, operations, modelTiers, sessionId, maxResults, token, QoderContext.Read, ct);

        if (!all)
        {
            output.Write(await Fetch(nextToken, cancellationToken), Json.ListServiceAccountUsageEventsResponse);
            return;
        }

        var result = await CursorPager.CollectAsync(Fetch, p => p.Events, p => p.NextToken, nextToken, maxItems, cancellationToken);
        output.Write(
            new ListServiceAccountUsageEventsResponse { Events = result.Items, MaxResults = maxResults, NextToken = result.NextToken },
            Json.ListServiceAccountUsageEventsResponse);
    }

    /// <summary>列出服务账号可选账期（最新在前）。periodStart/periodEnd 为 UTC RFC 3339 字符串，保留最多 9 位小数秒；传给 `service-accounts list --period-start/--period-end` 时须原样回传，不要截断或自行计算。区间含开始、不含结束。</summary>
    [Command("usage periods")]
    public async Task UsagePeriods(CancellationToken cancellationToken = default)
    {
        var periods = await qoder.Client.Usage.ListServiceAccountUsagePeriodsAsync(qoder.OrgId, QoderContext.Read, cancellationToken);
        output.Write(periods, Json.ListServiceAccountUsagePeriodsResponse);
    }

    /// <summary>获取服务账号净用量汇总（Credits，含负向冲正，可能为负数）。必须同时提供起止时间，范围不超过 7 天，包含两端边界。</summary>
    /// <param name="serviceAccountId">服务账号 ID。</param>
    /// <param name="startDate">开始时间（必填），RFC 3339 或正数 Unix 毫秒时间戳，原样传给 API；须早于 --end-date。</param>
    /// <param name="endDate">结束时间（必填），RFC 3339 或正数 Unix 毫秒时间戳；与开始时间相差不得超过 7 天。</param>
    [Command("usage summary")]
    public async Task UsageSummary(
        string serviceAccountId,
        string startDate,
        string endDate,
        CancellationToken cancellationToken = default)
    {
        var summary = await qoder.Client.Usage.GetServiceAccountUsageSummaryAsync(
            qoder.OrgId, serviceAccountId, startDate, endDate, QoderContext.Read, cancellationToken);
        output.Write(summary, Json.GetServiceAccountUsageSummaryResponse);
    }

    /// <summary>Read request options (with retries) that pass period bounds verbatim, preserving up to 9 fractional digits.</summary>
    private static AutoSDKRequestOptions PeriodRequestOptions(string? periodStart, string? periodEnd)
    {
        if (string.IsNullOrEmpty(periodStart) || string.IsNullOrEmpty(periodEnd))
        {
            return QoderContext.Read;
        }
        var options = new AutoSDKRequestOptions { Retry = QoderContext.Read.Retry };
        options.QueryParameters["periodStart"] = periodStart;
        options.QueryParameters["periodEnd"] = periodEnd;
        return options;
    }

    private static DateTime? ParseUtc(string? value, string option)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        return DateTimeOffset.TryParse(value.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed)
            ? parsed.UtcDateTime
            : throw new UsageException($"{option} 不是有效的 RFC 3339 时间：'{value}'（示例：2027-07-20T00:00:00Z）。");
    }
}
