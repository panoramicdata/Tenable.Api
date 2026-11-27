using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Changes a security profile (<c>PATCH api/profiles/{id}</c>); <see langword="null"/> properties are left unchanged.</summary>
public sealed class ProfileUpdateRequest
{
	/// <summary>The name of the security profile. The name <c>Tenable</c> is reserved (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>Deprecated. Security profiles are no longer soft-deleted, so this property has no effect (<c>deleted</c>).</summary>
	[JsonPropertyName("deleted")]
	public bool? Deleted { get; init; }

	/// <summary>Deprecated. The API accepts this property but does not apply it. To customize a security profile for a specific directory, set <c>directoryId</c> on its checker or attack type options (<c>directories</c>).</summary>
	[JsonPropertyName("directories")]
	public IReadOnlyList<int>? Directories { get; init; }
}
