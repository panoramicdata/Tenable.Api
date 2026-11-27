using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>The browser a scanner crawls with.</summary>
public sealed class WasBrowserSettings
{
	/// <summary>The screen width, in pixels (<c>screen_width</c>).</summary>
	[JsonPropertyName("screen_width")]
	public int? ScreenWidth { get; init; }

	/// <summary>The screen height, in pixels (<c>screen_height</c>).</summary>
	[JsonPropertyName("screen_height")]
	public int? ScreenHeight { get; init; }

	/// <summary>Whether to ignore images (<c>ignore_images</c>).</summary>
	[JsonPropertyName("ignore_images")]
	public bool? IgnoreImages { get; init; }

	/// <summary>How long to wait for a browser, in milliseconds (<c>job_timeout</c>).</summary>
	[JsonPropertyName("job_timeout")]
	public int? JobTimeout { get; init; }

	/// <summary>Whether DOM page analysis is enabled (<c>analysis</c>).</summary>
	[JsonPropertyName("analysis")]
	public bool? Analysis { get; init; }

	/// <summary>The number of browser instances (<c>pool_size</c>).</summary>
	[JsonPropertyName("pool_size")]
	public int? PoolSize { get; init; }
}
