using Refit;
using Tenable.Api.Mssp.Models;

namespace Tenable.Api.Mssp.Interfaces;

/// <summary>MSSP child accounts, quotes and evaluation accounts (<c>mssp/accounts/...</c>).</summary>
public interface IMsspAccounts
{
	/// <summary>Lists the child accounts (<c>GET mssp/accounts</c>). Needs the Basic [16] role.</summary>
	/// <param name="options">Group, filter and wildcard parameters; <see langword="null"/> for every account.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The child accounts.</returns>
	[Get("mssp/accounts")]
	Task<MsspAccountList> ListAsync([Query] MsspAccountListOptions? options, CancellationToken cancellationToken);

	/// <summary>Gets a child account (<c>GET mssp/accounts/{account_uuid}</c>). Needs the Basic [16] role.</summary>
	/// <param name="accountUuid">The child account UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The child account.</returns>
	[Get("mssp/accounts/{accountUuid}")]
	Task<MsspAccount> GetAsync(Guid accountUuid, CancellationToken cancellationToken);

	/// <summary>Lists a child account's domains (<c>GET mssp/accounts/{account_uuid}/domains</c>). Needs the Basic [16] role.</summary>
	/// <param name="accountUuid">The child account UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The domains.</returns>
	[Get("mssp/accounts/{accountUuid}/domains")]
	Task<AccountDomainOptionList> ListDomainsAsync(Guid accountUuid, CancellationToken cancellationToken);

	/// <summary>Creates a quote for a customer (<c>POST mssp/accounts/quote</c>). Needs the Administrator [64] role.</summary>
	/// <param name="request">The quote.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Whether the quote was created, and its UUID.</returns>
	[Post("mssp/accounts/quote")]
	Task<AccountCreationResult> CreateQuoteAsync([Body] QuoteRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Creates an evaluation account, giving a customer 30 days of trial access (<c>POST mssp/accounts/v2/eval</c>).
	/// Activation can take up to five minutes.
	/// </summary>
	/// <param name="request">The evaluation account.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Whether the account was created, and its name and UUID.</returns>
	[Post("mssp/accounts/v2/eval")]
	Task<AccountCreationResult> CreateEvaluationAsync([Body] EvaluationRequest request, CancellationToken cancellationToken);
}
