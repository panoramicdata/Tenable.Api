using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The sources of one type in a <see cref="SourceTree"/>.</summary>
public sealed class SourceTreeGroup
{
	/// <summary>The source type (<c>type</c>), such as a registry type.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>How many results come from sources of this type (<c>total_count</c>).</summary>
	[JsonPropertyName("total_count")]
	public long? TotalCount { get; init; }

	/// <summary>The sources (<c>items</c>).</summary>
	[JsonPropertyName("items")]
	public IReadOnlyList<SourceTreeItem> Items { get; init; } = [];
}
