using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The status to set on an MSSP domain.</summary>
public enum DomainStatus
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Active (<c>ACTIVE</c>).</summary>
	[JsonStringEnumMemberName("ACTIVE")]
	Active,

	/// <summary>Disabled (<c>DISABLED</c>).</summary>
	[JsonStringEnumMemberName("DISABLED")]
	Disabled
}
