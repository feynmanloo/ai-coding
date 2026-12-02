namespace AdminCli.Core.Errors;

/// <summary>Structured error written to stderr as <c>{"error": {...}}</c>.</summary>
public sealed record CliError(
    int ExitCode,
    string Message,
    int? HttpStatus = null,
    string? Code = null,
    string? RequestId = null,
    string? Command = null,
    IReadOnlyList<string>? Details = null);

public sealed record CliErrorEnvelope(CliError Error);
