using System.Text.Json.Serialization;

namespace Tenable.Api.PciAsv.Models;

/// <summary>The base of every PCI ASV list response: the paging and one list of records.</summary>
public abstract class PciAsvPage
{
	/// <summary>The paging of the result set (<c>pagination</c>).</summary>
	[JsonPropertyName("pagination")]
	public PciAsvPagination? Pagination { get; init; }
}
