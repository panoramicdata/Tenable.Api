using Refit;
using Tenable.Api.Platform.Models.Queries;

namespace Tenable.Api.Platform.Models.Networks;

/// <summary>Optional query parameters of <c>GET networks</c>.</summary>
public sealed class NetworkListOptions : FilteredListOptionsBase
{
	/// <summary>Whether to include deleted networks (<c>includeDeleted</c>).</summary>
	[AliasAs("includeDeleted")]
	public bool? IncludeDeleted { get; init; }
}
