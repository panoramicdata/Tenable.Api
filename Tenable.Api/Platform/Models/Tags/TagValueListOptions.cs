using Refit;
using Tenable.Api.Platform.Models.Paging;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>Optional query parameters of <c>GET tags/values</c>.</summary>
public sealed class TagValueListOptions : PlatformFilteredListOptions
{
	/// <summary>Text to search for (<c>w</c>), in the fields <see cref="WildcardFields"/> names.</summary>
	[AliasAs("w")]
	public string? Wildcard { get; init; }

	/// <summary>The fields to search for <see cref="Wildcard"/> in (<c>wf</c>), comma-separated, such as <c>category_name,value</c>.</summary>
	[AliasAs("wf")]
	public string? WildcardFields { get; init; }
}
