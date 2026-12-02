using System.Collections.Frozen;

namespace AdminCli.Cli;

/// <summary>
/// Read allow-list. <c>SpecReadCommands</c> is generated from the spec (Manifest/CommandManifest.g.cs);
/// <c>LocalReadCommands</c> lists a product's hand-written read-only commands that have no spec operation;
/// <see cref="SharedReadCommands"/> lists commands every CLI registers via <see cref="SharedCommands"/>.
/// </summary>
internal static partial class CommandManifest
{
    /// <summary>Commands from the shared layer (all read-only).</summary>
    public static readonly FrozenSet<string> SharedReadCommands = FrozenSet.Create(StringComparer.Ordinal, SharedCommands.CliSchema);

    public static bool IsReadCommand(string commandName) =>
        SpecReadCommands.Contains(commandName) || LocalReadCommands.Contains(commandName) || SharedReadCommands.Contains(commandName);

    /// <summary>All commands that must be registered: spec, local and shared commands.</summary>
    public static IEnumerable<string> AllCommands => SpecCommands.Keys.Concat(LocalCommands).Concat(SharedReadCommands);
}
