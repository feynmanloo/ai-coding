namespace AdminCli.Core.Errors;

/// <summary>An error with a well-defined exit code, rendered as structured JSON on stderr.</summary>
public class CliException(int exitCode, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public int ExitCode { get; } = exitCode;

    /// <summary>HTTP status of the failed API call, if any.</summary>
    public int? HttpStatus { get; init; }

    /// <summary>Vendor error code (string for Qoder, number for TRAE/WorkBuddy rendered as string).</summary>
    public string? Code { get; init; }

    /// <summary>Vendor request id, to be quoted when contacting support.</summary>
    public string? RequestId { get; init; }

    public IReadOnlyList<string>? Details { get; init; }

    public CliError ToError(string? command) =>
        new(ExitCode, Message, HttpStatus, Code, RequestId, command, Details);
}

/// <summary>Invalid usage: missing configuration, bad option values, malformed --body.</summary>
public sealed class UsageException(string message, Exception? innerException = null)
    : CliException(ExitCodes.Usage, message, innerException);

/// <summary>A write command was invoked without --allow-write.</summary>
public sealed class WriteBlockedException(string command)
    : CliException(
        ExitCodes.WriteBlocked,
        $"命令 '{command}' 是写操作，默认被禁止；如确需执行，请显式传入 --allow-write。");

/// <summary>The API rejected the request (authentication/authorization or business error).</summary>
public sealed class ApiErrorException(int exitCode, string message, Exception? innerException = null)
    : CliException(exitCode, message, innerException)
{
    /// <summary>401/403 map to <see cref="ExitCodes.Auth"/>; everything else to <see cref="ExitCodes.ApiError"/>.</summary>
    public static int ExitCodeForStatus(int httpStatus) =>
        httpStatus is 401 or 403 ? ExitCodes.Auth : ExitCodes.ApiError;
}
