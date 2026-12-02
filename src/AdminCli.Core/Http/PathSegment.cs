using AdminCli.Core.Errors;

namespace AdminCli.Core.Http;

/// <summary>
/// Escapes values interpolated into URL paths. AutoSDK-generated clients interpolate path parameters verbatim, so an
/// ID like <c>a/b</c> or <c>..</c> would address a different endpoint. scripts/generate-sdk.sh rewrites every generated
/// path template to call this.
/// </summary>
public static class PathSegment
{
    public static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value) || value is "." or "..")
        {
            throw new UsageException($"路径参数取值无效：'{value}'。");
        }
        return Uri.EscapeDataString(value);
    }
}
