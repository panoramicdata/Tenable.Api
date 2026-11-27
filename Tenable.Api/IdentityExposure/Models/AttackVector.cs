using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>How an attack was carried out: a description template and the values that fill it.</summary>
public sealed class AttackVector
{
	/// <summary>The localized description template of the attack vector (<c>template</c>).</summary>
	[JsonPropertyName("template")]
	public string? Template { get; init; }

	/// <summary>The attribute values for the placeholders in the attack vector template (<c>attributes</c>).</summary>
	[JsonPropertyName("attributes")]
	public IReadOnlyList<AttributeValue> Attributes { get; init; } = [];
}
