using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>One value of a pick-list filter.</summary>
public sealed class AccountFilterChoice
{
	/// <summary>The display name (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The value to filter on (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }
}
