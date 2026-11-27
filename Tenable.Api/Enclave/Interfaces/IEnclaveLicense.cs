using Refit;
using Tenable.Api.Enclave.Models;

namespace Tenable.Api.Enclave.Interfaces;

/// <summary>The Enclave Security platform licence (<c>public/platform/ls/api/v1/license</c>).</summary>
public interface IEnclaveLicense
{
	/// <summary>Gets the licence (<c>GET public/platform/ls/api/v1/license</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The licence and its products.</returns>
	[Get("public/platform/ls/api/v1/license")]
	Task<EnclaveLicense> GetAsync(CancellationToken cancellationToken);

	/// <summary>Gets how much of each licensed product is in use (<c>GET public/platform/ls/api/v1/license/utilization</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The usage of each product.</returns>
	[Get("public/platform/ls/api/v1/license/utilization")]
	Task<LicenseUtilization> GetUtilizationAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Installs a licence key file, replacing the current licence (<c>PUT public/platform/ls/api/v1/license</c>).
	/// </summary>
	/// <param name="request">The licence key file.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Tenable's confirmation.</returns>
	[Put("public/platform/ls/api/v1/license")]
	Task<MessageResult> UploadAsync([Body] LicenseUploadRequest request, CancellationToken cancellationToken);
}
