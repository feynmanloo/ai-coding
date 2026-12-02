using AdminCli.Cli;

namespace Qoder.Admin.Cli;

internal sealed record QoderGlobalOptions(bool AllowWrite, string? OrgId, string? BaseUrl) : ICliGlobalOptions;
