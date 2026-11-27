using Refit;

namespace Tenable.Api.Platform.Models.Paging;

/// <summary>Paging and sorting plus the <c>f</c> and <c>ft</c> filters shared by Platform list operations.</summary>
public class PlatformFilteredListOptions : PlatformListOptions
{
	/// <summary>
	/// Filter conditions (<c>f</c>), each sent as its own <c>f</c> parameter, such as <c>name:match:laptop</c>; each
	/// operation documents the fields and operators it supports.
	/// </summary>
	/// <remarks>
	/// The definition types <c>f</c> as a single string for agents and credentials, but documents that several may be
	/// given, as it does for the activity log; so this is a list, sent as repeated parameters.
	/// </remarks>
	[AliasAs("f")]
	[Query(CollectionFormat.Multi)]
	public IReadOnlyList<string>? Filters { get; init; }

	/// <summary>How several filters combine (<c>ft</c>): <c>and</c> (Tenable's default) or <c>or</c>.</summary>
	[AliasAs("ft")]
	public string? FilterType { get; init; }
}
