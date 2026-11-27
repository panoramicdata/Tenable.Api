using Refit;
using Tenable.Api.Enclave.Models;

namespace Tenable.Api.Enclave.Interfaces;

/// <summary>
/// Container Security registry scans (<c>public/consec/api/v1/scans</c>). Every operation but the search requires the
/// <c>permConSecScheduleScan</c> permission.
/// </summary>
public interface IEnclaveScans
{
	/// <summary>
	/// Finds registry scans (<c>POST public/consec/api/v1/scans/search</c>, read-only). Requires the <c>permConSecViewApp</c>
	/// permission.
	/// </summary>
	/// <param name="request">The fields, filter, sort and page.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of scans.</returns>
	[Post("public/consec/api/v1/scans/search")]
	Task<SearchPage<RegistryScanSummary>> SearchAsync([Body] SearchRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a registry scan (<c>GET public/consec/api/v1/scans/{id}</c>).</summary>
	/// <param name="id">The scan ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The scan.</returns>
	[Get("public/consec/api/v1/scans/{id}")]
	Task<RegistryScan> GetAsync(string id, CancellationToken cancellationToken);

	/// <summary>Creates a registry scan (<c>POST public/consec/api/v1/scans</c>).</summary>
	/// <param name="request">The scan.</param>
	/// <param name="run"><see langword="true"/> to run the scan at once; <see langword="null"/> to leave it to its schedule.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the scan is created.</returns>
	[Post("public/consec/api/v1/scans")]
	Task CreateAsync([Body] RegistryScanRequest request, [AliasAs("run")] bool? run, CancellationToken cancellationToken);

	/// <summary>Replaces a registry scan (<c>PUT public/consec/api/v1/scans/{id}</c>).</summary>
	/// <param name="id">The scan ID.</param>
	/// <param name="request">The scan.</param>
	/// <param name="run"><see langword="true"/> to run the scan at once; <see langword="null"/> to leave it to its schedule.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the scan is saved.</returns>
	[Put("public/consec/api/v1/scans/{id}")]
	Task UpdateAsync(string id, [Body] RegistryScanRequest request, [AliasAs("run")] bool? run, CancellationToken cancellationToken);

	/// <summary>Deletes a registry scan (<c>DELETE public/consec/api/v1/scans/{id}</c>).</summary>
	/// <param name="id">The scan ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the scan is deleted.</returns>
	[Delete("public/consec/api/v1/scans/{id}")]
	Task DeleteAsync(string id, CancellationToken cancellationToken);

	/// <summary>Runs a registry scan now (<c>PUT public/consec/api/v1/scans/{id}/run</c>).</summary>
	/// <param name="id">The scan ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the scan is started.</returns>
	[Put("public/consec/api/v1/scans/{id}/run")]
	Task RunAsync(string id, CancellationToken cancellationToken);

	/// <summary>Stops a running registry scan (<c>PUT public/consec/api/v1/scans/{id}/stop</c>).</summary>
	/// <param name="id">The scan ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the scan is stopping.</returns>
	[Put("public/consec/api/v1/scans/{id}/stop")]
	Task StopAsync(string id, CancellationToken cancellationToken);
}
