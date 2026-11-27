using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Exclusions;

/// <summary>A scan exclusion: targets that scans skip, always or on a schedule.</summary>
public sealed class Exclusion : ExclusionBase
{
	/// <summary>The excluded targets, comma-separated (<c>members</c>): IPv4 addresses, ranges, CIDR blocks and host names.</summary>
	[JsonPropertyName("members")]
	public string? Members { get; init; }

	/// <summary>The network the exclusion applies to (<c>network_id</c>); all zeros for the default network.</summary>
	[JsonPropertyName("network_id")]
	public string? NetworkId { get; init; }
}
