using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The pause times of each day of the week.</summary>
public sealed class WasPauseWindowSchedule
{
	/// <summary>Sunday (<c>sunday</c>).</summary>
	[JsonPropertyName("sunday")]
	public WasTimeRange? Sunday { get; init; }

	/// <summary>Monday (<c>monday</c>).</summary>
	[JsonPropertyName("monday")]
	public WasTimeRange? Monday { get; init; }

	/// <summary>Tuesday (<c>tuesday</c>).</summary>
	[JsonPropertyName("tuesday")]
	public WasTimeRange? Tuesday { get; init; }

	/// <summary>Wednesday (<c>wednesday</c>).</summary>
	[JsonPropertyName("wednesday")]
	public WasTimeRange? Wednesday { get; init; }

	/// <summary>Thursday (<c>thursday</c>).</summary>
	[JsonPropertyName("thursday")]
	public WasTimeRange? Thursday { get; init; }

	/// <summary>Friday (<c>friday</c>).</summary>
	[JsonPropertyName("friday")]
	public WasTimeRange? Friday { get; init; }

	/// <summary>Saturday (<c>saturday</c>).</summary>
	[JsonPropertyName("saturday")]
	public WasTimeRange? Saturday { get; init; }
}
