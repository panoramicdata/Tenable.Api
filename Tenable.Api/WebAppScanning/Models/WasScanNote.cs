using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A note a Web App Scanning scan recorded.</summary>
public sealed class WasScanNote
{
	/// <summary>The UUID of the note (<c>scan_note_id</c>).</summary>
	[JsonPropertyName("scan_note_id")]
	public Guid? ScanNoteId { get; init; }

	/// <summary>The UUID of the scan (<c>scan_id</c>).</summary>
	[JsonPropertyName("scan_id")]
	public Guid? ScanId { get; init; }

	/// <summary>When the note was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>The severity, from <c>info</c> to <c>critical</c> (<c>severity</c>).</summary>
	[JsonPropertyName("severity")]
	public string? Severity { get; init; }

	/// <summary>The title (<c>title</c>).</summary>
	[JsonPropertyName("title")]
	public string? Title { get; init; }

	/// <summary>The message (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }
}
