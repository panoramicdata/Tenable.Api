using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>The Microsoft Azure keys (integrations) of the ASM business (<c>business/azure-keys</c>).</summary>
public interface IAsmAzureKeys
{
	/// <summary>Lists the Azure keys (<c>GET business/azure-keys</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The IDs and names of the keys.</returns>
	[Get("business/azure-keys")]
	Task<IReadOnlyList<CloudKey>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates an Azure key from a client secret (<c>POST business/azure-keys</c>).</summary>
	/// <param name="request">The name, tenant, client and secret.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new key ID.</returns>
	[Post("business/azure-keys")]
	Task<CloudKeyCreated> CreateAsync([Body] AzureKeyCreateRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Creates an Azure key with keyless authentication: the app trusts the identity from <see cref="GetIdentityAsync"/>
	/// (<c>POST business/azure-keys/keyless</c>).
	/// </summary>
	/// <param name="request">The name, tenant and client.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new key ID.</returns>
	[Post("business/azure-keys/keyless")]
	Task<CloudKeyCreated> CreateKeylessAsync([Body] AzureKeylessKeyCreateRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Gets the identity a keyless Azure key authenticates as, to trust in Azure before creating the key
	/// (<c>GET business/azure-keys/identity-id</c>).
	/// </summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The identity.</returns>
	[Get("business/azure-keys/identity-id")]
	Task<AzureIdentity> GetIdentityAsync(CancellationToken cancellationToken);

	/// <summary>Renames an Azure key (<c>POST business/azure-keys/{id}</c>).</summary>
	/// <param name="id">The key ID.</param>
	/// <param name="request">The new name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Whether it succeeded.</returns>
	[Post("business/azure-keys/{id}")]
	Task<SuccessResult> UpdateAsync(int id, [Body] CloudKeyRenameRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes an Azure key (<c>DELETE business/azure-keys/{id}</c>).</summary>
	/// <param name="id">The key ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Whether it succeeded.</returns>
	[Delete("business/azure-keys/{id}")]
	Task<SuccessResult> DeleteAsync(int id, CancellationToken cancellationToken);
}
