using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The partner details of the MSSP account.</summary>
public sealed class MsspPartnerDetails
{
	/// <summary>The partner (<c>partner</c>).</summary>
	[JsonPropertyName("partner")]
	public MsspPartner? Partner { get; init; }

	/// <summary>The partner's distributors (<c>distributor</c>).</summary>
	[JsonPropertyName("distributor")]
	public IReadOnlyList<MsspDistributor> Distributors { get; init; } = [];

	/// <summary>The products the partner may distribute (<c>products</c>).</summary>
	[JsonPropertyName("products")]
	public IReadOnlyList<MsspProduct> Products { get; init; } = [];
}
