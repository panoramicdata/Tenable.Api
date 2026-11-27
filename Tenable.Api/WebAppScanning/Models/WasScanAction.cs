using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>An action to apply to a running Web App Scanning scan.</summary>
public enum WasScanAction
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Pause the scan (<c>pause</c>).</summary>
	[JsonStringEnumMemberName("pause")]
	Pause,

	/// <summary>Resume a paused scan (<c>resume</c>).</summary>
	[JsonStringEnumMemberName("resume")]
	Resume,

	/// <summary>Stop the scan (<c>stop</c>).</summary>
	[JsonStringEnumMemberName("stop")]
	Stop
}
