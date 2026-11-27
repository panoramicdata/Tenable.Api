using Refit;
using Tenable.Api.Platform.Models.Paging;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>
/// The filters, wildcard search, paging and sort of agent lists. Filters take the form <c>field:operator:value</c>, such
/// as <c>name:match:laptop</c>; the agent filters endpoint lists the fields. The limit is 1 to 5,000 (default 50).
/// </summary>
public sealed class AgentListOptions : PlatformFilteredListOptions
{
	/// <summary>Text to find in any wildcard field (<c>w</c>); a record must match it and the filters.</summary>
	[AliasAs("w")]
	public string? Wildcard { get; init; }

	/// <summary>The wildcard fields to search, comma-separated (<c>wf</c>); every wildcard field when <see langword="null"/>.</summary>
	[AliasAs("wf")]
	public string? WildcardFields { get; init; }
}
