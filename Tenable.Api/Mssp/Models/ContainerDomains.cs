using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The domains of one container.</summary>
public sealed class ContainerDomains
{
	/// <summary>The UUID of the container (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public Guid? ContainerUuid { get; init; }

	/// <summary>The container's domains (<c>domains</c>).</summary>
	[JsonPropertyName("domains")]
	public IReadOnlyList<string> Domains { get; init; } = [];

	/// <summary>The status of the operation or lookup (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }
}
