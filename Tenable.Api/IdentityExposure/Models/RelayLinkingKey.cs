using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The key that links a Secure Relay to the instance.</summary>
public sealed class RelayLinkingKey
{
	/// <summary>The current linking key for setting up a relay (<c>linkingKey</c>).</summary>
	[JsonPropertyName("linkingKey")]
	public string? LinkingKey { get; init; }
}
