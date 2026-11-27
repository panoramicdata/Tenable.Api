using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The domains of every child container.</summary>
/// <remarks>
/// Tenable's definition documents both <c>domains_list</c> and <c>domain_list</c>; its example uses <c>domain_list</c>.
/// </remarks>
public sealed class ContainerDomainList
{
	/// <summary>The domains of each container (<c>domain_list</c>).</summary>
	[JsonPropertyName("domain_list")]
	public IReadOnlyList<ContainerDomains> DomainList { get; init; } = [];

	/// <summary>The domains of each container, under the other documented name (<c>domains_list</c>).</summary>
	[JsonPropertyName("domains_list")]
	public IReadOnlyList<ContainerDomains> DomainsList { get; init; } = [];
}
