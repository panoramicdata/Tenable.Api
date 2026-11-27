using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Server;

/// <summary>The limits that apply while the container is in evaluation.</summary>
public sealed class ServerEvaluation
{
	/// <summary>Whether evaluation limits are enforced (<c>limitEnabled</c>).</summary>
	[JsonPropertyName("limitEnabled")]
	public bool? LimitEnabled { get; init; }

	/// <summary>The most scans allowed (<c>scans</c>).</summary>
	[JsonPropertyName("scans")]
	public int? Scans { get; init; }

	/// <summary>The most targets allowed (<c>targets</c>).</summary>
	[JsonPropertyName("targets")]
	public int? Targets { get; init; }
}
