using System.Text.Json.Serialization;

namespace Tenable.Api.Downloads.Models;

/// <summary>A file on a Tenable download page.</summary>
public sealed class DownloadFile
{
	/// <summary>The file name (<c>file</c>).</summary>
	[JsonPropertyName("file")]
	public string? File { get; init; }

	/// <summary>The product version (<c>version</c>); not set for signing keys.</summary>
	[JsonPropertyName("version")]
	public string? Version { get; init; }

	/// <summary>The size in bytes (<c>size</c>).</summary>
	[JsonPropertyName("size")]
	public long? Size { get; init; }

	/// <summary>When the file was built, as <c>MM/dd/yyyy</c> (<c>release_date</c>).</summary>
	[JsonPropertyName("release_date")]
	public string? ReleaseDate { get; init; }

	/// <summary>When the version was released, as <c>MM/dd/yyyy</c> (<c>product_release_date</c>).</summary>
	[JsonPropertyName("product_release_date")]
	public string? ProductReleaseDate { get; init; }

	/// <summary>The MD5 hash (<c>md5</c>).</summary>
	[JsonPropertyName("md5")]
	public string? Md5 { get; init; }

	/// <summary>The SHA-256 hash (<c>sha256</c>).</summary>
	[JsonPropertyName("sha256")]
	public string? Sha256 { get; init; }

	/// <summary>The download URL (<c>file_url</c>).</summary>
	[JsonPropertyName("file_url")]
	public string? FileUrl { get; init; }

	/// <summary>Whether downloading needs the bearer token (<c>requires_auth</c>).</summary>
	[JsonPropertyName("requires_auth")]
	public bool? RequiresAuthentication { get; init; }
}
