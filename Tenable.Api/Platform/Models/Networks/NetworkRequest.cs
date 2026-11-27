using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Networks;

/// <summary>A network to create (<c>POST networks</c>) or the new values of one (<c>PUT networks/{network_id}</c>).</summary>
public sealed class NetworkRequest
{
	/// <summary>The network name (<c>name</c>); <c>Default</c> is reserved.</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>How many days, 90 to 365, an asset not seen is kept before it is removed (<c>assets_ttl_days</c>).</summary>
	[JsonPropertyName("assets_ttl_days")]
	public int? AssetsTtlDays { get; init; }
}
