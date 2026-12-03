using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using AdminCli.Core.Output;
using Qoder.Admin.Cli.Doubao;

namespace Qoder.Doubao.Tests;

public sealed class DoubaoTests
{
    private const string Key = "fixture-key";
    private const string Org = "org_fixture";
    private const string Stats = "{\"totalMembers\":9,\"billableMembers\":8,\"adminMembers\":1,\"purchasedSeats\":10,\"remainingSeats\":2,\"unexpected\":\"private\"}";
    private const string Usage = "usage member-summary --member-id member_1 --start-date 2026-06-01T08:00:00+08:00 --end-date ";

    [Theory]
    [InlineData("config check", "{\"configured\":true}")]
    [InlineData("members stats", "{\"totalMembers\":9,\"billableMembers\":8,\"adminMembers\":1,\"purchasedSeats\":10,\"remainingSeats\":2}")]
    public async Task StatisticsReturnsOnlyTheCommandProjection(string command, string expected)
    {
        var result = await Invoke(command, request =>
        {
            AssertGet(request, "/members/statistics");
            return Reply(HttpStatusCode.OK, Stats);
        });
        AssertSuccess(result, expected);
    }

    [Theory]
    [InlineData("[]", "{\"found\":false,\"role\":null,\"status\":null}")]
    [InlineData("[{\"email\":\"a+b@example.test\",\"name\":\"private\",\"id\":\"member_1\",\"role\":\"org_member\",\"status\":\"ENABLED\"}]", "{\"found\":true,\"role\":\"org_member\",\"status\":\"ENABLED\"}")]
    [InlineData("[{\"role\":\"org_member\",\"status\":\"DELETED\"}]", "{\"found\":false,\"role\":null,\"status\":null}")]
    public async Task LookupIsExactAndDoesNotReturnPersonalFields(string members, string expected)
    {
        var result = await Invoke("members lookup --email a+b@example.test", request =>
        {
            AssertGet(request, "/members");
            var query = Uri.UnescapeDataString(request.RequestUri!.Query);
            Assert.Contains("email=a+b@example.test", query);
            Assert.Contains("maxResults=1", query);
            Assert.DoesNotContain("includeDeleted", query);
            return Reply(HttpStatusCode.OK, $$"""{"members":{{members}},"nextToken":"private"}""");
        });
        AssertSuccess(result, expected);
    }

    [Fact]
    public async Task UsageProjectsToTotalAndAcceptsExactlySevenDays()
    {
        var result = await Invoke(Usage + "2026-06-08T00:00:00Z", request =>
        {
            AssertGet(request, "/members/member_1/usage-summary");
            var query = Uri.UnescapeDataString(request.RequestUri!.Query);
            Assert.Contains("groupBy=source", query);
            Assert.Contains("startDate=2026-06-01T08:00:00+08:00", query);
            Assert.Contains("endDate=2026-06-08T00:00:00Z", query);
            return Reply(HttpStatusCode.OK, """{"summary":{"private_source":1.24,"other":4.50}}""");
        });
        AssertSuccess(result, """{"totalCredits":5.74}""");
    }

    [Theory]
    [InlineData("members delete --member-id member_1 --allow-write")]
    [InlineData("members list")]
    [InlineData("members stats --base-url https://example.test")]
    [InlineData("members stats --org-id different")]
    [InlineData("members lookup --email a@example.test;false")]
    [InlineData(Usage + "2026-06-07T24:00:00Z")]
    [InlineData(Usage + "2026-06-08T00:00:00.0000001Z")]
    [InlineData(Usage + "2026-06-01T00:00:00Z")]
    public async Task InvalidArgumentsDoNotCreateTransport(string command)
    {
        var result = await Invoke(command);
        AssertError(result, 2, "INVALID_ARGUMENTS");
    }

    [Theory]
    [InlineData(null, Org)]
    [InlineData(Key, "")]
    [InlineData(Key, "../other")]
    public async Task MissingOrInvalidCredentialsDoNotCreateTransport(string? key, string org)
    {
        var result = await Invoke("config check", key: key, org: org);
        AssertError(result, 2, "CONFIGURATION_REQUIRED");
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, 4, "QODER_AUTH", "req_fixture", "req_fixture")]
    [InlineData(HttpStatusCode.Forbidden, 4, "QODER_AUTH", "req_fixture-key", null)]
    [InlineData(HttpStatusCode.BadRequest, 6, "QODER_API_ERROR", "https://example.test/", null)]
    public async Task ErrorsDoNotEchoUpstreamPayload(HttpStatusCode status, int exit, string code, string id, string? expectedId)
    {
        var result = await Invoke("config check", _ => Reply(status,
            $$"""{"code":"secret-code","message":"{{Key}} private message","requestId":"{{id}}","details":["hidden detail"]}"""));
        var error = AssertError(result, exit, code);
        Assert.Equal((int)status, (int?)error["httpStatus"]);
        Assert.Equal(expectedId, (string?)error["requestId"]);
        foreach (var secret in new[] { Key, "private message", "hidden detail", "secret-code" })
        {
            Assert.DoesNotContain(secret, result.Stderr);
        }
    }

    [Fact]
    public async Task NetworkErrorDoesNotEchoExceptionDetails()
    {
        var result = await Invoke("config check", _ => throw new HttpRequestException(Key), expectedRequests: 3);
        AssertError(result, 3, "NETWORK_ERROR");
        Assert.DoesNotContain(Key, result.Stderr);
    }

    [Fact]
    public async Task RedirectsAreAnErrorAndDisabledInProductionTransport()
    {
        using var handler = DoubaoApp.CreateHandler();
        Assert.False(handler.AllowAutoRedirect);
        Assert.False(handler.UseProxy);
        var result = await Invoke("config check", _ => new HttpResponseMessage(HttpStatusCode.Redirect)
        {
            Headers = { Location = new Uri("https://example.test/") },
        });
        AssertError(result, 6, "QODER_API_ERROR");
    }

    private static async Task<Result> Invoke(string command, Func<HttpRequestMessage, HttpResponseMessage>? respond = null,
        string? key = Key, string org = Org, int expectedRequests = 1)
    {
        using var stdout = new MemoryStream();
        using var stderr = new StringWriter();
        var factoryCalls = 0;
        var requests = 0;
        var unexpectedEnvironmentReads = new List<string>();
        var code = await DoubaoApp.RunAsync(command.Split(' '), new CliOutput(stdout, stderr), "0.1.0", name =>
        {
            switch (name)
            {
                case "QODER_API_KEY": return key;
                case "QODER_ORG_ID": return org;
                default:
                    unexpectedEnvironmentReads.Add(name);
                    return "https://example.test";
            }
        }, () =>
        {
            factoryCalls++;
            return new StubHandler(request =>
            {
                requests++;
                return respond!(request);
            });
        });
        Assert.Empty(unexpectedEnvironmentReads);
        Assert.Equal(respond is null ? 0 : 1, factoryCalls);
        Assert.Equal(respond is null ? 0 : expectedRequests, requests);
        return new Result(code, Encoding.UTF8.GetString(stdout.ToArray()), stderr.ToString());
    }

    private static void AssertGet(HttpRequestMessage request, string path)
    {
        Assert.Equal(HttpMethod.Get, request.Method);
        Assert.Equal("https://api.qoder.com", request.RequestUri!.GetLeftPart(UriPartial.Authority));
        Assert.Equal($"/v1/organizations/{Org}{path}", request.RequestUri.AbsolutePath);
        Assert.Equal("Bearer", request.Headers.Authorization?.Scheme);
        Assert.Equal(Key, request.Headers.Authorization?.Parameter);
    }

    private static HttpResponseMessage Reply(HttpStatusCode status, string json) => new(status)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json"),
    };

    private static void AssertSuccess(Result result, string expected)
    {
        Assert.Equal(0, result.Code);
        Assert.Empty(result.Stderr);
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(result.Stdout)), result.Stdout);
    }

    private static JsonNode AssertError(Result result, int status, string code)
    {
        Assert.Equal(status, result.Code);
        Assert.Empty(result.Stdout);
        var error = JsonNode.Parse(result.Stderr)!["error"]!;
        Assert.Equal(status, (int?)error["exitCode"]);
        Assert.Equal(code, (string?)error["code"]);
        return error;
    }

    private sealed record Result(int Code, string Stdout, string Stderr);

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(respond(request));
    }
}
