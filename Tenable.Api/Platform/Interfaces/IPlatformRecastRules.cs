using Refit;
using Tenable.Api.Platform.Models.RecastRules;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>
/// Recast rules, which change the severity of, accept, or change the result of matching findings (<c>v1/recast/rules</c>).
/// Each requires the Administrator [64] role or a <c>VM.VM_RECAST.VM_RECAST.*</c> or <c>WAS.RECAST_RULE.*</c> privilege.
/// </summary>
public interface IPlatformRecastRules
{
	/// <summary>Creates a recast rule (<c>POST v1/recast/rules</c>).</summary>
	/// <param name="request">The rule.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created rule.</returns>
	[Post("v1/recast/rules")]
	Task<RecastRule> CreateAsync([Body] RecastRuleRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a recast rule (<c>GET v1/recast/rules/{rule_id}</c>).</summary>
	/// <param name="ruleId">The rule ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The rule.</returns>
	[Get("v1/recast/rules/{ruleId}")]
	Task<RecastRule> GetAsync(string ruleId, CancellationToken cancellationToken);

	/// <summary>Replaces a recast rule (<c>PUT v1/recast/rules/{rule_id}</c>).</summary>
	/// <param name="ruleId">The rule ID.</param>
	/// <param name="request">The new values.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The rule as saved.</returns>
	[Put("v1/recast/rules/{ruleId}")]
	Task<RecastRule> UpdateAsync(string ruleId, [Body] RecastRuleRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a recast rule (<c>DELETE v1/recast/rules/{rule_id}</c>).</summary>
	/// <param name="ruleId">The rule ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the rule is deleted.</returns>
	[Delete("v1/recast/rules/{ruleId}")]
	Task DeleteAsync(string ruleId, CancellationToken cancellationToken);

	/// <summary>Lists the properties recast rules can filter on (<c>GET v1/recast/rules/filters</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The filters.</returns>
	[Get("v1/recast/rules/filters")]
	Task<IReadOnlyList<RecastRuleFilter>> ListFiltersAsync(CancellationToken cancellationToken);

	/// <summary>Finds recast rules (<c>POST v1/recast/rules/search</c>, read-only).</summary>
	/// <param name="request">The kinds of finding, filter, sort and page.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of rules.</returns>
	[Post("v1/recast/rules/search")]
	Task<RecastRulePage> SearchAsync([Body] RecastRuleSearchRequest request, CancellationToken cancellationToken);
}
