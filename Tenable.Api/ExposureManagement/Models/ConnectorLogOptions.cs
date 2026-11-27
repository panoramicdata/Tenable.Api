using Refit;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>Optional query parameters of <c>GET api/v1/t1/connectors/logs</c>.</summary>
public sealed class ConnectorLogOptions
{
	/// <summary>Only the logs of this connector (<c>connector_id</c>).</summary>
	[AliasAs("connector_id")]
	public int? ConnectorId { get; init; }

	/// <summary>Only syncs with this outcome (<c>status</c>).</summary>
	[AliasAs("status")]
	public ConnectorSyncStatus? Status { get; init; }

	/// <summary>Only syncs that started on or after this day (<c>start_date</c>).</summary>
	[AliasAs("start_date")]
	public DateOnly? StartDate { get; init; }

	/// <summary>Only syncs that started before this day (<c>end_date</c>).</summary>
	[AliasAs("end_date")]
	public DateOnly? EndDate { get; init; }
}
