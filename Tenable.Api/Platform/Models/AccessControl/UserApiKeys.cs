using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.AccessControl;

/// <summary>A user's new API keys (<c>PUT users/{user_id}/keys</c>). Treat them as secrets.</summary>
public sealed class UserApiKeys
{
	/// <summary>The access key (<c>accessKey</c>).</summary>
	[JsonPropertyName("accessKey")]
	public string? AccessKey { get; init; }

	/// <summary>The secret key (<c>secretKey</c>).</summary>
	[JsonPropertyName("secretKey")]
	public string? SecretKey { get; init; }
}
