using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>The Google Cloud keys (integrations) of the ASM business (<c>business/gcp-keys</c>).</summary>
public interface IAsmGcpKeys
{
	/// <summary>
	/// Creates a Google Cloud key with Workload Identity Federation, from its credential configuration file
	/// (<c>POST business/gcp-keys/keyless</c>, multipart).
	/// </summary>
	/// <param name="request">The name and the configuration file.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new key ID.</returns>
	[Post("business/gcp-keys/keyless")]
	Task<CloudKeyCreated> CreateKeylessAsync([Body] GcpKeylessKeyCreateRequest request, CancellationToken cancellationToken);
}
