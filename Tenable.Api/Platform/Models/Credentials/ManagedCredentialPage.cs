using System.Text.Json.Serialization;
using Tenable.Api.Platform.Models.Paging;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>One page of managed credentials (<c>GET credentials</c>).</summary>
public sealed class ManagedCredentialPage
{
	/// <summary>The credentials (<c>credentials</c>).</summary>
	[JsonPropertyName("credentials")]
	public IReadOnlyList<ManagedCredential> Credentials { get; init; } = [];

	/// <summary>The paging details (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public ListPagination? Pagination { get; init; }
}
