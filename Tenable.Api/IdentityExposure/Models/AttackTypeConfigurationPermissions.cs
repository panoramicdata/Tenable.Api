using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>What the current user may do with the attack type configuration.</summary>
public sealed class AttackTypeConfigurationPermissions
{
	/// <summary>Whether the current user can edit the attack type configuration (<c>canEdit</c>).</summary>
	[JsonPropertyName("canEdit")]
	public bool? CanEdit { get; init; }
}
