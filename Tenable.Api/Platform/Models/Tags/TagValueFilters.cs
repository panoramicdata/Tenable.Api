using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Queries;

namespace Tenable.Api.Platform.Models.Tags;

/// <summary>The filter that makes a tag value dynamic: assets matching it are tagged automatically.</summary>
public sealed class TagValueFilters
{
	/// <summary>The asset filter (<c>asset</c>).</summary>
	[JsonPropertyName("asset")]
	public ConditionGroup? Asset { get; init; }
}
