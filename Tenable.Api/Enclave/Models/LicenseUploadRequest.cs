using System.Text.Json.Serialization;
using Tenable.Api.Models;

namespace Tenable.Api.Enclave.Models;

/// <summary>A licence key file to install (<c>PUT public/platform/ls/api/v1/license</c>), sent as <c>multipart/form-data</c>.</summary>
public sealed class LicenseUploadRequest : TenableMultipartRequest
{
	/// <summary>The licence key file (<c>file</c>).</summary>
	[JsonPropertyName("file")]
	public required TenableFile File { get; init; }
}
