namespace AdminCli.Core.Security;

/// <summary>
/// Default read-only policy (docs/design-principles.md §6): a command may run without --allow-write only if it is
/// on the read allow-list. Unknown or unannotated commands are treated as writes (fail-closed).
/// </summary>
public static class ReadOnlyPolicy
{
    public static bool IsAllowed(string commandName, bool allowWrite, Func<string, bool> isReadCommand) =>
        allowWrite || isReadCommand(commandName);
}
