using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using AdminCli.Core.Security;

namespace AdminCli.Core.Tests;

public sealed record Sample(string Name, int Count);

[JsonSerializable(typeof(Sample))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
public sealed partial class TestJsonContext : JsonSerializerContext;

public sealed class ReadOnlyPolicyTests
{
    private static bool IsRead(string c) => c is "members list" or "meta get";

    [Theory]
    [InlineData("members list", false, true)]
    [InlineData("members delete", false, false)]
    [InlineData("members delete", true, true)]
    [InlineData("unknown command", false, false)] // fail-closed
    [InlineData("", false, false)]
    public void AllowsOnlyReadsWithoutFlag(string command, bool allowWrite, bool expected) =>
        Assert.Equal(expected, ReadOnlyPolicy.IsAllowed(command, allowWrite, IsRead));
}

public sealed class BodyReaderTests
{
    [Fact]
    public void ReadsInlineJson() =>
        Assert.Equal(new Sample("中文", 2), BodyReader.Read("""{"name":"中文","count":2}""", TestJsonContext.Default.Sample));

    [Fact]
    public void ReadsFile()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, """{"name":"f","count":1}""");
            Assert.Equal(new Sample("f", 1), BodyReader.Read("@" + path, TestJsonContext.Default.Sample));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void ReadsStdin() =>
        Assert.Equal(new Sample("s", 3),
            BodyReader.Read("-", TestJsonContext.Default.Sample, new StringReader("""{"name":"s","count":3}""")));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("{not json")]
    [InlineData("null")]
    [InlineData("@/nonexistent/dir/body.json")]
    public void InvalidInputIsUsageError(string body)
    {
        var ex = Assert.Throws<UsageException>(() => BodyReader.Read(body, TestJsonContext.Default.Sample));
        Assert.Equal(ExitCodes.Usage, ex.ExitCode);
    }
}

public sealed class ExceptionMapperTests
{
    [Fact]
    public void CliExceptionPassesThrough()
    {
        var original = new WriteBlockedException("members delete");
        Assert.Same(original, ExceptionMapper.Map(original));
        Assert.Equal(ExitCodes.WriteBlocked, original.ExitCode);
        Assert.Contains("--allow-write", original.Message);
    }

    public static TheoryData<Exception, int> Cases => new()
    {
        { new HttpRequestException("refused"), ExitCodes.Network },
        { new TaskCanceledException("t", new TimeoutException()), ExitCodes.Network },
        { new TimeoutException(), ExitCodes.Network },
        { new ValidationException("v"), ExitCodes.Usage },
        { new ArgumentOutOfRangeException("x"), ExitCodes.Usage },
        { new FormatException("f"), ExitCodes.Usage },
        { new InvalidOperationException("boom"), ExitCodes.InternalError },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void MapsToExitCode(Exception exception, int exitCode) =>
        Assert.Equal(exitCode, ExceptionMapper.Map(exception).ExitCode);

    [Theory]
    [InlineData(401, ExitCodes.Auth)]
    [InlineData(403, ExitCodes.Auth)]
    [InlineData(404, ExitCodes.ApiError)]
    [InlineData(500, ExitCodes.ApiError)]
    public void ApiStatusMapping(int status, int exitCode) =>
        Assert.Equal(exitCode, ApiErrorException.ExitCodeForStatus(status));
}

public sealed class CliOutputTests
{
    [Fact]
    public void WritesCompactJsonWithoutEscapingNonAscii()
    {
        using var stdout = new MemoryStream();
        var output = new CliOutput(stdout, new StringWriter());
        output.Write(new Sample("张三 <a&b>", 1), TestJsonContext.Default.Sample);
        var text = Encoding.UTF8.GetString(stdout.ToArray());
        Assert.Contains("张三 <a&b>", text);
        Assert.EndsWith("\n", text);
        Assert.Equal("张三 <a&b>", JsonDocument.Parse(text).RootElement.GetProperty("name").GetString());
    }

    [Fact]
    public void WritesStructuredErrorToStderr()
    {
        var stderr = new StringWriter();
        var output = new CliOutput(new MemoryStream(), stderr);
        output.WriteError(new CliError(6, "not found", 404, "NotFound", "req-1", "members get", null));
        var error = JsonDocument.Parse(stderr.ToString()).RootElement.GetProperty("error");
        Assert.Equal(6, error.GetProperty("exitCode").GetInt32());
        Assert.Equal("req-1", error.GetProperty("requestId").GetString());
        Assert.False(error.TryGetProperty("details", out _));
    }
}
