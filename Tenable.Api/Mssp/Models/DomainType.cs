using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The type of an MSSP domain.</summary>
public enum DomainType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>A primary domain (<c>PRIMARY</c>).</summary>
	[JsonStringEnumMemberName("PRIMARY")]
	Primary,

	/// <summary>A secondary domain (<c>SECONDARY</c>).</summary>
	[JsonStringEnumMemberName("SECONDARY")]
	Secondary
}
