using AdminCli.Core.Errors;
using AdminCli.Cli;

namespace WorkBuddy.Admin.Cli;

/// <summary>
/// Per-invocation access to the WorkBuddy (Tencent Code Assistant) API: lazily builds the generated
/// client from global options and environment variables. All endpoints require an enterprise-app
/// API key (<c>pt_…</c>) from the admin console's open-platform page; personal keys are rejected.
/// </summary>
internal sealed class WorkBuddyContext(Func<WorkBuddyGlobalOptions> getOptions) : IDisposable
{
    public const string ApiKeyEnv = "WORKBUDDY_API_KEY";
    public const string EnterpriseIdEnv = "WORKBUDDY_ENTERPRISE_ID";
    public const string BaseUrlEnv = "WORKBUDDY_BASE_URL";

    /// <summary>Request options for read operations: retry 408/429/5xx up to 3 attempts honoring Retry-After.</summary>
    public static AutoSDKRequestOptions Read { get; } = new()
    {
        Retry = new AutoSDKRetryOptions { MaxAttempts = 3 },
    };

    /// <summary>Request options for write operations: never retried (writes are not idempotent).</summary>
    public static AutoSDKRequestOptions? Write => null;

    private WorkBuddyGlobalOptions Options => getOptions();

    private WorkBuddyAdminClient? _client;

    /// <summary>Authenticated client (requires WORKBUDDY_API_KEY).</summary>
    public WorkBuddyAdminClient Client => _client ??= CreateClient();

    /// <summary>Enterprise id from --enterprise-id or WORKBUDDY_ENTERPRISE_ID.</summary>
    public string EnterpriseId => FirstNonEmpty(Options.EnterpriseId, Environment.GetEnvironmentVariable(EnterpriseIdEnv))
        ?? throw new UsageException(
            $"缺少企业 ID：请传入 --enterprise-id 或设置环境变量 {EnterpriseIdEnv}。");

    private WorkBuddyAdminClient CreateClient()
    {
        CliInvocation.ThrowIfApiBlocked();
        var baseUrl = FirstNonEmpty(Options.BaseUrl, Environment.GetEnvironmentVariable(BaseUrlEnv))
            ?? WorkBuddyAdminClient.DefaultBaseUrl;
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri) || baseUri.Scheme is not ("https" or "http"))
        {
            throw new UsageException($"无效的 base URL：'{baseUrl}'。");
        }

        var apiKey = Environment.GetEnvironmentVariable(ApiKeyEnv);
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new UsageException(
                $"缺少 API Key：请设置环境变量 {ApiKeyEnv}（企业应用 pt_ 前缀密钥；出于安全考虑不支持命令行传入）。");
        }

        var client = new WorkBuddyAdminClient(new HttpClient { Timeout = TimeSpan.FromSeconds(100) }, baseUri);
        client.AuthorizeUsingBearer(apiKey.Trim());
        return client;
    }

    private static string? FirstNonEmpty(params string?[] values) =>
        values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v))?.Trim();

    public void Dispose()
    {
        _client?.Dispose();
    }
}
