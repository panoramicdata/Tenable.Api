using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>A security profile: the checker and attack type options applied to a set of directories.</summary>
public sealed class Profile
{
	/// <summary>The ID of the security profile (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The name of the security profile (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>Deprecated. Security profiles are no longer soft-deleted, so this property has no effect (<c>deleted</c>).</summary>
	[JsonPropertyName("deleted")]
	public bool? Deleted { get; init; }

	/// <summary>Deprecated. To customize a security profile for a specific directory, set <c>directoryId</c> on its checker or attack type options (<c>directories</c>).</summary>
	[JsonPropertyName("directories")]
	public IReadOnlyList<int> Directories { get; init; } = [];

	/// <summary>Whether the security profile has pending changes that have not been committed (<c>dirty</c>).</summary>
	[JsonPropertyName("dirty")]
	public bool? Dirty { get; init; }

	/// <summary>Whether changes to the security profile have ever been committed (<c>hasEverBeenCommitted</c>).</summary>
	[JsonPropertyName("hasEverBeenCommitted")]
	public bool? HasEverBeenCommitted { get; init; }
}
