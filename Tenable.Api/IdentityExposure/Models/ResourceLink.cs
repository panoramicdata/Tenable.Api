using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A link to documentation about a checker, attack type or recommendation.</summary>
public sealed class ResourceLink
{
	/// <summary>The name of the resource (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The URL of the resource (<c>url</c>).</summary>
	[JsonPropertyName("url")]
	public string? Url { get; init; }

	/// <summary>The type of resource, for example <c>hyperlink</c> (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }
}
