using Refit;
using Tenable.Api.Platform.Models.Paging;

namespace Tenable.Api.Platform.Models.Networks;

/// <summary>Optional query parameters of <c>GET networks</c>.</summary>
public sealed class NetworkListOptions : PlatformFilteredListOptions
{
	/// <summary>Whether to include deleted networks (<c>includeDeleted</c>).</summary>
	[AliasAs("includeDeleted")]
	public bool? IncludeDeleted { get; init; }
}
