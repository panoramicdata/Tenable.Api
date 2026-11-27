using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A directory (Active Directory domain) to monitor (<c>POST api/directories</c>).</summary>
public sealed class DirectoryCreateRequest : DirectoryConnection
{
	/// <summary>The ID of the infrastructure (forest) that the directory belongs to (<c>infrastructureId</c>).</summary>
	[JsonPropertyName("infrastructureId")]
	public required int InfrastructureId { get; init; }

	/// <summary>The name of the domain (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The IP address or hostname of the domain's primary domain controller (<c>ip</c>).</summary>
	[JsonPropertyName("ip")]
	public required string Ip { get; init; }

	/// <summary>The fully qualified domain name (FQDN) of the domain (<c>dns</c>).</summary>
	[JsonPropertyName("dns")]
	public required string Dns { get; init; }

	/// <summary>The ID of the relay that connects to the domain controller. Required in SaaS deployments (<c>relayId</c>).</summary>
	[JsonPropertyName("relayId")]
	public int? RelayId { get; init; }
}
