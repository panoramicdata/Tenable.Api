using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Server;

/// <summary>The server version, licence and other properties of the container (<c>GET server/properties</c>).</summary>
public sealed class ServerProperties
{
	/// <summary>The features available to the container (<c>capabilities</c>).</summary>
	[JsonPropertyName("capabilities")]
	public ServerCapabilities? Capabilities { get; init; }

	/// <summary>Whether the container is an enterprise one (<c>enterprise</c>).</summary>
	[JsonPropertyName("enterprise")]
	public bool? Enterprise { get; init; }

	/// <summary>When the container's licence expires (<c>expiration</c>, epoch seconds).</summary>
	[JsonPropertyName("expiration")]
	public DateTimeOffset? Expiration { get; init; }

	/// <summary>The expiration time setting (<c>expiration_time</c>); not a timestamp (the example is 60).</summary>
	[JsonPropertyName("expiration_time")]
	public int? ExpirationTime { get; init; }

	/// <summary>How many minutes of inactivity end a session (<c>idle_timeout</c>), sent as text such as <c>30</c>.</summary>
	[JsonPropertyName("idle_timeout")]
	public string? IdleTimeout { get; init; }

	/// <summary>The licence (<c>license</c>).</summary>
	[JsonPropertyName("license")]
	public ServerLicense? License { get; init; }

	/// <summary>The plugin set loaded (<c>loaded_plugin_set</c>).</summary>
	[JsonPropertyName("loaded_plugin_set")]
	public string? LoadedPluginSet { get; init; }

	/// <summary>
	/// The login banner (<c>login_banner</c>). Documented as a boolean or <see langword="null"/>; read as text so a
	/// banner message also reads.
	/// </summary>
	[JsonPropertyName("login_banner")]
	public string? LoginBanner { get; init; }

	/// <summary>The product type (<c>nessus_type</c>), such as <c>Nessus Cloud</c>.</summary>
	[JsonPropertyName("nessus_type")]
	public string? NessusType { get; init; }

	/// <summary>The user interface version (<c>nessus_ui_version</c>).</summary>
	[JsonPropertyName("nessus_ui_version")]
	public string? NessusUiVersion { get; init; }

	/// <summary>The user interface build (<c>nessus_ui_build</c>).</summary>
	[JsonPropertyName("nessus_ui_build")]
	public string? NessusUiBuild { get; init; }

	/// <summary>Server notifications (<c>notifications</c>).</summary>
	[JsonPropertyName("notifications")]
	public IReadOnlyList<string> Notifications { get; init; } = [];

	/// <summary>The current plugin set (<c>plugin_set</c>).</summary>
	[JsonPropertyName("plugin_set")]
	public string? PluginSet { get; init; }

	/// <summary>When the scanner last booted (<c>scanner_boottime</c>, epoch seconds).</summary>
	[JsonPropertyName("scanner_boottime")]
	public DateTimeOffset? ScannerBootTime { get; init; }

	/// <summary>The server version (<c>server_version</c>).</summary>
	[JsonPropertyName("server_version")]
	public string? ServerVersion { get; init; }

	/// <summary>The server build (<c>server_build</c>).</summary>
	[JsonPropertyName("server_build")]
	public string? ServerBuild { get; init; }

	/// <summary>The server UUID (<c>server_uuid</c>).</summary>
	[JsonPropertyName("server_uuid")]
	public string? ServerUuid { get; init; }

	/// <summary>Software update details (<c>update</c>).</summary>
	[JsonPropertyName("update")]
	public ServerUpdate? Update { get; init; }

	/// <summary>The product analytics configuration (<c>analytics</c>).</summary>
	[JsonPropertyName("analytics")]
	public ServerAnalytics? Analytics { get; init; }

	/// <summary>Whether limits are enabled (<c>limitEnabled</c>).</summary>
	[JsonPropertyName("limitEnabled")]
	public bool? LimitEnabled { get; init; }

	/// <summary>Whether the container is a managed service provider one (<c>msp</c>).</summary>
	[JsonPropertyName("msp")]
	public bool? Msp { get; init; }

	/// <summary>Whether the user interface must reload (<c>force_ui_reload</c>).</summary>
	[JsonPropertyName("force_ui_reload")]
	public bool? ForceUiReload { get; init; }

	/// <summary>The container database version (<c>container_db_version</c>).</summary>
	[JsonPropertyName("container_db_version")]
	public string? ContainerDbVersion { get; init; }

	/// <summary>The region hosting the container (<c>region</c>), such as <c>US East</c>.</summary>
	[JsonPropertyName("region")]
	public string? Region { get; init; }

	/// <summary>The limits that apply during an evaluation (<c>evaluation</c>).</summary>
	[JsonPropertyName("evaluation")]
	public ServerEvaluation? Evaluation { get; init; }

	/// <summary>The CAPTCHA widget of the sign-in page (<c>captchaWidgetId</c>).</summary>
	[JsonPropertyName("captchaWidgetId")]
	public string? CaptchaWidgetId { get; init; }

	/// <summary>The Tenable site hosting the container (<c>site_id</c>), such as <c>us-2b</c>.</summary>
	[JsonPropertyName("site_id")]
	public string? SiteId { get; init; }
}
