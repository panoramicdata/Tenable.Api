using Refit;
using Tenable.Api.Platform.Models.ActivityLog;
using Tenable.Api.Platform.Models.Paging;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>The activity log: what every user of the container did (<c>audit-log/v1/events</c>).</summary>
public interface IPlatformActivityLog
{
	/// <summary>Lists activity log events (<c>GET audit-log/v1/events</c>).</summary>
	/// <param name="options">
	/// Filters, paging and sort, or <see langword="null"/> for the first 50 events. Filters take the form
	/// <c>field.operator:value</c>: <c>date.gt</c>, <c>date.gte</c>, <c>date.lt</c> and <c>date.lte</c> with an ISO date or
	/// time, and <c>actor_id.eq</c>, <c>target_id.eq</c> and <c>action.eq</c>. The limit is at most 10,000, and the only
	/// sort field is <c>received</c>.
	/// </param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of events.</returns>
	/// <remarks>
	/// Requires the Administrator [64] user role or the <c>PS.ACCT_MGMT.ACTIVITY_LOGS.READ</c> privilege. Tenable keeps
	/// events for three years. Caution: reading the log is itself audited (Tenable documents an <c>audit.log.view</c>
	/// action), so each call may add an event to the log; it changes nothing else.
	/// </remarks>
	[Get("audit-log/v1/events")]
	Task<ActivityEventPage> ListAsync([Query] PlatformFilteredListOptions? options, CancellationToken cancellationToken);
}
