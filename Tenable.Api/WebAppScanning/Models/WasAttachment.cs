using System.Text.Json.Serialization;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>A file attached to a Web App Scanning vulnerability.</summary>
public sealed class WasAttachment
{
	/// <summary>The UUID of the attachment (<c>attachment_id</c>).</summary>
	[JsonPropertyName("attachment_id")]
	public Guid? AttachmentId { get; init; }

	/// <summary>The name of the file (<c>attachment_name</c>).</summary>
	[JsonPropertyName("attachment_name")]
	public string? AttachmentName { get; init; }

	/// <summary>The media type of the file (<c>file_type</c>).</summary>
	[JsonPropertyName("file_type")]
	public string? FileType { get; init; }

	/// <summary>The MD5 hash of the file (<c>md5</c>).</summary>
	[JsonPropertyName("md5")]
	public string? Md5 { get; init; }

	/// <summary>The size of the file, in bytes (<c>size</c>).</summary>
	[JsonPropertyName("size")]
	public long? Size { get; init; }

	/// <summary>When the file was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }
}
