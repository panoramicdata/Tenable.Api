using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The paging of an Exposure Management search (<c>pagination</c>).</summary>
public sealed class ExposurePagination
{
	/// <summary>The total number of matching records (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }

	/// <summary>The first record returned (<c>offset</c>).</summary>
	[JsonPropertyName("offset")]
	public int? Offset { get; init; }

	/// <summary>The number of records requested (<c>limit</c>).</summary>
	[JsonPropertyName("limit")]
	public int? Limit { get; init; }

	/// <summary>How the results are sorted (<c>sort</c>).</summary>
	[JsonPropertyName("sort")]
	public ExposureSort? Sort { get; init; }
}
