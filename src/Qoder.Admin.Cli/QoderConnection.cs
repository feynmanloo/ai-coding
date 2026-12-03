namespace Qoder.Admin.Cli;

/// <summary>Shared SDK client setup. Each entry point owns configuration and transport policy.</summary>
internal static class QoderConnection
{
    public const string ApiKeyEnv = "QODER_API_KEY";
    public const string OrgIdEnv = "QODER_ORG_ID";
    public const string BaseUrlEnv = "QODER_BASE_URL";

    public static AutoSDKRequestOptions Read { get; } = new()
    {
        Retry = new AutoSDKRetryOptions { MaxAttempts = 3 },
    };

    public static QoderAdminClient Create(Uri baseUri, string? apiKey, HttpMessageHandler? handler = null)
    {
        var http = handler is null ? new HttpClient() : new HttpClient(handler);
        http.Timeout = TimeSpan.FromSeconds(100);
        var client = new QoderAdminClient(http, baseUri);
        if (apiKey is not null)
        {
            client.AuthorizeUsingBearer(apiKey.Trim());
        }
        return client;
    }
}
