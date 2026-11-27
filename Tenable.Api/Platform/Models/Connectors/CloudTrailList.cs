using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>The CloudTrails of an AWS account.</summary>
public sealed class CloudTrailList
{
	/// <summary>The trails (<c>trails</c>).</summary>
	[JsonPropertyName("trails")]
	public IReadOnlyList<CloudTrail> Trails { get; init; } = [];
}
