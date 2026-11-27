using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The kind of resource attacks are listed for.</summary>
public enum AttackResourceType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>An infrastructure (forest), by ID.</summary>
	[JsonStringEnumMemberName("infrastructure")]
	Infrastructure,

	/// <summary>A directory (domain), by ID.</summary>
	[JsonStringEnumMemberName("directory")]
	Directory,

	/// <summary>A host name.</summary>
	[JsonStringEnumMemberName("hostname")]
	Hostname,

	/// <summary>An IP address.</summary>
	[JsonStringEnumMemberName("ip")]
	Ip
}
