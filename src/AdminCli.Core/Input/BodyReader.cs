using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using AdminCli.Core.Errors;

namespace AdminCli.Core.Input;

/// <summary>Reads a request body given as inline JSON, <c>@path/to/file.json</c>, or <c>-</c> (stdin).</summary>
public static class BodyReader
{
    public static T Read<T>(string body, JsonTypeInfo<T> typeInfo, TextReader? stdin = null)
    {
        var json = ReadText(body, stdin);
        T? value;
        try
        {
            value = JsonSerializer.Deserialize(json, typeInfo);
        }
        catch (JsonException ex)
        {
            throw new UsageException($"--body 不是有效的 JSON：{ex.Message}", ex);
        }
        return value ?? throw new UsageException("--body 不能为 null。");
    }

    internal static string ReadText(string body, TextReader? stdin)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new UsageException("--body 不能为空。");
        }
        if (body == "-")
        {
            return (stdin ?? Console.In).ReadToEnd();
        }
        if (body.StartsWith('@'))
        {
            var path = body[1..];
            try
            {
                return File.ReadAllText(path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                throw new UsageException($"无法读取 --body 文件 '{path}'：{ex.Message}", ex);
            }
        }
        return body;
    }
}
