using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The fields shared by an Enclave licence's details and its utilization.</summary>
/// <typeparam name="TBlade">What is reported for each licensed product.</typeparam>
public abstract class LicenseBase<TBlade>
{
	/// <summary>The licence ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The activation code (<c>activation_code</c>).</summary>
	[JsonPropertyName("activation_code")]
	public string? ActivationCode { get; init; }

	/// <summary>The cluster the licence is bound to (<c>cluster_id</c>).</summary>
	[JsonPropertyName("cluster_id")]
	public string? ClusterId { get; init; }

	/// <summary>What the licence is bound to (<c>license_by</c>): <c>cluster_id</c>, <c>namespace_id</c> or <c>custom_resource</c>.</summary>
	[JsonPropertyName("license_by")]
	public string? LicenseBy { get; init; }

	/// <summary>When the licence expires (<c>expiration</c>), as Tenable writes it.</summary>
	[JsonPropertyName("expiration")]
	public string? Expiration { get; init; }

	/// <summary>When the licence was last updated (<c>last_updated</c>), as Tenable writes it.</summary>
	[JsonPropertyName("last_updated")]
	public string? LastUpdated { get; init; }

	/// <summary>The licence status (<c>status</c>): <c>Valid</c>, <c>Invalid</c> or <c>Expired</c>.</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>The licensed products (<c>blades</c>).</summary>
	[JsonPropertyName("blades")]
	public LicenseBlades<TBlade>? Blades { get; init; }
}
