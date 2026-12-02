using AdminCli.Core.Errors;

namespace AdminCli.Cli;

/// <summary>
/// The current command invocation, captured by <see cref="ErrorHandlingFilter"/> (the outermost filter).
/// Lets services read global options lazily, inside command execution, without a DI container.
/// </summary>
internal static class CliInvocation
{
    private static string? _apiBlockedCommand;

    public static ConsoleAppContext? Context { get; set; }

    public static T GlobalOptions<T>() where T : class =>
        Context?.GlobalOptions as T
        ?? throw new InvalidOperationException($"Global options of type {typeof(T).Name} are not available outside a command invocation.");

    /// <summary>Set by <see cref="ReadOnlyGuardFilter"/> when a write command passes only to show its help.</summary>
    public static void BlockApi(string commandName) => _apiBlockedCommand = commandName;

    /// <summary>Product contexts call this before creating any API client.</summary>
    public static void ThrowIfApiBlocked()
    {
        if (_apiBlockedCommand is { } command)
        {
            throw new WriteBlockedException(command);
        }
    }
}
