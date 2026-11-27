using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Server;

/// <summary>Software update details of the container.</summary>
public sealed class ServerUpdate
{
	/// <summary>The update link (<c>href</c>), or <see langword="null"/>.</summary>
	[JsonPropertyName("href")]
	public string? Href { get; init; }

	/// <summary>Whether a newer version is available (<c>new_version</c>).</summary>
	[JsonPropertyName("new_version")]
	public bool? NewVersion { get; init; }

	/// <summary>Whether a restart is needed to apply an update (<c>restart</c>).</summary>
	[JsonPropertyName("restart")]
	public bool? Restart { get; init; }
}
