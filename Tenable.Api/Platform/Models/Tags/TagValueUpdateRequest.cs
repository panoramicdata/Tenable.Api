using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>Changes to a tag value (<c>PUT tags/values/{tag_value_uuid}</c>).</summary>
public sealed class TagValueUpdateRequest : TagValueRequestBase
{
	/// <summary>The new value (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	[JsonPropertyOrder(-1)]
	public string? Value { get; init; }

	/// <summary>The version being changed (<c>version</c>), from <see cref="TagAccessControl.Version"/>.</summary>
	[JsonPropertyName("version")]
	[JsonPropertyOrder(1)]
	public int? Version { get; init; }
}
