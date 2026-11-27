using System.Text.Json.Serialization;

namespace Tenable.Api.Enclave.Models;

/// <summary>The Enclave licence (<c>GET public/platform/ls/api/v1/license</c>).</summary>
public sealed class EnclaveLicense : LicenseBase<LicenseBlade>
{
	/// <summary>The licence type (<c>type</c>).</summary>
	[JsonPropertyName("type")]
	public string? Type { get; init; }

	/// <summary>The licensee name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The namespace the licence is bound to (<c>namespace</c>).</summary>
	[JsonPropertyName("namespace")]
	public string? Namespace { get; init; }

	/// <summary>The Tenable customer ID (<c>customer_id</c>).</summary>
	[JsonPropertyName("customer_id")]
	public long? CustomerId { get; init; }

	/// <summary>When the licence expires (<c>expiration_epoch</c>), in Unix seconds as sent.</summary>
	[JsonPropertyName("expiration_epoch")]
	public long? ExpirationEpoch { get; init; }

	/// <summary>A comment (<c>comment</c>).</summary>
	[JsonPropertyName("comment")]
	public string? Comment { get; init; }

	/// <summary>Whether the licence is an evaluation (<c>eval</c>): <c>1</c> when it is.</summary>
	[JsonPropertyName("eval")]
	public int? Eval { get; init; }

	/// <summary>The URL updates are fetched from (<c>update_url</c>).</summary>
	[JsonPropertyName("update_url")]
	public string? UpdateUrl { get; init; }

	/// <summary>The login updates are fetched with (<c>update_login</c>).</summary>
	[JsonPropertyName("update_login")]
	public string? UpdateLogin { get; init; }

	/// <summary>The password updates are fetched with (<c>update_password</c>). Treat it as a secret.</summary>
	[JsonPropertyName("update_password")]
	public string? UpdatePassword { get; init; }

	/// <summary>The product analytics key (<c>pendo_api_key</c>).</summary>
	[JsonPropertyName("pendo_api_key")]
	public string? PendoApiKey { get; init; }
}
