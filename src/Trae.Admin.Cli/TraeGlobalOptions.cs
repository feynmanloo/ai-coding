using AdminCli.Cli;

namespace Trae.Admin.Cli;

internal sealed record TraeGlobalOptions(bool AllowWrite, string? BaseUrl) : ICliGlobalOptions;
