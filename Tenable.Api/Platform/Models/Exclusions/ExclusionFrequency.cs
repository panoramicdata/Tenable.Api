using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Exclusions;

/// <summary>How often an exclusion schedule repeats.</summary>
public enum ExclusionFrequency
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Once (<c>ONETIME</c>).</summary>
	[JsonStringEnumMemberName("ONETIME")]
	OneTime,

	/// <summary>Daily (<c>DAILY</c>).</summary>
	[JsonStringEnumMemberName("DAILY")]
	Daily,

	/// <summary>Weekly (<c>WEEKLY</c>).</summary>
	[JsonStringEnumMemberName("WEEKLY")]
	Weekly,

	/// <summary>Monthly (<c>MONTHLY</c>).</summary>
	[JsonStringEnumMemberName("MONTHLY")]
	Monthly,

	/// <summary>Yearly (<c>YEARLY</c>).</summary>
	[JsonStringEnumMemberName("YEARLY")]
	Yearly
}
