using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>How much of one licensed product is in use.</summary>
public sealed class LicenseBladeUtilization : LicenseBladeBase
{
	/// <summary>The quantity in use (<c>used</c>).</summary>
	[JsonPropertyName("used")]
	public long? Used { get; init; }

	/// <summary>The quantity left (<c>remaining</c>).</summary>
	[JsonPropertyName("remaining")]
	public long? Remaining { get; init; }

	/// <summary>When the usage was measured (<c>last_updated</c>).</summary>
	[JsonPropertyName("last_updated")]
	public DateTimeOffset? LastUpdated { get; init; }
}
