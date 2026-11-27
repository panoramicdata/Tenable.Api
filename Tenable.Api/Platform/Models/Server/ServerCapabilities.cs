using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Server;

/// <summary>The features available to the container.</summary>
public sealed class ServerCapabilities
{
	/// <summary>The level of multi-user support (<c>multi_user</c>), such as <c>full</c>.</summary>
	[JsonPropertyName("multi_user")]
	public string? MultiUser { get; init; }

	/// <summary>Whether the container supports several scanners (<c>multi_scanner</c>).</summary>
	[JsonPropertyName("multi_scanner")]
	public bool? MultiScanner { get; init; }

	/// <summary>Whether the container can email reports (<c>report_email_config</c>).</summary>
	[JsonPropertyName("report_email_config")]
	public bool? ReportEmailConfig { get; init; }

	/// <summary>The two-factor authentication methods available (<c>two_factor</c>).</summary>
	[JsonPropertyName("two_factor")]
	public ServerTwoFactorMethods? TwoFactor { get; init; }
}
