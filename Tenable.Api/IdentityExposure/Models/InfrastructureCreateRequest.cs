using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An infrastructure (Active Directory forest) to create (<c>POST api/infrastructures</c>).</summary>
public sealed class InfrastructureCreateRequest
{
	/// <summary>The name of the forest (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public required string Name { get; init; }

	/// <summary>The service account that connects to the forest, as a user principal name such as <c>svc-tie@example.com</c> or as <c>DOMAIN\account</c> (<c>login</c>).</summary>
	[JsonPropertyName("login")]
	public required string Login { get; init; }

	/// <summary>The password of the service account (<c>password</c>).</summary>
	[JsonPropertyName("password")]
	public required string Password { get; init; }
}
