using System.Text.Json.Serialization;

namespace Qoder.Admin.Cli.Doubao;

internal sealed record ConfigurationResult(bool Configured);
internal sealed record SeatsResult(int? TotalMembers, int? BillableMembers, int? AdminMembers, int? PurchasedSeats, int? RemainingSeats);
internal sealed record MemberResult(bool Found, string? Role, string? Status);
internal sealed record CreditsResult(double TotalCredits);
internal sealed record QoderCredentials(string Key, [property: JsonPropertyName("org_id")] string OrgId)
{
    internal static QoderCredentials? Create(string? key, string? orgId) =>
        key is not null && orgId is not null && DoubaoApp.ValidKey(key) && DoubaoApp.ValidOrgId(orgId) ? new(key, orgId) : null;
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(ConfigurationResult))]
[JsonSerializable(typeof(SeatsResult))]
[JsonSerializable(typeof(MemberResult))]
[JsonSerializable(typeof(CreditsResult))]
[JsonSerializable(typeof(DeviceResponse))]
[JsonSerializable(typeof(TokenResponse))]
[JsonSerializable(typeof(ResourceResponse))]
[JsonSerializable(typeof(QoderCredentials))]
[JsonSerializable(typeof(LoginResult))]
[JsonSerializable(typeof(LoginStatus))]
internal sealed partial class DoubaoJsonContext : JsonSerializerContext;
