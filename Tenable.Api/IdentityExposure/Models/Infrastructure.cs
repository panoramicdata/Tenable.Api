using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An infrastructure: an Active Directory forest and the account Identity Exposure reads it with.</summary>
public sealed class Infrastructure
{
	/// <summary>The ID of the infrastructure (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The name of the infrastructure (forest) (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The service account that Tenable Identity Exposure uses to connect to the forest's directories (<c>login</c>).</summary>
	[JsonPropertyName("login")]
	public string? Login { get; init; }

	/// <summary>The IDs of the directories (domains) in the infrastructure (<c>directories</c>).</summary>
	[JsonPropertyName("directories")]
	public IReadOnlyList<int> Directories { get; init; } = [];
}
