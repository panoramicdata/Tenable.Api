using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A security profile to create or copy (<c>POST api/profiles</c>, <c>POST api/profiles/from/{fromId}</c>).</summary>
public sealed class ProfileCreateRequest
{
	/// <summary>The name of the security profile. The name <c>Tenable</c> is reserved (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>Deprecated. The API accepts this property but does not apply it. To customize a security profile for a specific directory, set <c>directoryId</c> on its checker or attack type options. The property is still required: send an empty array (<c>directories</c>).</summary>
	[JsonPropertyName("directories")]
	public required IReadOnlyList<int> Directories { get; init; }
}
