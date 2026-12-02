using System.Collections.Frozen;

namespace AdminCli.Cli;

internal static partial class CommandManifest
{
    /// <summary>Hand-written commands with no spec operation (none yet).</summary>
    public static readonly FrozenSet<string> LocalCommands = FrozenSet<string>.Empty;

    /// <summary>Local commands that are read-only.</summary>
    public static readonly FrozenSet<string> LocalReadCommands = FrozenSet<string>.Empty;
}
