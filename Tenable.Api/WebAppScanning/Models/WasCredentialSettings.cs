using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The credentials of an authenticated scan.</summary>
public sealed class WasCredentialSettings
{
	/// <summary>The UUIDs of the credentials (<c>credential_ids</c>).</summary>
	[JsonPropertyName("credential_ids")]
	public IReadOnlyList<string>? CredentialIds { get; init; }
}
