using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An option of an attack type in a security profile.</summary>
public sealed class AttackTypeOption : ProfileOption
{
	/// <summary>The ID of the attack type that the option belongs to (<c>attackTypeId</c>).</summary>
	[JsonPropertyName("attackTypeId")]
	public int? AttackTypeId { get; init; }
}
