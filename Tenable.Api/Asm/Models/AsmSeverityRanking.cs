using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The severity ranking of an ASM asset.</summary>
public enum AsmSeverityRanking
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Critical.</summary>
	[JsonStringEnumMemberName("critical")]
	Critical,

	/// <summary>High.</summary>
	[JsonStringEnumMemberName("high")]
	High,

	/// <summary>Medium.</summary>
	[JsonStringEnumMemberName("medium")]
	Medium,

	/// <summary>Low.</summary>
	[JsonStringEnumMemberName("low")]
	Low,

	/// <summary>No severity.</summary>
	[JsonStringEnumMemberName("none")]
	None
}
