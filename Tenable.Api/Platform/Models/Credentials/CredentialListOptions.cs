using Refit;
using Tenable.Api.Platform.Models.Paging;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>
/// The filters, paging and sort of <c>GET credentials</c>. Filters work on <c>name</c> only, with <c>eq</c>, <c>neq</c> or
/// <c>match</c> (such as <c>name:match:windows</c>); the filter type is <c>AND</c> or <c>OR</c>. The limit is 1 to 300
/// (default 50).
/// </summary>
public sealed class CredentialListOptions : PlatformFilteredListOptions
{
	/// <summary>Only credentials used by scans owned by this user UUID (<c>referrer_owner_uuid</c>).</summary>
	[AliasAs("referrer_owner_uuid")]
	public string? ReferrerOwnerUuid { get; init; }
}
