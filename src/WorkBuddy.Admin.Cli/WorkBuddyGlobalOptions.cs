using AdminCli.Cli;

namespace WorkBuddy.Admin.Cli;

internal sealed record WorkBuddyGlobalOptions(bool AllowWrite, string? EnterpriseId, string? BaseUrl) : ICliGlobalOptions;
