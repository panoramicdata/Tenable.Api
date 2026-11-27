using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A tool attackers use to exploit what a checker detects.</summary>
public sealed class AttackerKnownTool
{
	/// <summary>The name of the tool (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The URL of the tool (<c>url</c>).</summary>
	[JsonPropertyName("url")]
	public string? Url { get; init; }

	/// <summary>The author of the tool (<c>author</c>).</summary>
	[JsonPropertyName("author")]
	public string? Author { get; init; }
}
