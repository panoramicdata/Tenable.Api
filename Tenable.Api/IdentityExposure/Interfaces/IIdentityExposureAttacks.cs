using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The attacks detected for a security profile (<c>api/profiles/{profileId}/attacks</c>).</summary>
/// <remarks>Requires the <c>ioa</c> or <c>ioaPreview</c> license and <c>read:profile</c>, <c>read:directory</c> and <c>read:attack-type</c>.</remarks>
public interface IIdentityExposureAttacks
{
	/// <summary>Lists the attacks on a resource (<c>GET api/profiles/{profileId}/attacks</c>).</summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="resourceType">The kind of resource (<c>resourceType</c>).</param>
	/// <param name="resourceValue">The infrastructure or directory ID, host name or IP address (<c>resourceValue</c>).</param>
	/// <param name="options">Attack type, date, closed and text filters, limit and order; <see langword="null"/> for none.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The attacks.</returns>
	[Get("api/profiles/{profileId}/attacks")]
	Task<IReadOnlyList<Attack>> ListAsync(
		int profileId,
		[AliasAs("resourceType")] AttackResourceType resourceType,
		[AliasAs("resourceValue")] string resourceValue,
		[Query] AttackListOptions? options,
		CancellationToken cancellationToken);

	/// <summary>Exports the attacks on a resource as CSV (<c>GET api/profiles/{profileId}/attacks/export</c>).</summary>
	/// <param name="profileId">The security profile ID.</param>
	/// <param name="resourceType">The kind of resource (<c>resourceType</c>).</param>
	/// <param name="resourceValue">The infrastructure or directory ID, host name or IP address (<c>resourceValue</c>).</param>
	/// <param name="options">The same filters as <see cref="ListAsync"/>; <see langword="null"/> for none.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The semicolon-separated CSV file; dispose it when read.</returns>
	[Get("api/profiles/{profileId}/attacks/export")]
	Task<HttpContent> ExportAsync(
		int profileId,
		[AliasAs("resourceType")] AttackResourceType resourceType,
		[AliasAs("resourceValue")] string resourceValue,
		[Query] AttackListOptions? options,
		CancellationToken cancellationToken);
}
