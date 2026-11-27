using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>One change to a child container.</summary>
public sealed class ChildContainerChange
{
	/// <summary>The UUID of the customer account (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public Guid? Uuid { get; init; }

	/// <summary>The UUID of the child container (<c>child_container_uuid</c>).</summary>
	[JsonPropertyName("child_container_uuid")]
	public Guid? ChildContainerUuid { get; init; }

	/// <summary>Who made the change (<c>user_name</c>).</summary>
	[JsonPropertyName("user_name")]
	public string? UserName { get; init; }

	/// <summary>The value before the change (<c>old_value</c>).</summary>
	[JsonPropertyName("old_value")]
	public string? OldValue { get; init; }

	/// <summary>The new value (<c>new_value</c>).</summary>
	[JsonPropertyName("new_value")]
	public string? NewValue { get; init; }

	/// <summary>The value the property was changed to (<c>updated_value</c>).</summary>
	[JsonPropertyName("updated_value")]
	public string? UpdatedValue { get; init; }

	/// <summary>When the change was made (<c>created</c>).</summary>
	[JsonPropertyName("created")]
	public DateTimeOffset? Created { get; init; }
}
