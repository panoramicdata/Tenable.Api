using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>Sources ASM suggests adding to the current inventory (<c>suggestions/...</c>).</summary>
public interface IAsmSuggestions
{
	/// <summary>Lists the suggestions simple filters select (<c>POST suggestions/list</c>, read-only).</summary>
	/// <param name="limit">How many suggestions to return, at least 1.</param>
	/// <param name="isArchived"><see langword="true"/> for archived (declined) suggestions, <see langword="false"/> for open ones.</param>
	/// <param name="options">Paging and sorting, or <see langword="null"/> for the defaults.</param>
	/// <param name="filters">Simple filters (no <c>and</c> or <c>or</c> groups); empty for every suggestion.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of suggestions.</returns>
	[Post("suggestions/list")]
	Task<SuggestionList> ListAsync([AliasAs("limit")] int limit, [AliasAs("is_archived")] bool isArchived, [Query] SuggestionListOptions? options, [Body] IReadOnlyList<AsmFilter> filters, CancellationToken cancellationToken);

	/// <summary>Counts the suggestions simple filters select (<c>POST suggestions/count</c>, read-only).</summary>
	/// <param name="isArchived"><see langword="true"/> to count archived (declined) suggestions, <see langword="false"/> for open ones.</param>
	/// <param name="filters">Simple filters; empty for every suggestion.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The count.</returns>
	[Post("suggestions/count")]
	Task<SuggestionCount> CountAsync([AliasAs("is_archived")] bool isArchived, [Body] IReadOnlyList<AsmFilter> filters, CancellationToken cancellationToken);

	/// <summary>Accepts suggestions, adding them as sources (<c>POST suggestions/accept</c>).</summary>
	/// <param name="request">The suggestion IDs, or no IDs and filters to accept every match.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>How many were accepted.</returns>
	[Post("suggestions/accept")]
	Task<SuggestionDecisionResult> AcceptAsync([Body] SuggestionAcceptRequest request, CancellationToken cancellationToken);

	/// <summary>Declines suggestions, archiving them (<c>POST suggestions/decline</c>).</summary>
	/// <param name="request">The suggestion IDs, or no IDs and filters to decline every match.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>How many were declined.</returns>
	[Post("suggestions/decline")]
	Task<SuggestionDecisionResult> DeclineAsync([Body] SuggestionDecisionRequest request, CancellationToken cancellationToken);
}
