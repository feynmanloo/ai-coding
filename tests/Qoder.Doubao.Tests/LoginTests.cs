using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using AdminCli.Core.Output;
using Qoder.Admin.Cli.Doubao;

namespace Qoder.Doubao.Tests;

public sealed class LoginTests
{
    private const string Token = "fake.jwt.value";
    private const string Key = "fixture-key-not-for-output";
    private const string OrgId = "org_delivered_fixture";

    [Fact]
    public async Task LoopbackRejectsWrongStateAndExchangesWithPkceWithoutSecret()
    {
        var socket = TcpListener.Create(0);
        socket.Start();
        var port = ((IPEndPoint)socket.LocalEndpoint).Port;
        socket.Stop();
        var callback = $"http://127.0.0.1:{port}/callback";
        string? challenge = null;
        using var browser = new HttpClient();
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        using var http = new HttpClient(new Stub(async (request, ct) =>
        {
            Assert.Equal("https://id.mworkspace.cn/api/login/oauth/access_token", request.RequestUri!.AbsoluteUri);
            Assert.Equal(HttpMethod.Post, request.Method);
            var form = Parse(await request.Content!.ReadAsStringAsync(ct));
            Assert.Equal("authorization_code", form["grant_type"]);
            Assert.Equal(DoubaoLogin.ClientId, form["client_id"]);
            Assert.Equal("fixture-code", form["code"]);
            Assert.Equal(callback, form["redirect_uri"]);
            Assert.False(form.ContainsKey("client_secret"));
            var proof = Convert.ToBase64String(SHA256.HashData(Encoding.ASCII.GetBytes(form["code_verifier"])))
                .TrimEnd('=').Replace('+', '-').Replace('/', '_');
            Assert.Equal(challenge, proof);
            return Reply($$"""{"access_token":"{{Token}}"}""");
        }));
        Task? browserTask = null;
        var login = new DoubaoLogin(http, (uri, ct) =>
        {
            var query = Parse(uri.Query.TrimStart('?'));
            Assert.Equal("S256", query["code_challenge_method"]);
            challenge = query["code_challenge"];
            browserTask = VisitAsync(query["state"], ct);
            return Task.FromResult(true);
        }, _ => { }, callback: callback);
        Assert.Equal(Token, await login.AuthenticateAsync(false, deadline.Token));
        await browserTask!;

        async Task VisitAsync(string state, CancellationToken ct)
        {
            using var rejected = await browser.GetAsync(callback + "?state=wrong&code=wrong", ct);
            Assert.Equal(HttpStatusCode.BadRequest, rejected.StatusCode);
            using var accepted = await browser.GetAsync(callback + $"?state={state}&code=fixture-code", ct);
            Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
        }
    }

    [Theory]
    [InlineData(false, HttpStatusCode.OK, null, 0, null)]
    [InlineData(true, HttpStatusCode.Forbidden, null, 2, "RESOURCE_FORBIDDEN")]
    [InlineData(true, HttpStatusCode.OK, OrgId, 0, null)]
    [InlineData(true, HttpStatusCode.OK, null, 2, "RESOURCE_ORG_ID_INVALID")]
    [InlineData(true, HttpStatusCode.OK, "../other", 2, "RESOURCE_ORG_ID_INVALID")]
    [InlineData(true, HttpStatusCode.OK, OrgId, 2, "RESOURCE_ORG_ID_INVALID", "organization_id")]
    public async Task DeviceFlowOnlyFetchesWhenRequestedAndDoesNotPrintSecrets(bool withKey, HttpStatusCode status,
        string? resourceOrgId, int expectedExit, string? error, string field = "org_id")
    {
        if (OperatingSystem.IsWindows()) return;
        var directory = Path.Combine(Path.GetTempPath(), $"qoder-fixture-{Guid.NewGuid():N}");
        var store = new DoubaoKeyStore(directory);
        try
        {
            using var stdout = new MemoryStream();
            using var stderr = new StringWriter();
            var polls = 0;
            var resourceCalls = 0;
            var args = withKey ? new[] { "login", "--device", "--with-apikey" } : ["login", "--device"];
            var exit = await DoubaoApp.RunAsync(args, new CliOutput(stdout, stderr), "test",
                name => name == "QODER_DOUBAO_ISOLATED_RUNTIME" ? "1" : null,
                () => new Stub(async (request, ct) =>
                {
                    switch (request.RequestUri!.AbsolutePath)
                    {
                        case "/api/device-auth":
                            Assert.Equal("application/x-www-form-urlencoded", request.Content!.Headers.ContentType!.MediaType);
                            Assert.Equal(DoubaoLogin.ClientId, Parse(await request.Content.ReadAsStringAsync(ct))["client_id"]);
                            return Reply("""{"device_code":"fixture-device-code","verification_uri":"https://id.mworkspace.cn/login/oauth/device/abc?cancelToken=hidden","user_code":"abc","interval":1,"expires_in":120}""");
                        case "/api/login/oauth/access_token":
                            var form = Parse(await request.Content!.ReadAsStringAsync(ct));
                            Assert.Equal("fixture-device-code", form["device_code"]);
                            Assert.False(form.ContainsKey("client_secret"));
                            return ++polls == 1 ? Reply("""{"error":"authorization_pending"}""", HttpStatusCode.BadRequest)
                                : Reply($$"""{"access_token":"{{Token}}"}""");
                        case "/api/v1/cli/credentials":
                            resourceCalls++;
                            Assert.Equal("https://sample.mworkspace.cn", request.RequestUri.GetLeftPart(UriPartial.Authority));
                            Assert.Equal("?purpose=qoder", request.RequestUri.Query);
                            Assert.Equal(Token, request.Headers.Authorization!.Parameter);
                            var orgField = resourceOrgId is null ? "" : $"\"{field}\":\"{resourceOrgId}\",";
                            return Reply($$"""{"keys":[{"name":"primary",{{orgField}}"key":"{{Key}}"}]}""", status);
                        default: throw new InvalidOperationException(request.RequestUri.AbsoluteUri);
                    }
                }), TestContext.Current.CancellationToken, getStore: () => store, showPrompt: stderr.WriteLine);
            Assert.Equal(expectedExit, exit);
            Assert.Equal(2, polls);
            Assert.Equal(withKey ? 1 : 0, resourceCalls);
            var result = Encoding.UTF8.GetString(stdout.ToArray());
            Assert.DoesNotContain(Key, result + stderr);
            Assert.DoesNotContain(OrgId, result + stderr);
            Assert.DoesNotContain(Token, result + stderr);
            Assert.DoesNotContain("fixture-device-code", result + stderr);
            Assert.DoesNotContain("cancelToken", result + stderr);
            if (error is not null) Assert.Contains(error, stderr.ToString());
            else Assert.Contains("\"authenticated\":true", result);
            var persisted = new DoubaoKeyStore(directory).Read();
            if (!withKey || expectedExit != 0)
            {
                Assert.Null(persisted);
                Assert.False(Directory.Exists(directory));
                return;
            }
            Assert.Equal(new QoderCredentials(Key, OrgId), persisted);
            Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, File.GetUnixFileMode(Path.Combine(directory, "key")));

            foreach (var command in new[] { new[] { "status" }, new[] { "members", "stats" } })
            {
                stdout.SetLength(0);
                var businessRequests = 0;
                var businessExit = await DoubaoApp.RunAsync(command, new CliOutput(stdout, stderr), "test", name => name switch
                {
                    "QODER_DOUBAO_ISOLATED_RUNTIME" => "1",
                    "QODER_ORG_ID" => "wrong_environment_org",
                    _ => null,
                }, () => new Stub((request, _) =>
                {
                    businessRequests++;
                    Assert.Equal($"https://api.qoder.com/v1/organizations/{OrgId}/members/statistics", request.RequestUri!.AbsoluteUri);
                    Assert.Equal(Key, request.Headers.Authorization!.Parameter);
                    return Task.FromResult(Reply("""{"totalMembers":5}"""));
                }), TestContext.Current.CancellationToken, getStore: () => new DoubaoKeyStore(directory));
                Assert.Equal(0, businessExit);
                Assert.Equal(1, businessRequests);
                Assert.Contains(command[0] == "status" ? "\"logged_in\":true" : "\"totalMembers\":5", Encoding.UTF8.GetString(stdout.ToArray()));
            }
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task LegacyKeyCannotBePairedWithEnvironmentOrgId()
    {
        if (OperatingSystem.IsWindows()) return;
        var directory = Path.Combine(Path.GetTempPath(), $"qoder-fixture-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        try
        {
            using (var legacy = new FileStream(Path.Combine(directory, "key"), new FileStreamOptions
            {
                Mode = FileMode.CreateNew, Access = FileAccess.Write,
                UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite,
            }))
            {
                legacy.Write(Encoding.UTF8.GetBytes(Key));
            }
            using var stdout = new MemoryStream();
            using var stderr = new StringWriter();
            var transportCalls = 0;
            var code = await DoubaoApp.RunAsync(["members", "stats"], new CliOutput(stdout, stderr), "test", name => name switch
            {
                "QODER_DOUBAO_ISOLATED_RUNTIME" => "1",
                "QODER_ORG_ID" => OrgId,
                _ => null,
            }, () => { transportCalls++; return new HttpClientHandler(); }, TestContext.Current.CancellationToken,
                getStore: () => new DoubaoKeyStore(directory));
            Assert.Equal(2, code);
            Assert.Equal(0, transportCalls);
            Assert.Contains("CONFIGURATION_REQUIRED", stderr.ToString());
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task TimeoutReturnsNonzeroWithoutFetchingResource()
    {
        using var stdout = new MemoryStream();
        using var stderr = new StringWriter();
        var code = await DoubaoApp.RunAsync(["login", "--device"], new CliOutput(stdout, stderr), "test", _ => null,
            () => new Stub(async (_, ct) =>
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, ct);
                throw new InvalidOperationException();
            }), TestContext.Current.CancellationToken, loginTimeout: TimeSpan.FromMilliseconds(100));
        Assert.Equal(1, code);
        Assert.Contains("LOGIN_TIMEOUT", stderr.ToString());
        Assert.Empty(stdout.ToArray());
    }

    private static Dictionary<string, string> Parse(string form) => form.Split('&').Select(value => value.Split('=', 2))
        .ToDictionary(pair => WebUtility.UrlDecode(pair[0]), pair => WebUtility.UrlDecode(pair[1]));

    private static HttpResponseMessage Reply(string json, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private sealed class Stub(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            handler(request, cancellationToken);
    }
}
