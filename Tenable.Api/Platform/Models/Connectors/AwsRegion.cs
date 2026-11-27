using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>An AWS region.</summary>
public sealed class AwsRegion
{
	/// <summary>The region name (<c>name</c>), such as <c>us-east-1</c>, or <c>All</c>.</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The region as displayed (<c>friendly_name</c>).</summary>
	[JsonPropertyName("friendly_name")]
	public string? FriendlyName { get; init; }
}
