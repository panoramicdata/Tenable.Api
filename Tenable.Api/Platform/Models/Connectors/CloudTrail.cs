using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>An AWS CloudTrail a connector reads events from.</summary>
public sealed class CloudTrail
{
	/// <summary>The trail ARN (<c>arn</c>).</summary>
	[JsonPropertyName("arn")]
	public string? Arn { get; init; }

	/// <summary>The trail name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The trail's region (<c>region</c>).</summary>
	[JsonPropertyName("region")]
	public AwsRegion? Region { get; init; }

	/// <summary>Whether Tenable can read the trail (<c>availability</c>): <c>success</c> or <c>error</c>.</summary>
	[JsonPropertyName("availability")]
	public string? Availability { get; init; }
}
