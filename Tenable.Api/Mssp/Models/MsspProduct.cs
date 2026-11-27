using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>A product an MSSP partner may distribute.</summary>
public sealed class MsspProduct
{
	/// <summary>The product name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The product SKU (<c>sku</c>).</summary>
	[JsonPropertyName("sku")]
	public string? Sku { get; init; }

	/// <summary>The fewest assets a quote may request (<c>minQuantity</c>).</summary>
	[JsonPropertyName("minQuantity")]
	public int? MinQuantity { get; init; }

	/// <summary>The most assets a quote may request (<c>maxQuantity</c>).</summary>
	[JsonPropertyName("maxQuantity")]
	public int? MaxQuantity { get; init; }
}
