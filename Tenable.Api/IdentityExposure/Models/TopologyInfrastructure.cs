using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A forest in the topology.</summary>
public sealed class TopologyInfrastructure
{
	/// <summary>The identifier of the forest in the topology, in the form <c>forest_&lt;name></c> (<c>uid</c>).</summary>
	[JsonPropertyName("uid")]
	public string? Uid { get; init; }

	/// <summary>The name of the forest (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>Whether Tenable Identity Exposure monitors the forest. A forest known only through a trust relationship returns <see langword="false"/> (<c>known</c>).</summary>
	[JsonPropertyName("known")]
	public bool? Known { get; init; }

	/// <summary>The domains in the forest (<c>directories</c>).</summary>
	[JsonPropertyName("directories")]
	public IReadOnlyList<TopologyDirectory> Directories { get; init; } = [];
}
