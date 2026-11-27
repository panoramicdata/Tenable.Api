using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Which deviances to list by resolution.</summary>
public enum DevianceResolution
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Deviances that are not resolved.</summary>
	[JsonStringEnumMemberName("0")]
	Unresolved,

	/// <summary>Resolved deviances.</summary>
	[JsonStringEnumMemberName("1")]
	Resolved
}
