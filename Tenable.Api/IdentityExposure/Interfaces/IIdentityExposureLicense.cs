using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The installed license (<c>api/license</c>).</summary>
public interface IIdentityExposureLicense
{
	/// <summary>Gets the installed license (<c>GET api/license</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The license.</returns>
	/// <remarks>Requires <c>read:license</c>.</remarks>
	[Get("api/license")]
	Task<License> GetAsync(CancellationToken cancellationToken);

	/// <summary>Installs a license, replacing the current one (<c>POST api/license</c>).</summary>
	/// <param name="request">The license text.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The installed license.</returns>
	/// <remarks>Requires <c>edit:license</c>.</remarks>
	[Post("api/license")]
	Task<License> UploadAsync([Body] LicenseUploadRequest request, CancellationToken cancellationToken);

	/// <summary>Gets the product the license is associated with (<c>GET api/license/product-association</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The product association.</returns>
	[Get("api/license/product-association")]
	Task<LicenseProductAssociation> GetProductAssociationAsync(CancellationToken cancellationToken);
}
