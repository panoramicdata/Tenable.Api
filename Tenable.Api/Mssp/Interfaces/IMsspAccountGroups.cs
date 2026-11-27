using Refit;
using Tenable.Api.Mssp.Models;

namespace Tenable.Api.Mssp.Interfaces;

/// <summary>MSSP account groups (<c>mssp/accountGroup</c>).</summary>
/// <remarks>Reading needs the Basic [16] role; creating, updating and deleting need the Administrator [64] role.</remarks>
public interface IMsspAccountGroups
{
	/// <summary>Lists the account groups (<c>GET mssp/accountGroup</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The account groups.</returns>
	[Get("mssp/accountGroup")]
	Task<IReadOnlyList<AccountGroup>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates an account group (<c>POST mssp/accountGroup</c>).</summary>
	/// <param name="request">The group's name and accounts.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The UUID of the new group.</returns>
	[Post("mssp/accountGroup")]
	Task<AccountGroupCreated> CreateAsync([Body] AccountGroupRequest request, CancellationToken cancellationToken);

	/// <summary>Gets an account group (<c>GET mssp/accountGroup/{account_group_uuid}</c>).</summary>
	/// <param name="accountGroupUuid">The account group UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The account group.</returns>
	[Get("mssp/accountGroup/{accountGroupUuid}")]
	Task<AccountGroup> GetAsync(Guid accountGroupUuid, CancellationToken cancellationToken);

	/// <summary>Replaces an account group's name and accounts (<c>PUT mssp/accountGroup/{account_group_uuid}</c>).</summary>
	/// <param name="accountGroupUuid">The account group UUID.</param>
	/// <param name="request">The new name and accounts.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has updated the group.</returns>
	[Put("mssp/accountGroup/{accountGroupUuid}")]
	Task UpdateAsync(Guid accountGroupUuid, [Body] AccountGroupRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes an account group; its accounts are kept (<c>DELETE mssp/accountGroup/{account_group_uuid}</c>).</summary>
	/// <param name="accountGroupUuid">The account group UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has deleted the group.</returns>
	[Delete("mssp/accountGroup/{accountGroupUuid}")]
	Task DeleteAsync(Guid accountGroupUuid, CancellationToken cancellationToken);
}
