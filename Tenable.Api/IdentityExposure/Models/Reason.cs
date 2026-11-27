using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A reason a checker flags an AD object as deviant.</summary>
public sealed class Reason
{
	/// <summary>The ID of the reason (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The code name of the reason, for example <c>R-DONT-EXPIRE-SET</c> (<c>codename</c>).</summary>
	[JsonPropertyName("codename")]
	public string? Codename { get; init; }

	/// <summary>The localized name of the reason (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The localized description of the reason (<c>description</c>).</summary>
	[JsonPropertyName("description")]
	public string? Description { get; init; }
}
