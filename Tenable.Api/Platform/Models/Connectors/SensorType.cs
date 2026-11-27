using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>The kind of sensor connector; Tenable documents only OT connectors.</summary>
public enum SensorType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>An operational technology (OT) connector.</summary>
	[JsonStringEnumMemberName("ot")]
	Ot
}
