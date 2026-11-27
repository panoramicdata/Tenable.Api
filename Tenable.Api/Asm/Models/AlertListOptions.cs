using Refit;

namespace Tenable.Api.Asm.Models;

/// <summary>Optional query parameters of <c>GET alerts</c>.</summary>
public sealed class AlertListOptions
{
	/// <summary>How many alerts to skip (<c>offset</c>).</summary>
	[AliasAs("offset")]
	public int? Offset { get; init; }

	/// <summary>How many alerts to return (<c>limit</c>); Tenable's default is 25.</summary>
	[AliasAs("limit")]
	public int? Limit { get; init; }

	/// <summary>Only alerts of this day (<c>date</c>), sent as <c>yyyy-MM-dd</c>.</summary>
	[AliasAs("date")]
	public DateOnly? Date { get; init; }
}
