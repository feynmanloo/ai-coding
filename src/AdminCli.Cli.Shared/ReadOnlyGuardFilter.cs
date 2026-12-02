using ConsoleAppFramework;
using AdminCli.Core.Errors;
using AdminCli.Core.Security;

namespace AdminCli.Cli;

/// <summary>Blocks write commands unless --allow-write was passed (docs/design-principles.md §6).</summary>
/// <remarks>
/// ConsoleAppFramework prints <c>--help</c> inside the command body, i.e. after filters, so help for a write command
/// must pass this filter. That exception is fail-closed: the invocation is marked as API-blocked, and the product
/// context refuses to create an API client (<see cref="CliInvocation.ThrowIfApiBlocked"/>). If the framework does not
/// end up treating the arguments as a help request (e.g. "--help" consumed as an option value), the command still
/// cannot reach the API.
/// </remarks>
internal sealed class ReadOnlyGuardFilter(ConsoleAppFilter next) : ConsoleAppFilter(next)
{
    public override Task InvokeAsync(ConsoleAppContext context, CancellationToken cancellationToken)
    {
        var allowWrite = context.GlobalOptions is ICliGlobalOptions { AllowWrite: true };
        if (!ReadOnlyPolicy.IsAllowed(context.CommandName, allowWrite, CommandManifest.IsReadCommand))
        {
            if (!IsHelpRequest(context.CommandArguments))
            {
                throw new WriteBlockedException(context.CommandName);
            }
            CliInvocation.BlockApi(context.CommandName);
        }
        return Next.InvokeAsync(context, cancellationToken);
    }

    // Mirrors ConsoleAppFramework's TryShowHelpOrVersion: -h/--help anywhere before "--".
    private static bool IsHelpRequest(ReadOnlySpan<string> args)
    {
        foreach (var arg in args)
        {
            if (arg is "-h" or "--help")
            {
                return true;
            }
        }
        return false;
    }
}
