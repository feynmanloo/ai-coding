namespace AdminCli.Cli;

/// <summary>Global options every admin CLI must expose. Products extend this with their own record.</summary>
internal interface ICliGlobalOptions
{
    /// <summary>Set by <c>--allow-write</c>; only ever from the command line (no env var / config switch).</summary>
    bool AllowWrite { get; }
}
