using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>
/// A Container Security scanner. Creating and updating a scanner return only its identity, version, expiry and token;
/// searches return the rest.
/// </summary>
public sealed class ContainerScanner
{
	/// <summary>The scanner ID (<c>scanner_id</c>).</summary>
	[JsonPropertyName("scanner_id")]
	public string? ScannerId { get; init; }

	/// <summary>The ID of the user who created it (<c>user_id</c>).</summary>
	[JsonPropertyName("user_id")]
	public string? UserId { get; init; }

	/// <summary>The scanner name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The description (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }

	/// <summary>The Kubernetes cluster name (<c>cluster_name</c>), for a deployment assessment scanner.</summary>
	[JsonPropertyName("cluster_name")]
	public string? ClusterName { get; init; }

	/// <summary>The kind of scanner (<c>scanner_type</c>).</summary>
	[JsonPropertyName("scanner_type")]
	public ContainerScannerType? ScannerType { get; init; }

	/// <summary>The scanner's IP address (<c>ip_address</c>).</summary>
	[JsonPropertyName("ip_address")]
	public string? IpAddress { get; init; }

	/// <summary>The platform the scanner runs on (<c>platform</c>), such as <c>LINUX_AMD64</c>.</summary>
	[JsonPropertyName("platform")]
	public string? Platform { get; init; }

	/// <summary>Whether the scanner is <c>online</c> or <c>offline</c> (<c>status</c>).</summary>
	[JsonPropertyName("status")]
	public string? Status { get; init; }

	/// <summary>The connection status (<c>connection_status</c>): <c>Online</c> or <c>Offline</c>.</summary>
	[JsonPropertyName("connection_status")]
	public string? ConnectionStatus { get; init; }

	/// <summary>The scanner version (<c>version</c>).</summary>
	[JsonPropertyName("version")]
	public string? Version { get; init; }

	/// <summary>The scanner's token (<c>token</c>), which it authenticates with. Treat it as a secret.</summary>
	[JsonPropertyName("token")]
	public string? Token { get; init; }

	/// <summary>When the token expires (<c>expiration_date</c>).</summary>
	[JsonPropertyName("expiration_date")]
	public DateTimeOffset? ExpirationDate { get; init; }

	/// <summary>When the scanner was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>When the scanner was last changed (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }

	/// <summary>When the scanner last connected (<c>last_seen</c>).</summary>
	[JsonPropertyName("last_seen")]
	public DateTimeOffset? LastSeen { get; init; }

	/// <summary>Whether the scanner is deleted (<c>deleted</c>).</summary>
	[JsonPropertyName("deleted")]
	public bool? Deleted { get; init; }
}
