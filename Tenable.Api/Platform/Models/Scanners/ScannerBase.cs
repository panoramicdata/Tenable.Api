using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Scanners;

/// <summary>The fields shared by a scanner as listed and as returned by an update.</summary>
public abstract class ScannerBase
{
	/// <summary>The scanner ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The scanner UUID (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The scanner name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>
	/// The scanner type (<c>type</c>), such as <c>local</c> (cloud scanner), <c>remote</c> (linked Nessus scanner),
	/// <c>managed</c> or <c>managed_pvs</c>.
	/// </summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>Whether the scanner is <c>on</c> or <c>off</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>The linking key (<c>key</c>). Treat it as a secret.</summary>
	[JsonPropertyName("key")]
	public string? Key { get; init; }

	/// <summary>Whether the scanner is linked (<c>linked</c>): <c>1</c> linked, <c>0</c> unlinked.</summary>
	[JsonPropertyName("linked")]
	public int? Linked { get; init; }

	/// <summary>Whether the scanner is shared (<c>shared</c>): <c>1</c> shared, <c>0</c> not.</summary>
	[JsonPropertyName("shared")]
	public int? Shared { get; init; }

	/// <summary>The current user's permissions on the scanner (<c>user_permissions</c>), such as <c>16</c> (can use).</summary>
	[JsonPropertyName("user_permissions")]
	public int? UserPermissions { get; init; }

	/// <summary>The owner's UUID (<c>owner_uuid</c>).</summary>
	[JsonPropertyName("owner_uuid")]
	public string? OwnerUuid { get; init; }

	/// <summary>The network the scanner belongs to (<c>network_name</c>); <c>Default</c> unless assigned.</summary>
	[JsonPropertyName("network_name")]
	public string? NetworkName { get; init; }

	/// <summary>The UUID of the scanner's profile (<c>profile_uuid</c>); all zeros for the default profile.</summary>
	[JsonPropertyName("profile_uuid")]
	public string? ProfileUuid { get; init; }

	/// <summary>The name of the scanner's profile (<c>profile_name</c>).</summary>
	[JsonPropertyName("profile_name")]
	public string? ProfileName { get; init; }

	/// <summary>The UUID of the Nessus installation (<c>remote_uuid</c>).</summary>
	[JsonPropertyName("remote_uuid")]
	public string? RemoteUuid { get; init; }

	/// <summary>The operating system platform (<c>platform</c>), such as <c>LINUX</c>.</summary>
	[JsonPropertyName("platform")]
	public string? Platform { get; init; }

	/// <summary>The operating system distribution (<c>distro</c>), such as <c>es8-x86-64</c>.</summary>
	[JsonPropertyName("distro")]
	public string? Distro { get; init; }

	/// <summary>The scanner software version (<c>ui_version</c>).</summary>
	[JsonPropertyName("ui_version")]
	public string? UiVersion { get; init; }

	/// <summary>The scanner software build (<c>ui_build</c>).</summary>
	[JsonPropertyName("ui_build")]
	public string? UiBuild { get; init; }

	/// <summary>The scan engine version (<c>engine_version</c>).</summary>
	[JsonPropertyName("engine_version")]
	public string? EngineVersion { get; init; }

	/// <summary>The plugin set loaded (<c>loaded_plugin_set</c>), such as <c>202506110237</c>.</summary>
	[JsonPropertyName("loaded_plugin_set")]
	public string? LoadedPluginSet { get; init; }

	/// <summary>The scanner's IP addresses (<c>ip_addresses</c>).</summary>
	[JsonPropertyName("ip_addresses")]
	public IReadOnlyList<string> IpAddresses { get; init; } = [];

	/// <summary>The scanner's host name (<c>hostname</c>).</summary>
	[JsonPropertyName("hostname")]
	public string? Hostname { get; init; }

	/// <summary>Whether this entry is a scanner group (<c>group</c>).</summary>
	[JsonPropertyName("group")]
	public bool? Group { get; init; }

	/// <summary>Whether this entry is a Tenable cloud scanner pool (<c>pool</c>).</summary>
	[JsonPropertyName("pool")]
	public bool? Pool { get; init; }

	/// <summary>The scanner groups the scanner belongs to (<c>groups</c>).</summary>
	[JsonPropertyName("groups")]
	public IReadOnlyList<ScannerGroupMembership> Groups { get; init; } = [];

	/// <summary>Whether the scanner can send its logs (<c>supports_remote_logs</c>).</summary>
	[JsonPropertyName("supports_remote_logs")]
	public bool? SupportsRemoteLogs { get; init; }

	/// <summary>Whether the scanner's settings can be changed remotely (<c>supports_remote_settings</c>).</summary>
	[JsonPropertyName("supports_remote_settings")]
	public bool? SupportsRemoteSettings { get; init; }

	/// <summary>Whether the scanner can scan web applications (<c>supports_webapp</c>).</summary>
	[JsonPropertyName("supports_webapp")]
	public bool? SupportsWebapp { get; init; }

	/// <summary>The settings that can be changed remotely (<c>remote_settings</c>).</summary>
	[JsonPropertyName("remote_settings")]
	public IReadOnlyList<RemoteSetting> RemoteSettings { get; init; } = [];

	/// <summary>The scanner's settings (<c>settings</c>), whose shape Tenable does not document.</summary>
	[JsonPropertyName("settings")]
	public JsonElement? Settings { get; init; }
}
