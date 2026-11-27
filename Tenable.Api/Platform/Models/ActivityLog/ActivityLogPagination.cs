using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.ActivityLog;

/// <summary>The paging details of a page of activity log events.</summary>
public sealed class ActivityLogPagination
{
	/// <summary>How many events were skipped (<c>offset</c>).</summary>
	[JsonPropertyName("offset")]
	public int? Offset { get; init; }

	/// <summary>How many events were requested (<c>limit</c>).</summary>
	[JsonPropertyName("limit")]
	public int? Limit { get; init; }

	/// <summary>How many events this page holds (<c>count</c>).</summary>
	[JsonPropertyName("count")]
	public int? Count { get; init; }

	/// <summary>How many events match in all (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }
}
