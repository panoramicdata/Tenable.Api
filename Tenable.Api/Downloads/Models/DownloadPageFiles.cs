using System.Text.Json.Serialization;

namespace Tenable.Api.Downloads.Models;

/// <summary>The files of a Tenable download page (<c>GET pages/{slug}</c>).</summary>
public sealed class DownloadPageFiles
{
	/// <summary>The product releases (<c>releases</c>).</summary>
	[JsonPropertyName("releases")]
	public DownloadReleases? Releases { get; init; }

	/// <summary>The keys that sign the files (<c>signing_keys</c>).</summary>
	[JsonPropertyName("signing_keys")]
	public IReadOnlyList<DownloadFile> SigningKeys { get; init; } = [];
}
