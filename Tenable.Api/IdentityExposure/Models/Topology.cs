using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The forests, domains and trust relationships a security profile sees.</summary>
public sealed class Topology
{
	/// <summary>The forests in the topology (<c>infrastructures</c>).</summary>
	[JsonPropertyName("infrastructures")]
	public IReadOnlyList<TopologyInfrastructure> Infrastructures { get; init; } = [];

	/// <summary>The trust relationships between domains (<c>trusts</c>).</summary>
	[JsonPropertyName("trusts")]
	public IReadOnlyList<TopologyTrust> Trusts { get; init; } = [];
}
