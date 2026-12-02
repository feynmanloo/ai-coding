namespace AdminCli.Core;

/// <summary>Process exit codes shared by all admin CLIs (see docs/design-principles.md §7). Never exceed 125.</summary>
public static class ExitCodes
{
    public const int Success = 0;
    public const int InternalError = 1;
    public const int Usage = 2;
    public const int Network = 3;
    public const int Auth = 4;
    public const int WriteBlocked = 5;
    public const int ApiError = 6;
    public const int PartialSuccess = 7;
}
