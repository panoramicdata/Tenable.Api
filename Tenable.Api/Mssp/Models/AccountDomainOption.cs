using System.Text.Json.Serialization;

namespace Tenable.Api.Mssp.Models;

/// <summary>One domain of a child account, as a label and value.</summary>
public sealed class AccountDomainOption
{
	/// <summary>The domain label (<c>label</c>).</summary>
	[JsonPropertyName("label")]
	public string? Label { get; init; }

	/// <summary>The domain value (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public string? Value { get; init; }
}
