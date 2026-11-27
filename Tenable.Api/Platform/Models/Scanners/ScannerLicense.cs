using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>The licence a scanner reports.</summary>
public sealed class ScannerLicense
{
	/// <summary>The licence type (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>How many hosts it covers (<c>ips</c>).</summary>
	[JsonPropertyName("ips")]
	public int? Ips { get; init; }

	/// <summary>How many agents it covers (<c>agents</c>).</summary>
	[JsonPropertyName("agents")]
	public int? Agents { get; init; }

	/// <summary>How many scanners it covers (<c>scanners</c>).</summary>
	[JsonPropertyName("scanners")]
	public int? Scanners { get; init; }

	/// <summary>How many users it covers (<c>users</c>).</summary>
	[JsonPropertyName("users")]
	public int? Users { get; init; }

	/// <summary>How many licensed scanners are in use (<c>scanners_used</c>).</summary>
	[JsonPropertyName("scanners_used")]
	public int? ScannersUsed { get; init; }

	/// <summary>How many licensed agents are in use (<c>agents_used</c>).</summary>
	[JsonPropertyName("agents_used")]
	public int? AgentsUsed { get; init; }

	/// <summary>Whether enterprise scanning is paused (<c>enterprise_pause</c>).</summary>
	[JsonPropertyName("enterprise_pause")]
	public bool? EnterprisePause { get; init; }

	/// <summary>Whether it is an evaluation licence (<c>evaluation</c>).</summary>
	[JsonPropertyName("evaluation")]
	public bool? Evaluation { get; init; }

	/// <summary>When it expires (<c>expiration_date</c>).</summary>
	[JsonPropertyName("expiration_date")]
	public DateTimeOffset? ExpirationDate { get; init; }

	/// <summary>The other Tenable products licensed (<c>apps</c>).</summary>
	[JsonPropertyName("apps")]
	public ScannerLicenseApps? Apps { get; init; }
}
