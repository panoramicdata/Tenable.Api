using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The child container to generate API keys for (<c>POST mssp/accounts/mssp-child-keys</c>).</summary>
public sealed class ChildKeysRequest
{
	/// <summary>The UUID of the child container (<c>child_container_uuid</c>).</summary>
	[JsonPropertyName("child_container_uuid")]
	public required string ChildContainerUuid { get; init; }

	/// <summary>How long the keys stay valid, in seconds (<c>keys_validity_duration_seconds</c>).</summary>
	[JsonPropertyName("keys_validity_duration_seconds")]
	public int? ValidityDurationSeconds { get; init; }
}
