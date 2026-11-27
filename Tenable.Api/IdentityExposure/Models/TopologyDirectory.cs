using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A domain in the topology.</summary>
public sealed class TopologyDirectory
{
	/// <summary>The identifier of the domain in the topology, which the <c>from</c> and <c>to</c> properties of a trust refer to (<c>uid</c>).</summary>
	[JsonPropertyName("uid")]
	public string? Uid { get; init; }

	/// <summary>The name of the domain (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>Whether Tenable Identity Exposure monitors the domain. A domain known only through a trust relationship returns <see langword="false"/> (<c>known</c>).</summary>
	[JsonPropertyName("known")]
	public bool? Known { get; init; }

	/// <summary>The ID of the directory (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }
}
