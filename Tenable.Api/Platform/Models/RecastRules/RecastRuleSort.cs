using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.RecastRules;

/// <summary>A sort key of a recast rule search.</summary>
public sealed class RecastRuleSort
{
	/// <summary>The field (<c>property</c>), such as <c>severity</c>.</summary>
	[JsonPropertyName("property")]
	public string? Property { get; init; }

	/// <summary>The direction (<c>order</c>): <c>asc</c> or <c>desc</c>.</summary>
	[JsonPropertyName("order")]
	public string? Order { get; init; }
}
