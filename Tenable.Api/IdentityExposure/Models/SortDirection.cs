using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A sort direction.</summary>
public enum SortDirection
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Ascending.</summary>
	[JsonStringEnumMemberName("asc")]
	Ascending,

	/// <summary>Descending.</summary>
	[JsonStringEnumMemberName("desc")]
	Descending
}
