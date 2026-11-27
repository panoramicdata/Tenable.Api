using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The values of an attribute before and after an event, and now, as JSON text.</summary>
public sealed class AdObjectChangeValues
{
	/// <summary>The value of the attribute before the event, as a JSON-encoded string, or <see langword="null"/> if it had no value (<c>before</c>).</summary>
	[JsonPropertyName("before")]
	public string? Before { get; init; }

	/// <summary>The value of the attribute after the event, as a JSON-encoded string, or <see langword="null"/> if it has no value (<c>after</c>).</summary>
	[JsonPropertyName("after")]
	public string? After { get; init; }

	/// <summary>The current value of the attribute, as a JSON-encoded string, or <see langword="null"/> if it has no value (<c>current</c>).</summary>
	[JsonPropertyName("current")]
	public string? Current { get; init; }
}
