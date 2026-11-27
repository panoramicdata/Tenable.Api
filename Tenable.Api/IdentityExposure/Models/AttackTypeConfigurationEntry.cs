using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An attack type and a directory it is enabled on.</summary>
public sealed class AttackTypeConfigurationEntry
{
	/// <summary>The ID of the attack type (<c>attackTypeId</c>).</summary>
	[JsonPropertyName("attackTypeId")]
	public int? AttackTypeId { get; init; }

	/// <summary>The ID of the directory (<c>directoryId</c>).</summary>
	[JsonPropertyName("directoryId")]
	public int? DirectoryId { get; init; }

	/// <summary>Whether the attack type has detected events on the directory (<c>detectedEvents</c>).</summary>
	[JsonPropertyName("detectedEvents")]
	public bool? DetectedEvents { get; init; }

	/// <summary>An ISO timestamp indicating the date and time when Tenable Identity Exposure temporarily deactivated the attack type on the directory to maintain performance, or <see langword="null"/> if it is active (<c>autoDisabledForPerfAt</c>).</summary>
	[JsonPropertyName("autoDisabledForPerfAt")]
	public DateTimeOffset? AutoDisabledForPerfAt { get; init; }
}
