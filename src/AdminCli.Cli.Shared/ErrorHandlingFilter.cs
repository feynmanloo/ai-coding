using ConsoleAppFramework;
using AdminCli.Core.Errors;
using AdminCli.Core.Output;

namespace AdminCli.Cli;

/// <summary>
/// Outermost filter: captures the invocation (<see cref="CliInvocation"/>) and converts every exception into a
/// semantic exit code and a structured stderr error.
/// Products map their SDK exceptions via <see cref="ProductExceptionMapper.TryMap"/>.
/// </summary>
internal sealed class ErrorHandlingFilter(ConsoleAppFilter next) : ConsoleAppFilter(next)
{
    public override async Task InvokeAsync(ConsoleAppContext context, CancellationToken cancellationToken)
    {
        CliInvocation.Context = context;
        try
        {
            await Next.InvokeAsync(context, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw; // Ctrl+C: let ConsoleAppFramework handle it.
        }
        catch (Exception ex)
        {
            var error = ex is ArgumentParseFailedException
                ? new UsageException(ex.Message, ex)
                : ProductExceptionMapper.TryMap(ex) ?? ExceptionMapper.Map(ex);
            CliOutput.Console.WriteError(error.ToError(context.CommandName));
            Environment.ExitCode = error.ExitCode;
        }
    }
}

/// <summary>Each CLI implements <see cref="TryMap"/> for its generated SDK's exception types.</summary>
internal static partial class ProductExceptionMapper
{
    public static partial CliException? TryMap(Exception exception);
}
