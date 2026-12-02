using AdminCli.Core.Errors;

namespace WorkBuddy.Admin.Cli;

/// <summary>Helpers for turning CLI option strings into SDK types with clear usage errors.</summary>
internal static class Options
{
    /// <summary>
    /// Parses a wire-format enum value using the SDK's generated converters. Accepting wire values
    /// keeps the CLI aligned with the API docs instead of C# member names.
    /// </summary>
    public static T? ParseEnum<T>(string? value, Func<string, T?> toEnum, Func<T, string> toValueString, string option)
        where T : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        return toEnum(value.Trim()) ?? throw new UsageException(
            $"{option} 取值无效：'{value}'。可选值：{string.Join(", ", Enum.GetValues<T>().Select(toValueString))}。");
    }

    /// <summary>Reads a secret from stdin (first line), so it never appears in the process list or shell history.</summary>
    public static string ReadSecretFromStdin(string option)
    {
        var line = Console.In.ReadLine();
        if (string.IsNullOrEmpty(line))
        {
            throw new UsageException($"{option}：未从标准输入读取到内容。");
        }
        return line;
    }

    public static string Required(string? value, string option) =>
        string.IsNullOrWhiteSpace(value) ? throw new UsageException($"缺少必填选项 {option}。") : value.Trim();

    /// <summary>
    /// Parses an optional true/false option. ConsoleAppFramework v5 forbids nullable-bool parameters
    /// (flags can never be false), so optional booleans are exposed as strings.
    /// </summary>
    public static bool? ParseBool(string? value, string option)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        return value.Trim().ToLowerInvariant() switch
        {
            "true" => true,
            "false" => false,
            _ => throw new UsageException($"{option} 取值无效：'{value}'。可选值：true, false。"),
        };
    }
}
