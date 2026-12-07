using System.Globalization;
using System.Text.RegularExpressions;
using AdminCli.Core;
using AdminCli.Core.Errors;
using AdminCli.Core.Output;

namespace Qoder.Admin.Cli.Doubao;

internal static partial class DoubaoApp
{
    private const string Help = """
        qoder-admin-doubao — Qoder 企业管理（只读）

        login [--device] [--with-apikey [--force]]
        status
        logout
        config check
        members stats
        members lookup --email <email>
        usage member-summary --member-id <id> --start-date <RFC3339> --end-date <RFC3339>
        --help
        --version

        login 默认仅认证；--with-apikey 在隔离的 Unix 运行账户下获取资源，不输出明文。
        业务命令读取登录后保存的 Key 和组织 ID；手工配置须同时设置 QODER_API_KEY 和 QODER_ORG_ID。
        """;

    internal static HttpClientHandler CreateHandler() => new() { AllowAutoRedirect = false, UseProxy = false };

    // Nullary factory and environment lookup are supplied by the entry point, not by user input.
    internal static async Task<int> RunAsync(string[] args, CliOutput output, string version,
        Func<string, string?> readEnvironment, Func<HttpMessageHandler> createHandler, CancellationToken ct = default,
        Func<DoubaoKeyStore?>? getStore = null, Func<Uri, CancellationToken, Task<bool>>? openBrowser = null,
        Action<string>? showPrompt = null, TimeProvider? loginClock = null, TimeSpan? loginTimeout = null)
    {
        if (args is [] or ["--help"] or ["-h"])
        {
            output.WriteRaw(Help);
            return ExitCodes.Success;
        }
        if (args is ["--version"])
        {
            output.WriteRaw(version);
            return ExitCodes.Success;
        }

        if (args is ["login", ..])
        {
            return await RunLoginAsync(args, output, readEnvironment, createHandler, getStore, openBrowser, showPrompt,
                loginClock, loginTimeout ?? TimeSpan.FromMinutes(5), ct);
        }

        if (args is ["status" or "logout"])
        {
            try
            {
                var envKey = readEnvironment(QoderConnection.ApiKeyEnv)?.Trim();
                if (args[0] == "logout")
                {
                    if (!string.IsNullOrEmpty(envKey))
                        return Fail(output, 2, "ENV_KEY_OVERRIDE", "环境凭据不能由 CLI 清除，请联系管理员。");
                    if (getStore is not null && AllowsLocalKey(readEnvironment) && getStore()?.Clear() == false)
                        return Fail(output, 1, "LOGOUT_FAILED", "无法清除本地凭据。");
                    output.Write(new LoginStatus(false), DoubaoJsonContext.Default.LoginStatus);
                    return 0;
                }
                var credentials = ResolveCredentials(envKey, readEnvironment, getStore);
                var ready = credentials is not null && await ProbeKeyAsync(credentials, createHandler, ct);
                output.Write(new LoginStatus(ready), DoubaoJsonContext.Default.LoginStatus);
                return 0;
            }
            catch (Exception)
            {
                return Fail(output, 1, "AUTH_STATE_UNAVAILABLE", "无法检查或更新本地登录状态。");
            }
        }

        string? key = null;
        string? org = null;
        try
        {
            var execute = Parse(args);
            var envKey = readEnvironment(QoderConnection.ApiKeyEnv)?.Trim();
            var credentials = ResolveCredentials(envKey, readEnvironment, getStore);
            if (credentials is null)
            {
                return Fail(output, ExitCodes.Usage, "CONFIGURATION_REQUIRED", "请重新登录获取完整的 Qoder 凭据，或由管理员同时配置 API Key 和组织 ID。");
            }
            (key, org) = credentials;

            using var client = QoderConnection.Create(new Uri(QoderAdminClient.DefaultBaseUrl), key, createHandler());
            await execute(client, org, output, ct);
            return ExitCodes.Success;
        }
        catch (UsageException ex)
        {
            return Fail(output, ex.ExitCode, "INVALID_ARGUMENTS", "命令或参数不受支持。请查看 --help。");
        }
        catch (ApiException ex)
        {
            var status = (int)ex.StatusCode;
            var exitCode = ApiErrorException.ExitCodeForStatus(status);
            var requestId = (ex as ApiException<Error>)?.ResponseObject?.RequestId;
            // Never echo raw API messages, codes, or details. Only keep conventional diagnostic IDs.
            if (requestId is null || !RequestId().IsMatch(requestId) || Contains(requestId, key) || Contains(requestId, org)
                || args.Skip(2).Any(arg => Contains(requestId, arg)))
            {
                requestId = null;
            }
            return exitCode == ExitCodes.Auth
                ? Fail(output, exitCode, "QODER_AUTH", "Qoder 拒绝访问；请联系管理员检查凭据和权限。", status, requestId)
                : Fail(output, exitCode, "QODER_API_ERROR", "Qoder 未返回可用结果。", status, requestId);
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or OperationCanceledException)
        {
            return Fail(output, ExitCodes.Network, "NETWORK_ERROR", "无法完成 Qoder 请求，请检查网络或稍后重试。");
        }
        catch (Exception)
        {
            return Fail(output, ExitCodes.InternalError, "INTERNAL_ERROR", "连接器无法完成操作。");
        }
    }

    private static async Task<int> RunLoginAsync(string[] args, CliOutput output, Func<string, string?> readEnvironment,
        Func<HttpMessageHandler> createHandler, Func<DoubaoKeyStore?>? getStore, Func<Uri, CancellationToken, Task<bool>>? openBrowser,
        Action<string>? showPrompt, TimeProvider? clock, TimeSpan timeout, CancellationToken ct)
    {
        if (args is ["login", "--help" or "-h"])
        {
            output.WriteRaw(Help);
            return ExitCodes.Success;
        }
        var options = new HashSet<string>(StringComparer.Ordinal);
        if (args.Skip(1).Any(arg => arg is not ("--device" or "--with-apikey" or "--force") || !options.Add(arg)))
            return Fail(output, 2, "INVALID_ARGUMENTS", "不支持该登录参数。请查看 login --help。");

        var withKey = options.Contains("--with-apikey");
        var force = options.Contains("--force");
        if (force && !withKey) return Fail(output, 2, "INVALID_ARGUMENTS", "--force 需要配合 --with-apikey 使用。");

        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(timeout);
        var authenticated = false;
        try
        {
            using var http = new HttpClient(createHandler()) { Timeout = TimeSpan.FromSeconds(15), MaxResponseContentBufferSize = 1024 * 1024 };
            var login = new DoubaoLogin(http, openBrowser ?? ((_, _) => Task.FromResult(false)), showPrompt ?? (_ => { }), clock);
            var token = await login.AuthenticateAsync(options.Contains("--device"), deadline.Token);
            if (token is null) return Fail(output, 1, "LOGIN_FAILED", "Casdoor 登录未完成或未获授权。");
            authenticated = true;
            if (!withKey) return LoginSuccess(output, null);

            if (!string.IsNullOrEmpty(readEnvironment(QoderConnection.ApiKeyEnv)?.Trim()))
                return Fail(output, 2, "ENV_KEY_OVERRIDE", "已设置 QODER_API_KEY；请在专用连接器环境中移除覆盖后再获取资源。");

            if (!AllowsLocalKey(readEnvironment) || getStore?.Invoke() is not { } store || OperatingSystem.IsWindows())
                return Fail(output, 2, "RESOURCE_STORAGE_DISABLED", "只有管理员确认运行账户隔离后，才可启用本地凭据存储。");

            // A previously stored key may belong to a different Casdoor account. Ask Resource for
            // the current subject on every explicit resource login; plain login skips Resource.

            var (credentials, error) = await login.FetchCredentialsAsync(token, deadline.Token);
            if (credentials is null)
                return Fail(output, 2, error!, error switch
                {
                    "RESOURCE_FORBIDDEN" => "资源服务未授权；请管理员核对当前账号的 Qoder 凭据绑定。",
                    "RESOURCE_ORG_ID_INVALID" => "资源服务未返回有效的 Qoder 组织 ID；请管理员更新绑定后重新登录。",
                    _ => "登录成功，但未能获取 Qoder 凭据。",
                });
            store.Save(credentials);
            return LoginSuccess(output, DoubaoKeyStore.Summarize(credentials.Key, "local"));
        }
        catch (OperationCanceledException)
        {
            return Fail(output, authenticated ? 2 : 1, authenticated ? "RESOURCE_TIMEOUT" : "LOGIN_TIMEOUT",
                authenticated ? "登录成功，但资源获取已取消或超时。" : "登录已取消或超时。");
        }
        catch (Exception)
        {
            return Fail(output, authenticated ? 2 : 1, authenticated ? "RESOURCE_FAILED" : "LOGIN_FAILED",
                authenticated ? "登录成功，但未能获取或保存 Qoder 凭据。" : "无法完成 Casdoor 登录。");
        }
    }

    private static QoderCredentials? ResolveCredentials(string? envKey, Func<string, string?> readEnvironment,
        Func<DoubaoKeyStore?>? getStore) => !string.IsNullOrEmpty(envKey)
        ? QoderCredentials.Create(envKey, readEnvironment(QoderConnection.OrgIdEnv)?.Trim())
        : getStore is not null && AllowsLocalKey(readEnvironment) ? getStore()?.Read() : null;

    private static async Task<bool> ProbeKeyAsync(QoderCredentials credentials, Func<HttpMessageHandler> createHandler, CancellationToken ct)
    {
        using var client = QoderConnection.Create(new Uri(QoderAdminClient.DefaultBaseUrl), credentials.Key, createHandler());
        try
        {
            await client.Members.GetMemberStatisticsAsync(credentials.OrgId, cancellationToken: ct);
            return true;
        }
        catch (ApiException ex) when (ex.StatusCode is System.Net.HttpStatusCode.Unauthorized or System.Net.HttpStatusCode.Forbidden)
        {
            return false;
        }
    }

    private static int LoginSuccess(CliOutput output, CredentialSummary? summary)
    {
        output.Write(new LoginResult(true, summary), DoubaoJsonContext.Default.LoginResult);
        return ExitCodes.Success;
    }

    internal static bool AllowsLocalKey(Func<string, string?> readEnvironment) => readEnvironment("QODER_DOUBAO_ISOLATED_RUNTIME") == "1";
    internal static bool ValidKey(string? key) => key is not null && BearerToken().IsMatch(key);
    internal static bool ValidOrgId(string? orgId) => orgId is not null && Identifier().IsMatch(orgId);

    private static Func<QoderAdminClient, string, CliOutput, CancellationToken, Task> Parse(string[] args)
    {
        switch (args)
        {
            case ["config", "check"]:
                return async (client, org, output, ct) =>
                {
                    await client.Members.GetMemberStatisticsAsync(org, QoderConnection.Read, ct);
                    output.Write(new ConfigurationResult(true), DoubaoJsonContext.Default.ConfigurationResult);
                };
            case ["members", "stats"]:
                return async (client, org, output, ct) =>
                {
                    var stats = await client.Members.GetMemberStatisticsAsync(org, QoderConnection.Read, ct);
                    output.Write(new SeatsResult(stats.TotalMembers, stats.BillableMembers, stats.AdminMembers,
                        stats.PurchasedSeats, stats.RemainingSeats), DoubaoJsonContext.Default.SeatsResult);
                };
            case ["members", "lookup", "--email", var email] when Email().IsMatch(email):
                return async (client, org, output, ct) =>
                {
                    var page = await client.Members.ListMembersAsync(org, email: email, maxResults: 1,
                        requestOptions: QoderConnection.Read, cancellationToken: ct);
                    var member = page.Members is [var only] && only.Status != MemberStatus.Deleted ? only : null;
                    var role = member?.Role is { } value ? MemberRoleExtensions.ToEnum(value)?.ToValueString() : null;
                    output.Write(new MemberResult(member is not null, role, member?.Status?.ToValueString()),
                        DoubaoJsonContext.Default.MemberResult);
                };
            case ["usage", "member-summary", _, _, _, _, _, _]:
                var options = new Dictionary<string, string>(StringComparer.Ordinal);
                for (var i = 2; i < args.Length; i += 2)
                {
                    if (args[i] is not ("--member-id" or "--start-date" or "--end-date")
                        || !options.TryAdd(args[i], args[i + 1]))
                    {
                        throw BadArguments();
                    }
                }
                var id = options["--member-id"];
                var start = options["--start-date"];
                var end = options["--end-date"];
                if (!Identifier().IsMatch(id) || !TryReadDate(start, out var from) || !TryReadDate(end, out var to)
                    || to <= from || to - from > TimeSpan.FromDays(7))
                {
                    throw BadArguments();
                }
                return async (client, org, output, ct) =>
                {
                    var usage = await client.Usage.GetMemberUsageSummaryAsync(org, id, start, end,
                        GetMemberUsageSummaryGroupBy.Source, QoderConnection.Read, ct);
                    var total = usage.Summary?.Values.Sum() ?? 0;
                    if (!double.IsFinite(total))
                    {
                        throw new ApiException("Non-finite Credits total", System.Net.HttpStatusCode.OK);
                    }
                    output.Write(new CreditsResult(Math.Round(total, 2, MidpointRounding.AwayFromZero)),
                        DoubaoJsonContext.Default.CreditsResult);
                };
            default:
                throw BadArguments();
        }
    }

    private static UsageException BadArguments() => new("Invalid command or arguments.");

    private static bool TryReadDate(string text, out DateTimeOffset value)
    {
        value = default;
        return Rfc3339().IsMatch(text) && DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out value);
    }

    private static bool Contains(string value, string? sensitive) => !string.IsNullOrEmpty(sensitive) && value.Contains(sensitive, StringComparison.OrdinalIgnoreCase);

    private static int Fail(CliOutput output, int exitCode, string code, string message, int? status = null, string? requestId = null)
    {
        output.WriteError(new CliError(exitCode, message, status, code, requestId));
        return exitCode;
    }

    [GeneratedRegex(@"\A[A-Za-z0-9._~+/\-]{1,4096}={0,2}\z", RegexOptions.CultureInvariant)]
    private static partial Regex BearerToken();

    [GeneratedRegex(@"\A[A-Za-z0-9_\-]{1,256}\z", RegexOptions.CultureInvariant)]
    private static partial Regex Identifier();

    [GeneratedRegex(@"\A[A-Za-z0-9][A-Za-z0-9._+\-]{0,63}@[A-Za-z0-9][A-Za-z0-9.\-]{0,252}\z", RegexOptions.CultureInvariant)]
    private static partial Regex Email();

    [GeneratedRegex(@"\A[0-9]{4}-[0-9]{2}-[0-9]{2}T[0-9]{2}:[0-9]{2}:[0-9]{2}(\.[0-9]{1,7})?(Z|[+\-][0-9]{2}:[0-9]{2})\z", RegexOptions.CultureInvariant)]
    private static partial Regex Rfc3339();

    [GeneratedRegex(@"\A(?:req_[A-Za-z0-9_-]{1,119}|[A-Fa-f0-9]{8}-[A-Fa-f0-9]{4}-[A-Fa-f0-9]{4}-[A-Fa-f0-9]{4}-[A-Fa-f0-9]{12})\z", RegexOptions.CultureInvariant)]
    private static partial Regex RequestId();
}
