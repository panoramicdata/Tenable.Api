using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>The kind of instruction sent to a scanner.</summary>
public enum ScannerDirectiveType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Restart the scanner.</summary>
	[JsonStringEnumMemberName("restart")]
	Restart,

	/// <summary>Change the scanner's remote settings.</summary>
	[JsonStringEnumMemberName("settings")]
	Settings
}
