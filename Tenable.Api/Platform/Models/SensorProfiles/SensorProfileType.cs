using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.SensorProfiles;

/// <summary>The kind of sensor a profile configures.</summary>
public enum SensorProfileType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Nessus Agents.</summary>
	[JsonStringEnumMemberName("agent")]
	Agent,

	/// <summary>Nessus scanners.</summary>
	[JsonStringEnumMemberName("scanners")]
	Scanners
}
