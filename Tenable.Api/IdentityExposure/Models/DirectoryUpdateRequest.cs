using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Changes a directory (<c>PATCH api/infrastructures/{infrastructureId}/directories/{id}</c>); <see langword="null"/> properties are left unchanged.</summary>
public sealed class DirectoryUpdateRequest : DirectoryConnection
{
	/// <summary>The name of the directory (domain) (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The IP address or hostname of the domain's primary domain controller (<c>ip</c>).</summary>
	[JsonPropertyName("ip")]
	public string? Ip { get; init; }

	/// <summary>The fully qualified domain name (FQDN) of the domain (<c>dns</c>).</summary>
	[JsonPropertyName("dns")]
	public string? Dns { get; init; }

	/// <summary>The ID of the relay that connects to the domain controller. Required in SaaS deployments (<c>relayId</c>).</summary>
	[JsonPropertyName("relayId")]
	public int? RelayId { get; init; }
}
