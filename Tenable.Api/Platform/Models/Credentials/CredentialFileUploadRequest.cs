using System.Text.Json.Serialization;
using Tenable.Api.Models;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>A file to upload for a managed credential (<c>POST credentials/files</c>, multipart).</summary>
public sealed class CredentialFileUploadRequest : TenableMultipartRequest
{
	/// <summary>The file (<c>Filedata</c>), such as a private key.</summary>
	[JsonPropertyName("Filedata")]
	public required TenableFile Filedata { get; init; }
}
