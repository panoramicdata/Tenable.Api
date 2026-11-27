using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>A directive queued for a scanner.</summary>
/// <remarks><see cref="Created"/> and <see cref="Modified"/> are Unix milliseconds, so they are kept as numbers.</remarks>
public sealed class ScannerDirectiveResult
{
	/// <summary>The directive ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The directive UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>The scanner's UUID (<c>sensor_uuid</c>).</summary>
	[JsonPropertyName("sensor_uuid")]
	public string? SensorUuid { get; init; }

	/// <summary>The UUID of the user who sent it (<c>owner_uuid</c>).</summary>
	[JsonPropertyName("owner_uuid")]
	public string? OwnerUuid { get; init; }

	/// <summary>The kind of directive (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>
	/// The directive's status (<c>status</c>): <c>pending</c>, <c>running</c>, <c>completed</c>, <c>failed</c> or <c>canceled</c>.
	/// </summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>When it was sent (<c>created</c>), in Unix milliseconds.</summary>
	[JsonPropertyName("created")]
	public long? Created { get; init; }

	/// <summary>When it last changed (<c>modified</c>), in Unix milliseconds.</summary>
	[JsonPropertyName("modified")]
	public long? Modified { get; init; }

	/// <summary>The size of its results (<c>results_blob_size</c>).</summary>
	[JsonPropertyName("results_blob_size")]
	public long? ResultsBlobSize { get; init; }

	/// <summary>The directive's options (<c>options</c>).</summary>
	[JsonPropertyName("options")]
	public ScannerDirectiveOptions? Options { get; init; }

	/// <summary>How long, in seconds, the directive is kept (<c>ttl</c>).</summary>
	[JsonPropertyName("ttl")]
	public int? Ttl { get; init; }
}
