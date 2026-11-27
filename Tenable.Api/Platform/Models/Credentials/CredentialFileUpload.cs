using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>An uploaded credential file (<c>POST credentials/files</c>).</summary>
public sealed class CredentialFileUpload
{
	/// <summary>The name the file is stored under (<c>fileuploaded</c>); use it in the credential's settings.</summary>
	[JsonPropertyName("fileuploaded")]
	public string? FileUploaded { get; init; }
}
