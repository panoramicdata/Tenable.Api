using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.RecastRules;

/// <summary>The paging state of a recast rule search.</summary>
public sealed class RecastRulePagination
{
	/// <summary>How many rules match (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }

	/// <summary>The page size (<c>limit</c>).</summary>
	[JsonPropertyName("limit")]
	public int? Limit { get; init; }

	/// <summary>The cursor of the next page (<c>next</c>); <see langword="null"/> on the last page.</summary>
	[JsonPropertyName("next")]
	public string? Next { get; init; }
}
