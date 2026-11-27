using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>A tag associated with an exposure view card.</summary>
public sealed class ExposureCardTag
{
	/// <summary>The ID of the tag (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The product the tag comes from, such as <c>TENABLE_IO</c> (<c>origin</c>).</summary>
	[JsonPropertyName("origin")]
	public string? Origin { get; init; }

	/// <summary>The ID of the tag's category (<c>category_id</c>).</summary>
	[JsonPropertyName("category_id")]
	public string? CategoryId { get; init; }

	/// <summary>The name of the tag's category (<c>category_name</c>).</summary>
	[JsonPropertyName("category_name")]
	public string? CategoryName { get; init; }

	/// <summary>Whether the tag is dynamic (<c>dynamic</c>).</summary>
	[JsonPropertyName("dynamic")]
	public bool? Dynamic { get; init; }

	/// <summary>The number of assets with the tag (<c>asset_count</c>).</summary>
	[JsonPropertyName("asset_count")]
	public int? AssetCount { get; init; }

	/// <summary>The average Cyber Exposure Score of the tag's assets (<c>avg_ces_score</c>).</summary>
	[JsonPropertyName("avg_ces_score")]
	public int? AverageCesScore { get; init; }

	/// <summary>For a dynamic tag, the filters that define it (<c>asset_query</c>).</summary>
	[JsonPropertyName("asset_query")]
	public JsonElement? AssetQuery { get; init; }
}
