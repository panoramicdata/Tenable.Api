using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The value type of an ASM custom column (a tag with a value).</summary>
public enum TagValueType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>A keyword.</summary>
	[JsonStringEnumMemberName("keyword")]
	Keyword,

	/// <summary>A number.</summary>
	[JsonStringEnumMemberName("number")]
	Number,

	/// <summary>A date.</summary>
	[JsonStringEnumMemberName("date")]
	Date,

	/// <summary>A percentage.</summary>
	[JsonStringEnumMemberName("percentage")]
	Percentage,

	/// <summary>A cost.</summary>
	[JsonStringEnumMemberName("cost")]
	Cost,

	/// <summary>A boolean.</summary>
	[JsonStringEnumMemberName("boolean")]
	Boolean,

	/// <summary>Full text.</summary>
	[JsonStringEnumMemberName("fulltext")]
	FullText
}
