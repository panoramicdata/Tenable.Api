using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The change a Cyber Exposure Score event describes.</summary>
public sealed class ScoreEventChange
{
	/// <summary>The rank (<c>rank</c>).</summary>
	[JsonPropertyName("rank")]
	public int? Rank { get; init; }

	/// <summary>The title of the change (<c>change_title</c>).</summary>
	[JsonPropertyName("change_title")]
	public string? ChangeTitle { get; init; }

	/// <summary>The label of the change (<c>change_label</c>).</summary>
	[JsonPropertyName("change_label")]
	public string? ChangeLabel { get; init; }

	/// <summary>The value before the change (<c>value_before</c>).</summary>
	[JsonPropertyName("value_before")]
	public string? ValueBefore { get; init; }

	/// <summary>The value after the change (<c>value_after</c>).</summary>
	[JsonPropertyName("value_after")]
	public string? ValueAfter { get; init; }
}
