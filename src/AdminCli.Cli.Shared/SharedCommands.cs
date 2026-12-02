using AdminCli.Core.Output;

namespace AdminCli.Cli;

/// <summary>Commands and startup checks common to every admin CLI.</summary>
internal static class SharedCommands
{
    public const string CliSchema = "cli-schema";

    private static ConsoleApp.ConsoleAppBuilder? _app;
    private static CliOutput? _output;

    /// <summary>
    /// Registers <c>cli-schema</c> (machine-readable command/option list, for agents and SKILL generation) and, in
    /// Debug builds, verifies registered commands against <see cref="CommandManifest"/>. Call after all
    /// <c>app.Add</c> registrations.
    /// </summary>
    public static void AddShared(this ConsoleApp.ConsoleAppBuilder app, CliOutput output)
    {
        _app = app;
        _output = output;
        app.Add("cli-schema", PrintCliSchema);
#if DEBUG
        CommandManifestCheck.Verify(app.GetCliSchema().Select(c => c.CommandName));
#endif
    }

    /// <summary>以 JSON 输出全部命令及其选项（名称、说明、类型、默认值等），供 Agent 与 SKILL 生成使用。</summary>
    private static void PrintCliSchema() =>
        _output!.Write(_app!.GetCliSchema(), CliSchemaJsonSerializerContext.Default.CommandHelpDefinitionArray);
}
