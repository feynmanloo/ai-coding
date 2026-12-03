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

        config check
        members stats
        members lookup --email <email>
        usage member-summary --member-id <id> --start-date <RFC3339> --end-date <RFC3339>
        --help
        --version

        由管理员预置 QODER_API_KEY 和 QODER_ORG_ID。不接受凭据或组织覆盖参数。
        """;

    internal static HttpClientHandler CreateHandler() => new() { AllowAutoRedirect = false, UseProxy = false };

    // Nullary factory and environment lookup are supplied by the entry point, not by user input.
    internal static async Task<int> RunAsync(string[] args, CliOutput output, string version,
        Func<string, string?> readEnvironment, Func<HttpMessageHandler> createHandler, CancellationToken ct = default)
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

        string? key = null;
        string? org = null;
        try
        {
            var execute = Parse(args);
            key = readEnvironment(QoderConnection.ApiKeyEnv)?.Trim();
            org = readEnvironment(QoderConnection.OrgIdEnv)?.Trim();
            if (key is null || !BearerToken().IsMatch(key) || org is null || !Identifier().IsMatch(org))
            {
                return Fail(output, ExitCodes.Usage, "CONFIGURATION_REQUIRED", "请联系管理员检查 Qoder API Key 和组织 ID 配置。");
            }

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
