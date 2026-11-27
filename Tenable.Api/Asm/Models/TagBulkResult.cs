using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The outcome of adding tags to, or removing them from, assets.</summary>
public sealed class TagBulkResult
{
	/// <summary>How many tag assignments were added (<c>added</c>), when adding.</summary>
	[JsonPropertyName("added")]
	public int? Added { get; init; }

	/// <summary>How many tag assignments were removed (<c>removed</c>), when removing.</summary>
	[JsonPropertyName("removed")]
	public int? Removed { get; init; }

	/// <summary>The asset IDs that were not found (<c>notFound</c>).</summary>
	[JsonPropertyName("notFound")]
	public IReadOnlyList<string> NotFound { get; init; } = [];
}
