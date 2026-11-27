using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>A managed credential to create (<c>POST credentials</c>).</summary>
public sealed class CredentialCreateRequest : CredentialRequestBase
{
	/// <summary>The credential name, unique in the container (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The credential type (<c>type</c>), one of the type IDs <c>GET credentials/types</c> lists, such as <c>Windows</c>.</summary>
	[JsonPropertyName("type")]
	public required string Type { get; init; }

	/// <summary>
	/// The settings (<c>settings</c>), whose fields depend on the type: the configuration IDs <c>GET credentials/types</c>
	/// lists, such as <c>username</c>, <c>auth_method</c> and <c>password</c> for Windows.
	/// </summary>
	[JsonPropertyName("settings")]
	public required JsonElement Settings { get; init; }
}
