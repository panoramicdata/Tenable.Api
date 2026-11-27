using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>How often a cloud connector imports.</summary>
public sealed class ConnectorSchedule
{
	/// <summary>The unit (<c>units</c>), such as <c>minutes</c>, <c>hours</c> or <c>days</c>.</summary>
	[JsonPropertyName("units")]
	public string? Units { get; init; }

	/// <summary>How many units apart imports are (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public int? Value { get; init; }

	/// <summary>Whether no schedule is set (<c>is_empty</c>).</summary>
	[JsonPropertyName("is_empty")]
	public bool? IsEmpty { get; init; }
}
