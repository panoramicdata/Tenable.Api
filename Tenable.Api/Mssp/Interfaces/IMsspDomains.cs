using Refit;
using Tenable.Api.Mssp.Models;

namespace Tenable.Api.Mssp.Interfaces;

/// <summary>The domains of MSSP customer accounts (<c>mssp/domains/...</c>).</summary>
/// <remarks>Reading needs the Basic [16] role; adding, verifying and updating need the Administrator [64] role.</remarks>
public interface IMsspDomains
{
	/// <summary>Lists every child container and its domains (<c>GET mssp/domains</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The domains of each container.</returns>
	[Get("mssp/domains")]
	Task<ContainerDomainList> ListAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Adds a domain to a container (<c>POST mssp/domains</c>), with the activation code sent by
	/// <see cref="SendActivationCodeAsync"/>.
	/// </summary>
	/// <param name="request">The container, domain and activation code.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The container's domains.</returns>
	[Post("mssp/domains")]
	Task<ContainerDomains> AddAsync([Body] DomainAddRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a customer account's domains and their details (<c>GET mssp/domains/account/{account_uuid}</c>).</summary>
	/// <param name="accountUuid">The customer account UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The domains.</returns>
	[Get("mssp/domains/account/{accountUuid}")]
	Task<AccountDomainDetails> GetAsync(Guid accountUuid, CancellationToken cancellationToken);

	/// <summary>Changes the status or type of a customer account's domain (<c>PUT mssp/domains/account/{account_uuid}</c>).</summary>
	/// <param name="accountUuid">The customer account UUID.</param>
	/// <param name="request">The domain and its new status or type.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has updated the domain.</returns>
	[Put("mssp/domains/account/{accountUuid}")]
	Task UpdateAsync(Guid accountUuid, [Body] DomainUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Emails the activation code needed to add a domain to a container (<c>POST mssp/domains/verifyDomain</c>).
	/// </summary>
	/// <param name="request">The container, domain and host name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Whether the code was sent, and to whom.</returns>
	[Post("mssp/domains/verifyDomain")]
	Task<MessageResult> SendActivationCodeAsync([Body] DomainVerificationRequest request, CancellationToken cancellationToken);
}
