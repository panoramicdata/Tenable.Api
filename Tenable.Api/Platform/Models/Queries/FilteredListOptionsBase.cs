using Refit;

namespace Tenable.Api.Platform.Models.Queries;

/// <summary>The filter, paging and sort query parameters shared by filtered Platform lists.</summary>
public abstract class FilteredListOptionsBase : ListOptionsBase
{
	/// <summary>A filter (<c>f</c>), as <c>field:operator:value</c>, such as <c>name:match:office</c>.</summary>
	[AliasAs("f")]
	public string? Filter { get; init; }

	/// <summary>How several filters combine (<c>ft</c>): <c>and</c> or <c>or</c>.</summary>
	[AliasAs("ft")]
	public string? FilterType { get; init; }
}
