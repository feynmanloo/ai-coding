using System.Collections.Frozen;

namespace AdminCli.Cli;

internal static partial class CommandManifest
{
#if DOUBAO_FULL_COMMANDS
    public static readonly FrozenSet<string> LocalCommands = new[] { "login", "status", "logout" }.ToFrozenSet(StringComparer.Ordinal);
    // These commands may change local auth state, but never mutate Qoder data.
    public static readonly FrozenSet<string> LocalReadCommands = LocalCommands;
#else
    public static readonly FrozenSet<string> LocalCommands = FrozenSet<string>.Empty;
    public static readonly FrozenSet<string> LocalReadCommands = FrozenSet<string>.Empty;
#endif
}
