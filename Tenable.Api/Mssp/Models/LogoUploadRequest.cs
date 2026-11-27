using System.Text.Json.Serialization;
using Tenable.Api.Models;

namespace Tenable.Api.Mssp.Models;

/// <summary>
/// A logo to upload, sent as <c>multipart/form-data</c> (<c>POST mssp/logos</c>, <c>PATCH mssp/logos/{logo_uuid}</c>).
/// </summary>
public sealed class LogoUploadRequest : TenableMultipartRequest
{
	/// <summary>The logo: a PNG file no larger than 246x52 pixels (<c>logo</c>).</summary>
	[JsonPropertyName("logo")]
	public required TenableFile Logo { get; init; }

	/// <summary>A user-defined name for the logo (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }
}
