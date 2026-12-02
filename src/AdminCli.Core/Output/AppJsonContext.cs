using System.Text.Json.Serialization;
using AdminCli.Core.Errors;

namespace AdminCli.Core.Output;

/// <summary>Source-generated JSON metadata for CLI-owned types (API models use the SDK's own context).</summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(CliErrorEnvelope))]
[JsonSerializable(typeof(string[]))]
public sealed partial class AppJsonContext : JsonSerializerContext;
