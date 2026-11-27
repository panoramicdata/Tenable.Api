using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>Tags to add to, or remove from, assets (<c>POST tags/assets/assignments</c>).</summary>
public sealed class AssetTagAssignmentRequest
{
	/// <summary>Whether to add or remove (<c>action</c>).</summary>
	[JsonPropertyName("action")]
	public required AssetTagAction Action { get; init; }

	/// <summary>The assets' UUIDs (<c>assets</c>).</summary>
	[JsonPropertyName("assets")]
	public required IReadOnlyList<Guid> Assets { get; init; }

	/// <summary>The tag values' UUIDs (<c>tags</c>).</summary>
	[JsonPropertyName("tags")]
	public required IReadOnlyList<Guid> Tags { get; init; }
}
