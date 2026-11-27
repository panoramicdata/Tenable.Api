using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>The result of creating an evaluation account or a quote.</summary>
public sealed class AccountCreationResult
{
	/// <summary>Whether Tenable created it (<c>success</c>).</summary>
	[JsonPropertyName("success")]
	public bool? Success { get; init; }

	/// <summary>A short message about the result (<c>message</c>).</summary>
	[JsonPropertyName("message")]
	public string? Message { get; init; }

	/// <summary>The name of the new account or quote (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The UUID of the new account or quote (<c>uuid</c>).</summary>
	[JsonPropertyName("uuid")]
	public Guid? Uuid { get; init; }
}
