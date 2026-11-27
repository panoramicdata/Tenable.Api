using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>Changes an infrastructure (<c>PATCH api/infrastructures/{id}</c>); <see langword="null"/> properties are left unchanged.</summary>
public sealed class InfrastructureUpdateRequest
{
	/// <summary>The name of the forest (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The service account that connects to the forest, as a user principal name such as <c>svc-tie@example.com</c> or as <c>DOMAIN\account</c> (<c>login</c>).</summary>
	[JsonPropertyName("login")]
	public string? Login { get; init; }

	/// <summary>The password of the service account (<c>password</c>).</summary>
	[JsonPropertyName("password")]
	public string? Password { get; init; }
}
