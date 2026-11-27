using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Exclusions;

/// <summary>A scan exclusion to create (<c>POST exclusions</c>) or its new values (<c>PUT exclusions/{exclusion_id}</c>).</summary>
public sealed class ExclusionRequest
{
	/// <summary>The exclusion name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The exclusion description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>
	/// The targets to exclude, comma-separated (<c>members</c>): IPv4 addresses (<c>192.0.2.1</c>), ranges
	/// (<c>192.0.2.1-192.0.2.255</c>), CIDR blocks (<c>192.0.2.0/24</c>) and host names.
	/// </summary>
	[JsonPropertyName("members")]
	public required string Members { get; init; }

	/// <summary>When the exclusion applies (<c>schedule</c>); <see langword="null"/> for Tenable's default.</summary>
	[JsonPropertyName("schedule")]
	public ExclusionSchedule? Schedule { get; init; }

	/// <summary>The network the exclusion applies to (<c>network_id</c>); <see langword="null"/> for the default network.</summary>
	[JsonPropertyName("network_id")]
	public string? NetworkId { get; init; }
}
