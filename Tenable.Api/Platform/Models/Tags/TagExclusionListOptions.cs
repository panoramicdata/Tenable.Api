using Refit;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>Optional query parameters of <c>GET tags/values/{tag_value_uuid}/exclusions</c>.</summary>
public sealed class TagExclusionListOptions
{
	/// <summary>The kind of excluded target (<c>target_type</c>), <c>assets</c>.</summary>
	[AliasAs("target_type")]
	public string? TargetType { get; init; }

	/// <summary>How many exclusions to return (<c>limit</c>).</summary>
	[AliasAs("limit")]
	public int? Limit { get; init; }

	/// <summary>How many exclusions to skip (<c>offset</c>).</summary>
	[AliasAs("offset")]
	public int? Offset { get; init; }
}
