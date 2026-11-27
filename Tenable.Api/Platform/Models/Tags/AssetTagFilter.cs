using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>An asset property a dynamic tag value's filter can use.</summary>
public sealed class AssetTagFilter
{
	/// <summary>The property (<c>name</c>), such as <c>fqdn</c>.</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The property as displayed (<c>readable_name</c>), such as <c>DNS</c>.</summary>
	[JsonPropertyName("readable_name")]
	public string? ReadableName { get; init; }

	/// <summary>How a value is entered (<c>control</c>).</summary>
	[JsonPropertyName("control")]
	public AssetTagFilterControl? Control { get; init; }

	/// <summary>The operators allowed (<c>operators</c>), such as <c>eq</c> or <c>match</c>.</summary>
	[JsonPropertyName("operators")]
	public IReadOnlyList<string> Operators { get; init; } = [];
}
