using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>How a value of an asset tag filter is entered.</summary>
public sealed class AssetTagFilterControl
{
	/// <summary>The input type (<c>type</c>), such as <c>entry</c> or <c>dropdown</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The pattern a value must match (<c>regex</c>).</summary>
	[JsonPropertyName("regex")]
	public string? Regex { get; init; }

	/// <summary>An example of a value (<c>readable_regex</c>).</summary>
	[JsonPropertyName("readable_regex")]
	public string? ReadableRegex { get; init; }

	/// <summary>
	/// The values to choose from (<c>list</c>): strings, or objects with a <c>name</c> and a <c>value</c> or <c>id</c>.
	/// </summary>
	[JsonPropertyName("list")]
	public IReadOnlyList<JsonElement> List { get; init; } = [];
}
