using Refit;
using Tenable.Api.Mssp.Models;

namespace Tenable.Api.Mssp.Interfaces;

/// <summary>The resource links shown to MSSP customer accounts (<c>mssp/resourcelink/...</c>). Every operation needs the Basic [16] role.</summary>
public interface IMsspResourceLinks
{
	/// <summary>Gets a customer account's resource links (<c>GET mssp/resourcelink/account/{account_uuid}</c>).</summary>
	/// <param name="accountUuid">The customer account UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The resource links.</returns>
	[Get("mssp/resourcelink/account/{accountUuid}")]
	Task<AccountResourceLinks> ListAsync(Guid accountUuid, CancellationToken cancellationToken);

	/// <summary>Adds or updates a customer account's resource links (<c>POST mssp/resourcelink/account/{account_uuid}</c>).</summary>
	/// <param name="accountUuid">The customer account UUID.</param>
	/// <param name="links">The links, sent as a JSON array.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The outcome.</returns>
	[Post("mssp/resourcelink/account/{accountUuid}")]
	Task<ResourceLinkUpdate> SetAsync(Guid accountUuid, [Body] IReadOnlyList<ResourceLink> links, CancellationToken cancellationToken);

	/// <summary>Adds or updates resource links on several customer accounts (<c>POST mssp/resourcelink/addBulk</c>).</summary>
	/// <param name="request">The accounts and links.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The status of the bulk operation.</returns>
	[Post("mssp/resourcelink/addBulk")]
	Task<BulkStatus> AddBulkAsync([Body] ResourceLinkBulkRequest request, CancellationToken cancellationToken);
}
