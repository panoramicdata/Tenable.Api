using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>Creates an ASM subscription (<c>POST smartfolder/create</c>).</summary>
public sealed class SubscriptionCreateRequest
{
	/// <summary>A template to start from (<c>template_id</c>).</summary>
	[JsonPropertyName("template_id")]
	public int? TemplateId { get; init; }

	/// <summary>The name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>How many assets the filters match now (<c>currentAssetCount</c>).</summary>
	[JsonPropertyName("currentAssetCount")]
	public required int CurrentAssetCount { get; init; }

	/// <summary>The filters that select its assets (<c>filters</c>).</summary>
	[JsonPropertyName("filters")]
	public required IReadOnlyList<AsmFilter> Filters { get; init; }

	/// <summary>Display and risk settings (<c>extra</c>); Tenable defaults to a table with no columns.</summary>
	[JsonPropertyName("extra")]
	public SubscriptionExtra? Extra { get; init; }
}
