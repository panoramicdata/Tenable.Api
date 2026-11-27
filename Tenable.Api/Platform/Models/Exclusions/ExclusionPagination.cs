using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Exclusions;

/// <summary>The paging details of a page of scan exclusions.</summary>
public sealed class ExclusionPagination
{
	/// <summary>How many exclusions exist (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }

	/// <summary>How many exclusions were requested (<c>limit</c>).</summary>
	[JsonPropertyName("limit")]
	public int? Limit { get; init; }

	/// <summary>How many exclusions were skipped (<c>offset</c>).</summary>
	[JsonPropertyName("offset")]
	public int? Offset { get; init; }

	/// <summary>The sort order (<c>sort</c>), such as <c>last_modification_date:desc</c>.</summary>
	[JsonPropertyName("sort")]
	public string? Sort { get; init; }
}
