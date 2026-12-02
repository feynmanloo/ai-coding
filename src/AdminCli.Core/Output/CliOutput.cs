using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using AdminCli.Core.Errors;

namespace AdminCli.Core.Output;

/// <summary>
/// The only way commands write output. stdout carries result data only (JSON by default);
/// stderr carries a structured error envelope. Serialization always goes through a JsonTypeInfo (AOT-safe).
/// </summary>
public sealed class CliOutput(Stream stdout, TextWriter stderr)
{
    // Keep CJK and other non-ASCII text readable instead of \uXXXX escapes; output is not embedded in HTML.
    private static readonly JsonWriterOptions WriterOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static CliOutput Console { get; } =
        new(System.Console.OpenStandardOutput(), System.Console.Error);

    public void Write<T>(T value, JsonTypeInfo<T> typeInfo)
    {
        using (var writer = new Utf8JsonWriter(stdout, WriterOptions))
        {
            JsonSerializer.Serialize(writer, value, typeInfo);
        }
        stdout.WriteByte((byte)'\n');
        stdout.Flush();
    }

    /// <summary>Writes text verbatim (e.g. CSV exports).</summary>
    public void WriteRaw(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        stdout.Write(bytes);
        if (text.Length > 0 && text[^1] != '\n')
        {
            stdout.WriteByte((byte)'\n');
        }
        stdout.Flush();
    }

    public void WriteError(CliError error)
    {
        using var buffer = new MemoryStream();
        using (var writer = new Utf8JsonWriter(buffer, WriterOptions))
        {
            JsonSerializer.Serialize(writer, new CliErrorEnvelope(error), AppJsonContext.Default.CliErrorEnvelope);
        }
        stderr.WriteLine(Encoding.UTF8.GetString(buffer.ToArray()));
        stderr.Flush();
    }
}
