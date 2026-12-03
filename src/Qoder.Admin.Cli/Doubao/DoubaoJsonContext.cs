using System.Text.Json.Serialization;

namespace Qoder.Admin.Cli.Doubao;

internal sealed record ConfigurationResult(bool Configured);
internal sealed record SeatsResult(int? TotalMembers, int? BillableMembers, int? AdminMembers, int? PurchasedSeats, int? RemainingSeats);
internal sealed record MemberResult(bool Found, string? Role, string? Status);
internal sealed record CreditsResult(double TotalCredits);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(ConfigurationResult))]
[JsonSerializable(typeof(SeatsResult))]
[JsonSerializable(typeof(MemberResult))]
[JsonSerializable(typeof(CreditsResult))]
internal sealed partial class DoubaoJsonContext : JsonSerializerContext;
