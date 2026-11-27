using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Which attack types are enabled on which directories.</summary>
public sealed class AttackTypeConfiguration
{
	/// <summary>The version of the attack type configuration (<c>version</c>).</summary>
	[JsonPropertyName("version")]
	public int? Version { get; init; }

	/// <summary>The pairs of attack type and directory that make up the configuration (<c>configuration</c>).</summary>
	[JsonPropertyName("configuration")]
	public IReadOnlyList<AttackTypeConfigurationEntry> Configuration { get; init; } = [];

	/// <summary>The permissions of the current user on the attack type configuration (<c>permissions</c>).</summary>
	[JsonPropertyName("permissions")]
	public AttackTypeConfigurationPermissions? Permissions { get; init; }
}
