using Refit;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>Optional query parameters of the inventory export job lists.</summary>
public sealed class InventoryExportJobOptions
{
	/// <summary>Only jobs with this status: <c>QUEUED</c>, <c>PROCESSING</c>, <c>FINISHED</c> or <c>ERROR</c> (<c>status</c>).</summary>
	[AliasAs("status")]
	public string? Status { get; init; }

	/// <summary>How many jobs to return (<c>limit</c>).</summary>
	[AliasAs("limit")]
	public int? Limit { get; init; }
}
