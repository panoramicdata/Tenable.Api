using Refit;
using Tenable.Api.Platform.Models.Networks;
using Tenable.Api.Platform.Models.Scanners;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>
/// Networks, which keep the assets of separate environments apart (<c>networks</c>). Reads require the Basic [16] role or a
/// <c>VM.VM_SENSOR.NETWORK.READ</c> privilege; changes the Scan Manager [40] role or the matching privilege.
/// </summary>
public interface IPlatformNetworks
{
	/// <summary>Lists networks (<c>GET networks</c>).</summary>
	/// <param name="options">Filter, sort and paging, or <see langword="null"/> for the defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of networks.</returns>
	[Get("networks")]
	Task<NetworkList> ListAsync([Query] NetworkListOptions? options, CancellationToken cancellationToken);

	/// <summary>Creates a network (<c>POST networks</c>).</summary>
	/// <param name="request">The network.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created network.</returns>
	[Post("networks")]
	Task<Network> CreateAsync([Body] NetworkRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a network (<c>GET networks/{network_id}</c>).</summary>
	/// <param name="networkId">The network UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The network.</returns>
	[Get("networks/{networkId}")]
	Task<Network> GetAsync(string networkId, CancellationToken cancellationToken);

	/// <summary>Changes a network (<c>PUT networks/{network_id}</c>). The default network cannot be changed.</summary>
	/// <param name="networkId">The network UUID.</param>
	/// <param name="request">The new values.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The network as saved.</returns>
	[Put("networks/{networkId}")]
	Task<Network> UpdateAsync(string networkId, [Body] NetworkRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Deletes a network, moving its scanners to the default network (<c>DELETE networks/{network_id}</c>). Its assets stay.
	/// </summary>
	/// <param name="networkId">The network UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the network is deleted.</returns>
	[Delete("networks/{networkId}")]
	Task DeleteAsync(string networkId, CancellationToken cancellationToken);

	/// <summary>
	/// Lists the scanners and scanner groups that can be moved to a network (<c>GET networks/{network_id}/assignable-scanners</c>).
	/// </summary>
	/// <param name="networkId">The network UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The scanners.</returns>
	[Get("networks/{networkId}/assignable-scanners")]
	Task<ScannerList> ListAssignableScannersAsync(string networkId, CancellationToken cancellationToken);

	/// <summary>
	/// Counts a network's assets not seen in a number of days (<c>GET networks/{network_id}/counts/assets-not-seen-in/{num_days}</c>).
	/// </summary>
	/// <param name="networkId">The network UUID.</param>
	/// <param name="numDays">The number of days, 1 to 365.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The counts.</returns>
	[Get("networks/{networkId}/counts/assets-not-seen-in/{numDays}")]
	Task<NetworkAssetCount> CountAssetsNotSeenAsync(string networkId, int numDays, CancellationToken cancellationToken);

	/// <summary>Lists a network's scanners and scanner groups (<c>GET networks/{network_id}/scanners</c>).</summary>
	/// <param name="networkId">The network UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The scanners.</returns>
	[Get("networks/{networkId}/scanners")]
	Task<ScannerList> ListScannersAsync(string networkId, CancellationToken cancellationToken);

	/// <summary>Moves scanners and scanner groups to a network (<c>POST networks/{network_id}/scanners</c>).</summary>
	/// <param name="networkId">The network UUID.</param>
	/// <param name="request">The scanners.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the scanners are moved.</returns>
	[Post("networks/{networkId}/scanners")]
	Task AssignScannersAsync(string networkId, [Body] NetworkScannersRequest request, CancellationToken cancellationToken);

	/// <summary>Moves one scanner or scanner group to a network (<c>POST networks/{network_id}/scanners/{scanner_uuid}</c>).</summary>
	/// <param name="networkId">The network UUID.</param>
	/// <param name="scannerUuid">The scanner's UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the scanner is moved.</returns>
	[Post("networks/{networkId}/scanners/{scannerUuid}")]
	Task AssignScannerAsync(string networkId, string scannerUuid, CancellationToken cancellationToken);
}
