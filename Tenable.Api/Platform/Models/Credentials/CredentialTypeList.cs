using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>The credential types managed credentials support, by category (<c>GET credentials/types</c>).</summary>
public sealed class CredentialTypeList
{
	/// <summary>The categories (<c>credentials</c>).</summary>
	[JsonPropertyName("credentials")]
	public IReadOnlyList<CredentialCategory> Credentials { get; init; } = [];
}
