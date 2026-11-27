using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>A bulk scanner change Tenable has accepted and will make in the background.</summary>
public sealed class BulkRequestAccepted
{
	/// <summary>Tenable's message (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }

	/// <summary>The ID to follow the change by, with <see cref="Interfaces.IPlatformScannerProfiles.GetRequestStatusAsync"/> (<c>request_status_id</c>).</summary>
	[JsonPropertyName("request_status_id")]
	public Guid? RequestStatusId { get; init; }
}
