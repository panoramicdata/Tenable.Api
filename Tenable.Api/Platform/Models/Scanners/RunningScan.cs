using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>A scan running on a scanner.</summary>
public sealed class RunningScan
{
	/// <summary>The scan UUID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The scan ID (<c>scan_id</c>).</summary>
	[JsonPropertyName("scan_id")]
	public int? ScanId { get; init; }

	/// <summary>The scan name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The scan status (<c>status</c>), such as <c>pending</c> or <c>running</c>.</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>The scanner's UUID (<c>scanner_uuid</c>).</summary>
	[JsonPropertyName("scanner_uuid")]
	public string? ScannerUuid { get; init; }

	/// <summary>The owner's user name (<c>user</c>).</summary>
	[JsonPropertyName("user")]
	public string? User { get; init; }

	/// <summary>The owner's UUID (<c>user_uuid</c>).</summary>
	[JsonPropertyName("user_uuid")]
	public string? UserUuid { get; init; }

	/// <summary>When the scan was last changed (<c>last_modification_date</c>).</summary>
	[JsonPropertyName("last_modification_date")]
	public DateTimeOffset? LastModificationDate { get; init; }

	/// <summary>When the scan started (<c>start_time</c>).</summary>
	[JsonPropertyName("start_time")]
	public DateTimeOffset? StartTime { get; init; }

	/// <summary>Whether the scan runs remotely (<c>remote</c>).</summary>
	[JsonPropertyName("remote")]
	public bool? Remote { get; init; }

	/// <summary>The network of the scanner running the scan (<c>network_id</c>).</summary>
	[JsonPropertyName("network_id")]
	public string? NetworkId { get; init; }
}
