using AdminCli.Core.Errors;
using AdminCli.Cli;

namespace Qoder.Admin.Cli;

/// <summary>
/// Per-invocation access to the Qoder API: lazily builds the generated client from global options and environment
/// variables, so commands that need no credentials (e.g. <c>meta get</c>) never require them.
/// </summary>
internal sealed class QoderContext(Func<QoderGlobalOptions> getOptions) : IDisposable
{
    public const string ApiKeyEnv = "QODER_API_KEY";
    public const string OrgIdEnv = "QODER_ORG_ID";
    public const string BaseUrlEnv = "QODER_BASE_URL";

    /// <summary>Request options for read operations: retry 408/429/5xx up to 3 attempts honoring Retry-After.</summary>
    public static AutoSDKRequestOptions Read { get; } = new()
    {
        Retry = new AutoSDKRetryOptions { MaxAttempts = 3 },
    };

    /// <summary>Request options for write operations: never retried (writes are not idempotent).</summary>
    public static AutoSDKRequestOptions? Write => null;

    private QoderGlobalOptions Options => getOptions();

    private QoderAdminClient? _client;
    private QoderAdminClient? _anonymousClient;

    /// <summary>Authenticated client (requires QODER_API_KEY).</summary>
    public QoderAdminClient Client => _client ??= CreateClient(authenticate: true);

    /// <summary>Client without credentials, for public endpoints.</summary>
    public QoderAdminClient AnonymousClient => _anonymousClient ??= CreateClient(authenticate: false);

    /// <summary>Organization id from --org-id or QODER_ORG_ID.</summary>
    public string OrgId => FirstNonEmpty(Options.OrgId, Environment.GetEnvironmentVariable(OrgIdEnv))
        ?? throw new UsageException($"缺少组织 ID：请传入 --org-id 或设置环境变量 {OrgIdEnv}。");

    private QoderAdminClient CreateClient(bool authenticate)
    {
        CliInvocation.ThrowIfApiBlocked();
        var baseUrl = FirstNonEmpty(Options.BaseUrl, Environment.GetEnvironmentVariable(BaseUrlEnv))
            ?? QoderAdminClient.DefaultBaseUrl;
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri) || baseUri.Scheme is not ("https" or "http"))
        {
            throw new UsageException($"无效的 base URL：'{baseUrl}'。");
        }

        string? apiKey = null;
        if (authenticate)
        {
            apiKey = Environment.GetEnvironmentVariable(ApiKeyEnv);
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new UsageException($"缺少 API Key：请设置环境变量 {ApiKeyEnv}（出于安全考虑不支持命令行传入）。");
            }
        }

        var client = new QoderAdminClient(new HttpClient { Timeout = TimeSpan.FromSeconds(100) }, baseUri);
        if (apiKey is not null)
        {
            client.AuthorizeUsingBearer(apiKey.Trim());
        }
        return client;
    }

    private static string? FirstNonEmpty(params string?[] values) =>
        values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v))?.Trim();

    public void Dispose()
    {
        _client?.Dispose();
        _anonymousClient?.Dispose();
    }
}
