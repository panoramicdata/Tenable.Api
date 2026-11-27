using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>A scanner group, which spreads scans across its scanners.</summary>
public sealed class ScannerGroup : ScannerGroupBase
{
	/// <summary>When the group was created (<c>creation_date</c>).</summary>
	[JsonPropertyName("creation_date")]
	public DateTimeOffset? CreationDate { get; init; }

	/// <summary>When the group was last changed (<c>last_modification_date</c>).</summary>
	[JsonPropertyName("last_modification_date")]
	public DateTimeOffset? LastModificationDate { get; init; }

	/// <summary>The owner (<c>owner</c>).</summary>
	[JsonPropertyName("owner")]
	public string? Owner { get; init; }

	/// <summary>The owner's ID (<c>owner_id</c>).</summary>
	[JsonPropertyName("owner_id")]
	public int? OwnerId { get; init; }

	/// <summary>The owner's user name (<c>owner_name</c>).</summary>
	[JsonPropertyName("owner_name")]
	public string? OwnerName { get; init; }

	/// <summary>How many scans use the group (<c>scan_count</c>).</summary>
	[JsonPropertyName("scan_count")]
	public int? ScanCount { get; init; }

	/// <summary>How many scanners the group has (<c>scanner_count</c>).</summary>
	[JsonPropertyName("scanner_count")]
	public int? ScannerCount { get; init; }

	/// <summary>The group's token (<c>token</c>).</summary>
	[JsonPropertyName("token")]
	public string? Token { get; init; }

	/// <summary>The group's flag (<c>flag</c>).</summary>
	[JsonPropertyName("flag")]
	public string? Flag { get; init; }

	/// <summary>The scanner ID that stands for the group in scans (<c>scanner_id</c>).</summary>
	[JsonPropertyName("scanner_id")]
	public int? ScannerId { get; init; }

	/// <summary>The scanner UUID that stands for the group in scans (<c>scanner_uuid</c>).</summary>
	[JsonPropertyName("scanner_uuid")]
	public string? ScannerUuid { get; init; }
}
