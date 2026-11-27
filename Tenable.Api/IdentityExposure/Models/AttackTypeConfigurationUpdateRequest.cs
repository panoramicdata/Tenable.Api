using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Sets which attack types are enabled on which directories (<c>PATCH api/attack-type-configuration</c>).</summary>
public sealed class AttackTypeConfigurationUpdateRequest
{
	/// <summary>The pairs of attack type and directory that make up the configuration (<c>configuration</c>).</summary>
	[JsonPropertyName("configuration")]
	public IReadOnlyList<AttackTypeDirectory>? Configuration { get; init; }
}
