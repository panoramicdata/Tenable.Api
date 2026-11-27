using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Downloads.Models;

/// <summary>
/// The releases of a Tenable download page: the latest files, and every release by name (such as
/// <c>Nessus - 10.8.3</c>), each with its files.
/// </summary>
public sealed class DownloadReleases
{
	/// <summary>The latest files, by release name (<c>latest</c>).</summary>
	[JsonPropertyName("latest")]
	public IReadOnlyDictionary<string, IReadOnlyList<DownloadFile>> Latest { get; init; } = new Dictionary<string, IReadOnlyList<DownloadFile>>();

	/// <summary>
	/// Every other release, by name, as Tenable sent it: each value is a JSON array of files. <see cref="ByName"/> reads them.
	/// </summary>
	[JsonExtensionData]
	public IDictionary<string, JsonElement>? Other { get; init; }

	/// <summary>Reads every release other than <see cref="Latest"/>, by name, with its files.</summary>
	/// <returns>The releases, empty when there are none.</returns>
	public IReadOnlyDictionary<string, IReadOnlyList<DownloadFile>> ByName()
		=> (Other ?? new Dictionary<string, JsonElement>()).ToDictionary(
			release => release.Key,
			release => release.Value.Deserialize<IReadOnlyList<DownloadFile>>(TenableJson.Options) ?? []);
}
