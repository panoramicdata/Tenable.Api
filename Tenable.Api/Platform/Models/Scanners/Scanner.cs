using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>
/// A Tenable Vulnerability Management scanner, scanner group or cloud scanner pool, as listed (<c>GET scanners</c>,
/// <c>GET scanners/{scanner_id}</c>, and the scanners of a scanner group or network).
/// </summary>
public sealed class Scanner : ScannerBase
{
	/// <summary>When the scanner was created (<c>creation_date</c>), or first linked if it was migrated.</summary>
	[JsonPropertyName("creation_date")]
	public DateTimeOffset? CreationDate { get; init; }

	/// <summary>When the scanner was last changed (<c>last_modification_date</c>).</summary>
	[JsonPropertyName("last_modification_date")]
	public DateTimeOffset? LastModificationDate { get; init; }

	/// <summary>When the scanner last connected (<c>last_connect</c>); <see langword="null"/> if it never has.</summary>
	[JsonPropertyName("last_connect")]
	public DateTimeOffset? LastConnect { get; init; }

	/// <summary>The same as <see cref="LastModificationDate"/> (<c>timestamp</c>).</summary>
	[JsonPropertyName("timestamp")]
	public DateTimeOffset? Timestamp { get; init; }

	/// <summary>The registration code (<c>registration_code</c>). Treat it as a secret.</summary>
	[JsonPropertyName("registration_code")]
	public string? RegistrationCode { get; init; }

	/// <summary>The scanner's licence (<c>license</c>); <see langword="null"/> for most scanners.</summary>
	[JsonPropertyName("license")]
	public ScannerLicense? License { get; init; }

	/// <summary>How many scans the scanner is running (<c>num_scans</c>).</summary>
	[JsonPropertyName("num_scans")]
	public int? NumScans { get; init; }

	/// <summary>How many scans the scanner is running (<c>scan_count</c>).</summary>
	[JsonPropertyName("scan_count")]
	public int? ScanCount { get; init; }

	/// <summary>The owner (<c>owner</c>).</summary>
	[JsonPropertyName("owner")]
	public string? Owner { get; init; }

	/// <summary>The owner's ID (<c>owner_id</c>).</summary>
	[JsonPropertyName("owner_id")]
	public int? OwnerId { get; init; }

	/// <summary>The owner's user name (<c>owner_name</c>).</summary>
	[JsonPropertyName("owner_name")]
	public string? OwnerName { get; init; }

	/// <summary>Where the scanner comes from (<c>source</c>); <c>service</c> when Tenable manages it.</summary>
	[JsonPropertyName("source")]
	public string? Source { get; init; }

	/// <summary>How often, in minutes, an AWS scanner checks in (<c>aws_update_interval</c>).</summary>
	[JsonPropertyName("aws_update_interval")]
	public int? AwsUpdateInterval { get; init; }

	/// <summary>The engine build (<c>engine_build</c>), for a Nessus Network Monitor.</summary>
	[JsonPropertyName("engine_build")]
	public string? EngineBuild { get; init; }

	/// <summary>How often, in seconds, a Nessus Network Monitor reports (<c>report_frequency</c>).</summary>
	[JsonPropertyName("report_frequency")]
	public int? ReportFrequency { get; init; }
}
