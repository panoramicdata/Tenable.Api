using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>How the assets of an ASM subscription changed on one day.</summary>
public sealed class SubscriptionHistoryDay
{
	/// <summary>The day (<c>smartfolderday</c>).</summary>
	[JsonPropertyName("smartfolderday")]
	public DateTimeOffset? Day { get; init; }

	/// <summary>How many assets were added (<c>added</c>).</summary>
	[JsonPropertyName("added")]
	public int? Added { get; init; }

	/// <summary>How many assets were removed (<c>removed</c>).</summary>
	[JsonPropertyName("removed")]
	public int? Removed { get; init; }

	/// <summary>How many assets matched at the end of the day (<c>sum</c>).</summary>
	[JsonPropertyName("sum")]
	public int? Total { get; init; }
}
