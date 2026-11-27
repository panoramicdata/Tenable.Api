using Refit;
using Tenable.Api.Mssp.Models;

namespace Tenable.Api.Mssp.Interfaces;

/// <summary>Logos in the MSSP Portal, and assigning them to customer accounts (<c>mssp/logos/...</c>, <c>mssp/accounts/logos</c>).</summary>
public interface IMsspLogos
{
	/// <summary>Lists the uploaded logos (<c>GET mssp/logos</c>). Needs the Basic [16] role.</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The logos.</returns>
	[Get("mssp/logos")]
	Task<LogoList> ListAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Uploads a logo (<c>POST mssp/logos</c>, multipart). Needs the Administrator [64] role. Assign it to accounts with
	/// <see cref="AssignAsync"/>.
	/// </summary>
	/// <param name="request">The PNG file and its name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The UUID of the new logo.</returns>
	[Post("mssp/logos")]
	Task<LogoReference> CreateAsync([Body] LogoUploadRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a logo's details (<c>GET mssp/logos/{logo_uuid}</c>). Needs the Administrator [64] role.</summary>
	/// <param name="logoUuid">The logo UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The logo.</returns>
	[Get("mssp/logos/{logoUuid}")]
	Task<Logo> GetAsync(Guid logoUuid, CancellationToken cancellationToken);

	/// <summary>Replaces a logo's file and name (<c>PATCH mssp/logos/{logo_uuid}</c>, multipart). Needs the Administrator [64] role.</summary>
	/// <param name="logoUuid">The logo UUID.</param>
	/// <param name="request">The new PNG file and name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The UUID of the logo.</returns>
	[Patch("mssp/logos/{logoUuid}")]
	Task<LogoReference> UpdateAsync(Guid logoUuid, [Body] LogoUploadRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a logo (<c>DELETE mssp/logos/{logo_uuid}</c>). Needs the Administrator [64] role.</summary>
	/// <param name="logoUuid">The logo UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has deleted the logo.</returns>
	[Delete("mssp/logos/{logoUuid}")]
	Task DeleteAsync(Guid logoUuid, CancellationToken cancellationToken);

	/// <summary>Assigns a logo to customer accounts (<c>PUT mssp/accounts/logos</c>). Needs the Basic [16] role.</summary>
	/// <param name="request">The logo and the accounts.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has assigned the logo.</returns>
	[Put("mssp/accounts/logos")]
	Task AssignAsync([Body] LogoAssignRequest request, CancellationToken cancellationToken);

	/// <summary>Downloads a logo as a PNG file (<c>GET mssp/logos/{logo_uuid}/logo.png</c>). Needs the Administrator [64] role.</summary>
	/// <param name="logoUuid">The logo UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The PNG content; the caller reads and disposes it.</returns>
	[Get("mssp/logos/{logoUuid}/logo.png")]
	Task<HttpContent> DownloadPngAsync(Guid logoUuid, CancellationToken cancellationToken);

	/// <summary>
	/// Downloads a logo as a Base64 data URI, <c>data:image/png;base64,...</c>, usable directly as an image source
	/// (<c>GET mssp/logos/{logo_uuid}/logo.base64</c>). Needs the Administrator [64] role.
	/// </summary>
	/// <param name="logoUuid">The logo UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The data URI.</returns>
	[Get("mssp/logos/{logoUuid}/logo.base64")]
	Task<string> DownloadBase64Async(Guid logoUuid, CancellationToken cancellationToken);
}
