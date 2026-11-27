using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>The progress of a bulk scanner change.</summary>
public sealed class ScannerRequestStatus
{
	/// <summary>The request ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public string? ContainerUuid { get; init; }

	/// <summary>The kind of change (<c>type</c>), such as <c>service-scanner-bulk-operation</c>.</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The status (<c>status</c>), such as <c>completed</c>.</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>When the request was made (<c>created</c>).</summary>
	[JsonPropertyName("created")]
	public DateTimeOffset? Created { get; init; }

	/// <summary>When the request last changed (<c>modified</c>).</summary>
	[JsonPropertyName("modified")]
	public DateTimeOffset? Modified { get; init; }

	/// <summary>When the status stops being kept (<c>expiration</c>).</summary>
	[JsonPropertyName("expiration")]
	public DateTimeOffset? Expiration { get; init; }
}
