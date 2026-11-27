using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>One application licensed in a quote.</summary>
public sealed class QuoteLicensedApp
{
	/// <summary>The product SKU; see the partner details for the available SKUs (<c>sku</c>).</summary>
	[JsonPropertyName("sku")]
	public string? Sku { get; init; }

	/// <summary>The number of assets to license, within the product's limits (<c>assets</c>).</summary>
	[JsonPropertyName("assets")]
	public int? Assets { get; init; }

	/// <summary>When the licence expires (<c>expiration_date</c>).</summary>
	[JsonPropertyName("expiration_date")]
	public DateOnly? ExpirationDate { get; init; }
}
