using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>The Cloudflare keys (integrations) of the ASM business (<c>business/cloudflare-keys</c>).</summary>
public interface IAsmCloudflareKeys
{
	/// <summary>Lists the Cloudflare keys (<c>GET business/cloudflare-keys</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The IDs and names of the keys.</returns>
	[Get("business/cloudflare-keys")]
	Task<IReadOnlyList<CloudKey>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates a Cloudflare key (<c>POST business/cloudflare-keys</c>).</summary>
	/// <param name="request">The name and the Cloudflare API key.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new key ID.</returns>
	[Post("business/cloudflare-keys")]
	Task<CloudKeyCreated> CreateAsync([Body] CloudflareKeyCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Renames a Cloudflare key (<c>POST business/cloudflare-keys/{id}</c>).</summary>
	/// <param name="id">The key ID.</param>
	/// <param name="request">The new name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Whether it succeeded.</returns>
	[Post("business/cloudflare-keys/{id}")]
	Task<SuccessResult> UpdateAsync(int id, [Body] CloudKeyRenameRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a Cloudflare key (<c>DELETE business/cloudflare-keys/{id}</c>).</summary>
	/// <param name="id">The key ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Whether it succeeded.</returns>
	[Delete("business/cloudflare-keys/{id}")]
	Task<SuccessResult> DeleteAsync(int id, CancellationToken cancellationToken);

	/// <summary>Lists the zones a Cloudflare key can read, and their sources (<c>GET business/cloudflare-keys/{id}/zones</c>).</summary>
	/// <param name="id">The key ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The zones.</returns>
	[Get("business/cloudflare-keys/{id}/zones")]
	Task<CloudflareZoneList> ListZonesAsync(int id, CancellationToken cancellationToken);
}
