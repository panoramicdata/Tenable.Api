using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The fields shared by a licensed product's details and its utilization.</summary>
public abstract class LicenseBladeBase
{
	/// <summary>Whether the product is licensed (<c>enabled</c>).</summary>
	[JsonPropertyName("enabled")]
	public bool? Enabled { get; init; }

	/// <summary>The licensed quantity (<c>limit</c>).</summary>
	[JsonPropertyName("limit")]
	public long? Limit { get; init; }

	/// <summary>When the product's licence expires (<c>expiration</c>), as Tenable writes it.</summary>
	[JsonPropertyName("expiration")]
	public string? Expiration { get; init; }

	/// <summary>
	/// The product's licence status (<c>status</c>): <c>Valid</c>, <c>Expired</c>, <c>Exceeded</c>, <c>Locked</c>,
	/// <c>Stale</c> or <c>Invalid</c>.
	/// </summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }
}
