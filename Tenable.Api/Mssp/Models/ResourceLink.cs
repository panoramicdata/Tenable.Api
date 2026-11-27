using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>A named link to a resource, shown to a customer account.</summary>
public sealed class ResourceLink
{
	/// <summary>The name of the resource (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The URL of the resource (<c>url</c>).</summary>
	[JsonPropertyName("url")]
	public string? Url { get; init; }
}
