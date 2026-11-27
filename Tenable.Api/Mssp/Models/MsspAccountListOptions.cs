using Refit;

namespace Tenable.Api.Mssp.Models;

/// <summary>Optional query parameters of <c>GET mssp/accounts</c>.</summary>
public sealed class MsspAccountListOptions
{
	/// <summary>Only the child accounts of this account group (<c>group</c>).</summary>
	[AliasAs("group")]
	public Guid? Group { get; init; }

	/// <summary>Filter conditions as <c>field:operator:value</c>, such as <c>container_name:match:tenable</c>, sent as one <c>f</c> parameter each (<c>f</c>).</summary>
	[AliasAs("f")]
	[Query(CollectionFormat.Multi)]
	public IReadOnlyList<string>? Filters { get; init; }

	/// <summary>How several filters combine, <c>and</c> (Tenable's default) or <c>or</c> (<c>ft</c>).</summary>
	[AliasAs("ft")]
	public string? FilterType { get; init; }

	/// <summary>Text that any of the wildcard fields must contain (<c>w</c>).</summary>
	[AliasAs("w")]
	public string? Wildcard { get; init; }

	/// <summary>The comma-separated wildcard fields to search; all of them when omitted (<c>wf</c>).</summary>
	[AliasAs("wf")]
	public string? WildcardFields { get; init; }
}
