using Refit;
using Tenable.Api.Platform.Models.Exclusions;
using Tenable.Api.Platform.Models.Paging;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>Scan exclusions: targets that scans skip, always or on a schedule (<c>exclusions</c>).</summary>
/// <remarks>Requires the Scan Manager [40] user role or the matching <c>VM.VM_SCAN.VM_SCAN_EXCLUSION</c> privilege.</remarks>
public interface IPlatformExclusions
{
	/// <summary>Lists the scan exclusions (<c>GET exclusions</c>).</summary>
	/// <param name="options">
	/// Paging and sort, or <see langword="null"/> for every exclusion without paging details. With any of them set, the
	/// limit defaults to 200 (at most 500); sort by <c>name</c>, <c>type</c> or <c>last_modification_date</c>.
	/// </param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The exclusions.</returns>
	[Get("exclusions")]
	Task<ExclusionList> ListAsync([Query] PlatformListOptions? options, CancellationToken cancellationToken);

	/// <summary>Creates a scan exclusion (<c>POST exclusions</c>).</summary>
	/// <param name="request">The exclusion.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created exclusion.</returns>
	[Post("exclusions")]
	Task<Exclusion> CreateAsync([Body] ExclusionRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a scan exclusion (<c>GET exclusions/{exclusion_id}</c>).</summary>
	/// <param name="exclusionId">The exclusion ID or UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The exclusion.</returns>
	[Get("exclusions/{exclusionId}")]
	Task<Exclusion> GetAsync(string exclusionId, CancellationToken cancellationToken);

	/// <summary>Updates a scan exclusion (<c>PUT exclusions/{exclusion_id}</c>).</summary>
	/// <param name="exclusionId">The exclusion ID or UUID.</param>
	/// <param name="request">The new values.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated exclusion.</returns>
	[Put("exclusions/{exclusionId}")]
	Task<Exclusion> UpdateAsync(string exclusionId, [Body] ExclusionRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a scan exclusion (<c>DELETE exclusions/{exclusion_id}</c>).</summary>
	/// <param name="exclusionId">The exclusion ID or UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the exclusion is deleted.</returns>
	[Delete("exclusions/{exclusionId}")]
	Task DeleteAsync(string exclusionId, CancellationToken cancellationToken);

	/// <summary>Imports scan exclusions from a file (<c>POST exclusions/import</c>, multipart).</summary>
	/// <param name="request">The import file.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The saved exclusions.</returns>
	/// <remarks>
	/// Requires the Standard [32] user role or an exclusion privilege. Imported exclusions go to the default network; move
	/// them with <see cref="UpdateAsync"/>.
	/// </remarks>
	[Post("exclusions/import")]
	Task<IReadOnlyList<Exclusion>> ImportAsync([Body] ExclusionImportRequest request, CancellationToken cancellationToken);
}
