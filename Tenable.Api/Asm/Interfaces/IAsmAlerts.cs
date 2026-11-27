using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>ASM subscription alerts (<c>alerts</c>).</summary>
public interface IAsmAlerts
{
	/// <summary>Lists subscription alerts, newest first (<c>GET alerts</c>).</summary>
	/// <param name="options">Paging and a day to filter by, or <see langword="null"/> for the defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of alerts.</returns>
	[Get("alerts")]
	Task<IReadOnlyList<Alert>> ListAsync([Query] AlertListOptions? options, CancellationToken cancellationToken);
}
