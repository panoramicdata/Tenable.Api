using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>Changes to a scanner (<c>PUT scanners/{scanner_id}</c>); fields left <see langword="null"/> are not sent.</summary>
public sealed class ScannerUpdateRequest
{
	/// <summary>The new name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary><c>1</c> to force a plugin update (<c>force_plugin_update</c>).</summary>
	[JsonPropertyName("force_plugin_update")]
	public int? ForcePluginUpdate { get; init; }

	/// <summary><c>1</c> to force a software update (<c>force_ui_update</c>).</summary>
	[JsonPropertyName("force_ui_update")]
	public int? ForceUiUpdate { get; init; }

	/// <summary>
	/// <c>1</c> to reboot the scanner and install the latest software (<c>finish_update</c>), when automatic updates are off.
	/// </summary>
	[JsonPropertyName("finish_update")]
	public int? FinishUpdate { get; init; }

	/// <summary>The registration code (<c>registration_code</c>).</summary>
	[JsonPropertyName("registration_code")]
	public string? RegistrationCode { get; init; }

	/// <summary>How often, in minutes, an AWS scanner checks in (<c>aws_update_interval</c>).</summary>
	[JsonPropertyName("aws_update_interval")]
	public int? AwsUpdateInterval { get; init; }
}
