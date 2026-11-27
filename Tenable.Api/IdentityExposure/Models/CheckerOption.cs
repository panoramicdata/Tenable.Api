using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An option of a checker in a security profile.</summary>
public sealed class CheckerOption : ProfileOption
{
	/// <summary>The ID of the checker that the option belongs to (<c>checkerId</c>).</summary>
	[JsonPropertyName("checkerId")]
	public int? CheckerId { get; init; }
}
