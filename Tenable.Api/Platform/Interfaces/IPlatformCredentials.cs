using Refit;
using Tenable.Api.Platform.Models.Credentials;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>Managed credentials, which scans use to sign in to targets (<c>credentials</c>).</summary>
/// <remarks>
/// Needs a permission on the credential (Can Use [32] to read, Can Edit [64] to change), or the matching
/// <c>VM.VM_SCAN.VM_SCAN_MANAGED_CREDENTIAL</c> or <c>WAS.SCAN_CREDENTIAL</c> privilege.
/// </remarks>
public interface IPlatformCredentials
{
	/// <summary>Lists the managed credentials the caller can use (<c>GET credentials</c>).</summary>
	/// <param name="options">Filters, paging and sort, or <see langword="null"/> for the first 50.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>One page of credentials; credentials stored in scans or policies are not listed.</returns>
	[Get("credentials")]
	Task<ManagedCredentialPage> ListAsync([Query] CredentialListOptions? options, CancellationToken cancellationToken);

	/// <summary>Creates a managed credential (<c>POST credentials</c>).</summary>
	/// <param name="request">The credential.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new credential's UUID.</returns>
	[Post("credentials")]
	Task<CredentialChangeResult> CreateAsync([Body] CredentialCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a managed credential with its settings and grants (<c>GET credentials/{uuid}</c>).</summary>
	/// <param name="uuid">The credential UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The credential; secret settings are masked.</returns>
	[Get("credentials/{uuid}")]
	Task<ManagedCredentialDetails> GetAsync(string uuid, CancellationToken cancellationToken);

	/// <summary>Updates a managed credential (<c>PUT credentials/{uuid}</c>).</summary>
	/// <param name="uuid">The credential UUID.</param>
	/// <param name="request">The new values.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Whether the credential was updated.</returns>
	[Put("credentials/{uuid}")]
	Task<CredentialChangeResult> UpdateAsync(string uuid, [Body] CredentialUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a managed credential, removing it from every scan that uses it (<c>DELETE credentials/{uuid}</c>).</summary>
	/// <param name="uuid">The credential UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>Whether the credential was deleted.</returns>
	[Delete("credentials/{uuid}")]
	Task<CredentialChangeResult> DeleteAsync(string uuid, CancellationToken cancellationToken);

	/// <summary>Uploads a file for a managed credential, such as a private key (<c>POST credentials/files</c>, multipart).</summary>
	/// <param name="fileType">The kind of file, which Tenable validates.</param>
	/// <param name="request">The file.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The name the file is stored under.</returns>
	[Post("credentials/files")]
	Task<CredentialFileUpload> UploadFileAsync([AliasAs("fileType")] CredentialFileType fileType, [Body] CredentialFileUploadRequest request, CancellationToken cancellationToken);

	/// <summary>Lists the credential types managed credentials support, with their settings (<c>GET credentials/types</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The types, by category.</returns>
	[Get("credentials/types")]
	Task<CredentialTypeList> ListTypesAsync(CancellationToken cancellationToken);
}
