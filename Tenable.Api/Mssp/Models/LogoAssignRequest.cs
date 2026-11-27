using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The logo to assign and the accounts to assign it to (<c>PUT mssp/accounts/logos</c>).</summary>
public sealed class LogoAssignRequest
{
	/// <summary>The UUID of the logo (<c>logo_uuid</c>).</summary>
	[JsonPropertyName("logo_uuid")]
	public required string LogoUuid { get; init; }

	/// <summary>The UUIDs of the customer accounts (<c>account_uuids</c>).</summary>
	[JsonPropertyName("account_uuids")]
	public required IReadOnlyList<string> AccountUuids { get; init; }
}
