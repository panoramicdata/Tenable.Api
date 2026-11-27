using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>The severity of an ASM subscription.</summary>
public enum SubscriptionSeverity
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>Critical.</summary>
	[JsonStringEnumMemberName("CRITICAL")]
	Critical,

	/// <summary>High.</summary>
	[JsonStringEnumMemberName("HIGH")]
	High,

	/// <summary>Medium.</summary>
	[JsonStringEnumMemberName("MEDIUM")]
	Medium,

	/// <summary>Low.</summary>
	[JsonStringEnumMemberName("LOW")]
	Low,

	/// <summary>Informational.</summary>
	[JsonStringEnumMemberName("INFO")]
	Info
}
