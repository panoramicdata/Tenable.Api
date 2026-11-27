using Refit;
using Tenable.Api.Mssp.Models;

namespace Tenable.Api.Mssp.Interfaces;

/// <summary>MSSP child containers and their API keys (<c>mssp/accounts/childContainers/...</c>, <c>mssp/accounts/mssp-child-keys</c>).</summary>
public interface IMsspChildContainers
{
	/// <summary>
	/// Lists the child containers linked to a user (<c>GET mssp/accounts/childContainers/{user_uuid}</c>). Needs the Basic [16] role.
	/// </summary>
	/// <param name="userUuid">The user UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The child containers.</returns>
	[Get("mssp/accounts/childContainers/{userUuid}")]
	Task<IReadOnlyList<ChildContainer>> ListAsync(Guid userUuid, CancellationToken cancellationToken);

	/// <summary>
	/// Gets the change history of a parent account's child containers
	/// (<c>GET mssp/accounts/childContainers/{account_uuid}/history</c>). Needs the Administrator [64] role.
	/// </summary>
	/// <param name="accountUuid">The parent account UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The history.</returns>
	[Get("mssp/accounts/childContainers/{accountUuid}/history")]
	Task<ChildContainerHistory> GetHistoryAsync(Guid accountUuid, CancellationToken cancellationToken);

	/// <summary>
	/// Generates a read-only API key pair for a child container (<c>POST mssp/accounts/mssp-child-keys</c>). Needs the
	/// Administrator [64] role.
	/// </summary>
	/// <remarks>The response carries a secret key: never log it.</remarks>
	/// <param name="request">The child container and how long the keys stay valid.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The keys and when they expire.</returns>
	[Post("mssp/accounts/mssp-child-keys")]
	Task<ChildKeys> CreateKeysAsync([Body] ChildKeysRequest request, CancellationToken cancellationToken);
}
