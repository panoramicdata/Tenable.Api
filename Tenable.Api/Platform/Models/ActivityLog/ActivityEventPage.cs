using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.ActivityLog;

/// <summary>One page of activity log events (<c>GET audit-log/v1/events</c>).</summary>
public sealed class ActivityEventPage
{
	/// <summary>The events (<c>events</c>).</summary>
	[JsonPropertyName("events")]
	public IReadOnlyList<ActivityEvent> Events { get; init; } = [];

	/// <summary>The paging details (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ActivityLogPagination? Pagination { get; init; }
}
