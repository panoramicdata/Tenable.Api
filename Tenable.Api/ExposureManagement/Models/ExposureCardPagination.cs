using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The paging of a list of exposure view cards.</summary>
public sealed class ExposureCardPagination
{
	/// <summary>The first record returned (<c>offset</c>).</summary>
	[JsonPropertyName("offset")]
	public int? Offset { get; init; }

	/// <summary>The number of records requested (<c>limit</c>).</summary>
	[JsonPropertyName("limit")]
	public int? Limit { get; init; }

	/// <summary>The total number of matching cards (<c>total_record_count</c>).</summary>
	[JsonPropertyName("total_record_count")]
	public int? TotalRecordCount { get; init; }
}
