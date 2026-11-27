using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>What to do to a scan running on a scanner.</summary>
public enum ScanControlAction
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Stop the scan.</summary>
	[JsonStringEnumMemberName("stop")]
	Stop,

	/// <summary>Pause the scan.</summary>
	[JsonStringEnumMemberName("pause")]
	Pause,

	/// <summary>Resume a paused scan.</summary>
	[JsonStringEnumMemberName("resume")]
	Resume
}
