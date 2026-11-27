using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The file format of a CycloneDX software bill of materials.</summary>
public enum SbomFormat
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>JSON.</summary>
	[JsonStringEnumMemberName("json")]
	Json,

	/// <summary>XML.</summary>
	[JsonStringEnumMemberName("xml")]
	Xml
}
