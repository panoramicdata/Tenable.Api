using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>The AWS keys (integrations) of the ASM business (<c>business/aws-keys</c>).</summary>
public interface IAsmAwsKeys
{
	/// <summary>Lists the AWS keys (<c>GET business/aws-keys</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The IDs and names of the keys.</returns>
	[Get("business/aws-keys")]
	Task<IReadOnlyList<CloudKey>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates an AWS key from an access key pair (<c>POST business/aws-keys</c>).</summary>
	/// <param name="request">The name and the access key pair.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new key ID and the ARN of its user.</returns>
	[Post("business/aws-keys")]
	Task<CloudKeyCreated> CreateAsync([Body] AwsKeyCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Creates an AWS key that assumes a role, with no stored secret (<c>POST business/aws-keys/keyless</c>).</summary>
	/// <param name="request">The name and the role ARN.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new key ID and the external ID the role's trust policy must require.</returns>
	[Post("business/aws-keys/keyless")]
	Task<CloudKeyCreated> CreateKeylessAsync([Body] AwsKeylessKeyCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Renames an AWS key (<c>POST business/aws-keys/{id}</c>).</summary>
	/// <param name="id">The key ID.</param>
	/// <param name="request">The new name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Whether it succeeded.</returns>
	[Post("business/aws-keys/{id}")]
	Task<SuccessResult> UpdateAsync(int id, [Body] CloudKeyRenameRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes an AWS key (<c>DELETE business/aws-keys/{id}</c>).</summary>
	/// <param name="id">The key ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Whether it succeeded.</returns>
	[Delete("business/aws-keys/{id}")]
	Task<SuccessResult> DeleteAsync(int id, CancellationToken cancellationToken);
}
