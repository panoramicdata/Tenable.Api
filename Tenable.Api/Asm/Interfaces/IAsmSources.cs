using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>
/// ASM sources: the domains, IP ranges, ASNs, TLDs, keywords and cloud integrations that feed assets into the inventory
/// (<c>source/...</c>, <c>sources...</c>).
/// </summary>
/// <remarks>Adding a source starts discovery, which adds assets and can count against the licence.</remarks>
public interface IAsmSources
{
	/// <summary>Lists the sources of the inventory (<c>GET sources</c>).</summary>
	/// <param name="limit">How many sources to return, at least 1.</param>
	/// <param name="options">Paging, sorting and search, or <see langword="null"/> for the defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of sources.</returns>
	[Get("sources")]
	Task<SourceList> ListAsync([AliasAs("limit")] int limit, [Query] SourceListOptions? options, CancellationToken cancellationToken);

	/// <summary>Gets a source with one page of the assets a filter selects from it (<c>POST source/{id}</c>, read-only).</summary>
	/// <param name="id">The source ID.</param>
	/// <param name="limit">How many assets to return, 1 to 10,000.</param>
	/// <param name="options">Paging, sorting and columns, or <see langword="null"/> for the defaults.</param>
	/// <param name="filters">The filters; empty for every asset of the source.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The source and one page of its assets.</returns>
	/// <remarks>The definition gives this body as a bare schema reference (<c>Filters</c>) with no content type; it is sent as a JSON array of filters.</remarks>
	[Post("source/{id}")]
	Task<SourceAssetPage> GetAsync(int id, [AliasAs("limit")] int limit, [Query] AssetPageOptions? options, [Body] IReadOnlyList<AsmFilter> filters, CancellationToken cancellationToken);

	/// <summary>Deletes a source (<c>POST source/{id}/delete</c>).</summary>
	/// <param name="id">The source ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The deleted source's ID.</returns>
	[Post("source/{id}/delete")]
	Task<Source> DeleteAsync(int id, CancellationToken cancellationToken);

	/// <summary>Deletes several sources (<c>POST sources/delete</c>).</summary>
	/// <param name="ids">The source IDs, 1 to 1,000.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The status.</returns>
	[Post("sources/delete")]
	Task<StatusResult> DeleteManyAsync([Body] IReadOnlyList<int> ids, CancellationToken cancellationToken);

	/// <summary>Adds a domain or keyword source (<c>POST source/add</c>).</summary>
	/// <param name="options">Discovery settings, or <see langword="null"/> for the defaults.</param>
	/// <param name="request">The domain name or keyword.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new source.</returns>
	[Post("source/add")]
	Task<Source> AddAsync([Query] SourceAddOptions? options, [Body] SourceAddRequest request, CancellationToken cancellationToken);

	/// <summary>Adds several domain sources (<c>POST sources/add</c>).</summary>
	/// <param name="options">Discovery settings, or <see langword="null"/> for the defaults.</param>
	/// <param name="keywords">The domain names.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The outcome for each domain name.</returns>
	[Post("sources/add")]
	Task<IReadOnlyList<SourceBatchResult>> AddManyAsync([Query] SourceBatchAddOptions? options, [Body] IReadOnlyList<string> keywords, CancellationToken cancellationToken);

	/// <summary>Adds an IP address or range source (<c>POST source/ip/add</c>).</summary>
	/// <param name="request">The IP address or range.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new source.</returns>
	[Post("source/ip/add")]
	Task<Source> AddIpAsync([Body] IpSourceAddRequest request, CancellationToken cancellationToken);

	/// <summary>Adds up to 100 IP address or range sources (<c>POST sources/ip/add</c>).</summary>
	/// <param name="ips">The IP addresses or ranges.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The outcome for each address or range.</returns>
	[Post("sources/ip/add")]
	Task<IReadOnlyList<SourceBatchResult>> AddIpsAsync([Body] IReadOnlyList<string> ips, CancellationToken cancellationToken);

	/// <summary>Adds an autonomous system source (<c>POST source/asn/add</c>).</summary>
	/// <param name="request">The AS number.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new source.</returns>
	[Post("source/asn/add")]
	Task<Source> AddAsnAsync([Body] AsnSourceAddRequest request, CancellationToken cancellationToken);

	/// <summary>Adds a top-level domain source (<c>POST source/tld/add</c>).</summary>
	/// <param name="request">The top-level domain.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new source.</returns>
	[Post("source/tld/add")]
	Task<Source> AddTldAsync([Body] TldSourceAddRequest request, CancellationToken cancellationToken);

	/// <summary>Adds an AWS source from an AWS key of the business (<c>POST source/aws/add</c>).</summary>
	/// <param name="request">The key and the source name.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new source.</returns>
	[Post("source/aws/add")]
	Task<Source> AddAwsAsync([Body] AwsSourceAddRequest request, CancellationToken cancellationToken);

	/// <summary>Adds an Azure source from an Azure key of the business (<c>POST source/azure/add</c>).</summary>
	/// <param name="request">The key.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new source.</returns>
	[Post("source/azure/add")]
	Task<Source> AddAzureAsync([Body] SourceKeyRequest request, CancellationToken cancellationToken);

	/// <summary>Adds one zone of a Cloudflare key of the business as a source (<c>POST source/cloudflare/add</c>).</summary>
	/// <param name="request">The key and the zone.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new source.</returns>
	[Post("source/cloudflare/add")]
	Task<Source> AddCloudflareAsync([Body] CloudflareSourceAddRequest request, CancellationToken cancellationToken);

	/// <summary>Adds every zone a Cloudflare key can read as a source (<c>POST sources/cloudflare/add</c>).</summary>
	/// <param name="request">The key.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new sources.</returns>
	[Post("sources/cloudflare/add")]
	Task<IReadOnlyList<Source>> AddCloudflareZonesAsync([Body] SourceKeyRequest request, CancellationToken cancellationToken);
}
