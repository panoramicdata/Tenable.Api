using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>
/// Adds tags to, or removes them from, every asset a filter selects (<c>POST tags/bulkaddfilter</c>,
/// <c>POST tags/bulkremovefilter</c>).
/// </summary>
public sealed class TagFilterRequest
{
	/// <summary>The tags (<c>tags</c>).</summary>
	[JsonPropertyName("tags")]
	public required IReadOnlyList<TagAssignment> Tags { get; init; }

	/// <summary>The filters that select the assets (<c>filters</c>); every filter must match.</summary>
	[JsonPropertyName("filters")]
	public required IReadOnlyList<AsmFilter> Filters { get; init; }
}
