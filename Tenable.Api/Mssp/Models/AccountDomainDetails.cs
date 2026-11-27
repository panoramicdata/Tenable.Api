using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The domains of a customer account, with their details.</summary>
public sealed class AccountDomainDetails
{
	/// <summary>The UUID of the account (<c>container_uuid</c>).</summary>
	[JsonPropertyName("container_uuid")]
	public Guid? ContainerUuid { get; init; }

	/// <summary>The domains (<c>domains</c>).</summary>
	[JsonPropertyName("domains")]
	public IReadOnlyList<DomainDetail> Domains { get; init; } = [];
}
