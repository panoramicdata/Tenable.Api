using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The file format of an Exposure Management export.</summary>
public enum ExportFileFormat
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>CSV (<c>CSV</c>).</summary>
	[JsonStringEnumMemberName("CSV")]
	Csv,

	/// <summary>JSON (<c>JSON</c>).</summary>
	[JsonStringEnumMemberName("JSON")]
	Json
}
