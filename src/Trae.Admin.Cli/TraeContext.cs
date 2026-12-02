using AdminCli.Cli;
using AdminCli.Core;
using AdminCli.Core.Errors;
using Trae.Admin;

namespace Trae.Admin.Cli;

/// <summary>
/// Per-invocation access to the Trae enterprise API. Two-step auth: fetch an access_token with the
/// application credentials (<c>TRAE_APP_ID</c>/<c>TRAE_APP_SECRET</c>), cache it for the process
/// lifetime, and transparently refresh it via <see cref="TraeAuthHandler"/> when the API reports
/// 401 or code 1002 (expired).
/// </summary>
internal sealed class TraeContext(Func<TraeGlobalOptions> getOptions) : IDisposable
{
    public const string AppIdEnv = "TRAE_APP_ID";
    public const string AppSecretEnv = "TRAE_APP_SECRET";
    public const string BaseUrlEnv = "TRAE_BASE_URL";

    /// <summary>Request options for read operations: retry 408/429/5xx up to 3 attempts honoring Retry-After (Trae rate limit is HTTP 429 + code 64290).</summary>
    public static AutoSDKRequestOptions Read { get; } = new()
    {
        Retry = new AutoSDKRetryOptions { MaxAttempts = 3 },
    };

    /// <summary>Request options for write operations: never retried (writes are not idempotent).</summary>
    public static AutoSDKRequestOptions? Write => null;

    private const int TokenTimeoutSeconds = 30;
    private const int RequestTimeoutSeconds = 100;

    private TraeGlobalOptions Options => getOptions();

    private TraeAdminClient? _client;
    private TraeAdminClient? _tokenClient;
    private string? _token;

    /// <summary>Authenticated client for business endpoints (token managed by <see cref="TraeAuthHandler"/>).</summary>
    public TraeAdminClient Client => _client ??= CreateBusinessClient();

    private TraeAdminClient CreateBusinessClient()
    {
        CliInvocation.ThrowIfApiBlocked();
        var client = new TraeAdminClient(
            new HttpClient(new TraeAuthHandler(this)) { Timeout = TimeSpan.FromSeconds(RequestTimeoutSeconds) },
            BaseUri);
        // Placeholder to satisfy the generated security resolver; TraeAuthHandler overwrites the
        // Authorization header with the real token on every request (and on refresh-replay).
        client.AuthorizeUsingBearer("cli-managed-token");
        return client;
    }

    /// <summary>Base URI from --base-url or TRAE_BASE_URL, else the documented default (dedicated-domain enterprises override it).</summary>
    private Uri BaseUri
    {
        get
        {
            var baseUrl = FirstNonEmpty(Options.BaseUrl, Environment.GetEnvironmentVariable(BaseUrlEnv))
                ?? TraeAdminClient.DefaultBaseUrl;
            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri)
                || baseUri.Scheme is not ("https" or "http"))
            {
                throw new UsageException($"无效的 base URL：'{baseUrl}'。");
            }
            return baseUri;
        }
    }

    /// <summary>Fetches (and caches) an access_token via POST /openapi/v1/auth/token. Called by <see cref="TraeAuthHandler"/>.</summary>
    internal async Task<string> GetTokenAsync(CancellationToken cancellationToken)
    {
        if (_token is { } cached)
        {
            return cached;
        }

        _tokenClient ??= new TraeAdminClient(
            new HttpClient { Timeout = TimeSpan.FromSeconds(TokenTimeoutSeconds) },
            BaseUri);
        var (appId, appSecret) = Credentials;
        var response = await _tokenClient.Auth.CreateAccessTokenAsync(appId, appSecret, Read, cancellationToken)
            .ConfigureAwait(false);
        TraeEnvelope.Check(response);
        var token = response.Data?.AccessToken;
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ApiErrorException(ExitCodes.Auth, "获取访问令牌失败：响应中没有 access_token。")
            {
                Code = response.Code?.ToString(),
                RequestId = response.RequestId,
            };
        }
        return _token = token;
    }

    /// <summary>Drops the cached token so the next request fetches a fresh one (code 1002 / HTTP 401).</summary>
    internal void InvalidateToken() => _token = null;

    /// <summary>Application credentials, env-var only (never command line: values would leak into process lists and shell history).</summary>
    private (string AppId, string AppSecret) Credentials
    {
        get
        {
            var appId = Environment.GetEnvironmentVariable(AppIdEnv);
            var appSecret = Environment.GetEnvironmentVariable(AppSecretEnv);
            if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(appSecret))
            {
                throw new UsageException(
                    $"缺少应用凭据：请设置环境变量 {AppIdEnv} 与 {AppSecretEnv}（在 TRAE 企业版控制台「企业配置 > 开放平台 > 应用凭据」中创建；出于安全考虑不支持命令行传入）。");
            }
            return (appId.Trim(), appSecret.Trim());
        }
    }

    private static string? FirstNonEmpty(params string?[] values) =>
        values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v))?.Trim();

    public void Dispose()
    {
        _client?.Dispose();
        _tokenClient?.Dispose();
    }
}
