using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>The ASM audit log of user actions (<c>user-action-logs</c>).</summary>
public interface IAsmLogs
{
	/// <summary>Lists the user actions a filter selects, newest first (<c>POST user-action-logs</c>, read-only).</summary>
	/// <param name="options">The user and paging, or <see langword="null"/> for the defaults.</param>
	/// <param name="filters">The filters; empty for every action.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of log items.</returns>
	[Post("user-action-logs")]
	Task<UserActionLogList> ListAsync([Query] UserActionLogOptions? options, [Body] IReadOnlyList<AsmFilter> filters, CancellationToken cancellationToken);
}
