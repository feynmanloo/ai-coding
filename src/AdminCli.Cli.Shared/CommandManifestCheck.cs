namespace AdminCli.Cli;

/// <summary>
/// Verifies that the commands registered with ConsoleAppFramework equal <see cref="CommandManifest.AllCommands"/>
/// (spec x-cli-command values plus local commands), in both directions. A mismatch means a spec operation has no
/// command, or a command exists that the read-only allow-list does not know about.
/// </summary>
internal static class CommandManifestCheck
{
    public static IReadOnlyList<string> FindMismatches(IEnumerable<string> registeredCommands)
    {
        var registered = registeredCommands.ToHashSet(StringComparer.Ordinal);
        var expected = CommandManifest.AllCommands.ToHashSet(StringComparer.Ordinal);
        return
        [
            .. expected.Except(registered).Order(StringComparer.Ordinal).Select(c => $"missing: {c}"),
            .. registered.Except(expected).Order(StringComparer.Ordinal).Select(c => $"unexpected: {c}"),
        ];
    }

    public static void Verify(IEnumerable<string> registeredCommands)
    {
        var mismatches = FindMismatches(registeredCommands);
        if (mismatches.Count > 0)
        {
            throw new InvalidOperationException(
                "Registered commands do not match CommandManifest:" + Environment.NewLine + string.Join(Environment.NewLine, mismatches));
        }
    }
}
