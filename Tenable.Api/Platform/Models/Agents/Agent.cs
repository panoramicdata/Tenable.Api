using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Agents;

/// <summary>
/// A Tenable Agent. Lists return the summary; getting one agent adds <see cref="RemoteSettings"/>,
/// <see cref="RestartPending"/> and <see cref="HealthEvents"/>.
/// </summary>
public sealed partial class Agent
{
	/// <summary>The agent ID (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int? Id { get; init; }

	/// <summary>The agent UUID (<c>uuid</c>), which matches the ID of the asset it is installed on.</summary>
	[JsonPropertyName("uuid")]
	public string? Uuid { get; init; }

	/// <summary>The agent name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The platform (<c>platform</c>), such as <c>WINDOWS</c>, <c>LINUX</c> or <c>DARWIN</c>.</summary>
	[JsonPropertyName("platform")]
	public string? Platform { get; init; }

	/// <summary>The agent software distribution (<c>distro</c>), such as <c>win-x86-64</c>.</summary>
	[JsonPropertyName("distro")]
	public string? Distro { get; init; }

	/// <summary>The IP address (<c>ip</c>).</summary>
	[JsonPropertyName("ip")]
	public string? Ip { get; init; }

	/// <summary>When the agent last scanned its asset (<c>last_scanned</c>, epoch seconds).</summary>
	[JsonPropertyName("last_scanned")]
	public DateTimeOffset? LastScanned { get; init; }

	/// <summary>The plugin set loaded (<c>plugin_feed_id</c>).</summary>
	[JsonPropertyName("plugin_feed_id")]
	public string? PluginFeedId { get; init; }

	/// <summary>The agent build (<c>core_build</c>).</summary>
	[JsonPropertyName("core_build")]
	public string? CoreBuild { get; init; }

	/// <summary>The agent version (<c>core_version</c>).</summary>
	[JsonPropertyName("core_version")]
	public string? CoreVersion { get; init; }

	/// <summary>When the agent was linked (<c>linked_on</c>, epoch seconds).</summary>
	[JsonPropertyName("linked_on")]
	public DateTimeOffset? LinkedOn { get; init; }

	/// <summary>When the agent last connected (<c>last_connect</c>, epoch seconds).</summary>
	[JsonPropertyName("last_connect")]
	public DateTimeOffset? LastConnect { get; init; }

	/// <summary>The connection status (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public AgentStatus? Status { get; init; }

	/// <summary>The agent groups the agent belongs to (<c>groups</c>).</summary>
	[JsonPropertyName("groups")]
	public IReadOnlyList<AgentGroupSummary> Groups { get; init; } = [];

	/// <summary>The public IPv4 address of the agent's AWS instance (<c>aws_public_ipv4</c>).</summary>
	[JsonPropertyName("aws_public_ipv4")]
	public string? AwsPublicIpv4 { get; init; }

	/// <summary>The public host name of the agent's AWS instance (<c>aws_public_hostname</c>).</summary>
	[JsonPropertyName("aws_public_hostname")]
	public string? AwsPublicHostname { get; init; }

	/// <summary>The ID of the agent's AWS instance (<c>aws_instance_id</c>).</summary>
	[JsonPropertyName("aws_instance_id")]
	public string? AwsInstanceId { get; init; }

	/// <summary>The AWS account that created the instance (<c>aws_account_id</c>); only for Amazon EC2 instances.</summary>
	[JsonPropertyName("aws_account_id")]
	public string? AwsAccountId { get; init; }

	/// <summary>Whether the agent supports remote logs (<c>supports_remote_logs</c>).</summary>
	[JsonPropertyName("supports_remote_logs")]
	public bool? SupportsRemoteLogs { get; init; }

	/// <summary>Whether the agent supports remote settings (<c>supports_remote_settings</c>).</summary>
	[JsonPropertyName("supports_remote_settings")]
	public bool? SupportsRemoteSettings { get; init; }

	/// <summary>The UUID of the agent's network (<c>network_uuid</c>).</summary>
	[JsonPropertyName("network_uuid")]
	public string? NetworkUuid { get; init; }

	/// <summary>The name of the agent's network (<c>network_name</c>).</summary>
	[JsonPropertyName("network_name")]
	public string? NetworkName { get; init; }

	/// <summary>The UUID of the agent's profile (<c>profile_uuid</c>).</summary>
	[JsonPropertyName("profile_uuid")]
	public string? ProfileUuid { get; init; }

	/// <summary>The name of the agent's profile (<c>profile_name</c>).</summary>
	[JsonPropertyName("profile_name")]
	public string? ProfileName { get; init; }

	/// <summary>The UUID of the asset the agent is linked to (<c>asset_uuid</c>).</summary>
	[JsonPropertyName("asset_uuid")]
	public string? AssetUuid { get; init; }
}
