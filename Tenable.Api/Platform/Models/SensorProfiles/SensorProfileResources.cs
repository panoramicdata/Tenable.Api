using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.SensorProfiles;

/// <summary>The resource limits of the agents in a sensor profile.</summary>
public sealed class SensorProfileResources
{
	/// <summary>The most CPU, as a percentage, an agent may use (<c>cpu_quota</c>).</summary>
	[JsonPropertyName("cpu_quota")]
	public int? CpuQuota { get; init; }
}
