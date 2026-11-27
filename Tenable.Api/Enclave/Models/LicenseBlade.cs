using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>One licensed product of an Enclave licence.</summary>
public sealed class LicenseBlade : LicenseBladeBase
{
	/// <summary>The licensing mode (<c>mode</c>).</summary>
	[JsonPropertyName("mode")]
	public string? Mode { get; init; }

	/// <summary>When the product's licence expires (<c>expiration_epoch</c>), in Unix seconds as sent.</summary>
	[JsonPropertyName("expiration_epoch")]
	public long? ExpirationEpoch { get; init; }

	/// <summary>The product's licensed features (<c>features</c>), by name.</summary>
	[JsonPropertyName("features")]
	public IReadOnlyDictionary<string, JsonElement> Features { get; init; } = new Dictionary<string, JsonElement>();
}
