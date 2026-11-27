using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>An attack detected by an Indicator of Attack.</summary>
public sealed class Attack
{
	/// <summary>The ID of the attack (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public int Id { get; init; }

	/// <summary>The ID of the directory that the attacked domain controller belongs to (<c>directoryId</c>).</summary>
	[JsonPropertyName("directoryId")]
	public int? DirectoryId { get; init; }

	/// <summary>The ID of the attack type that detected the attack (<c>attackTypeId</c>).</summary>
	[JsonPropertyName("attackTypeId")]
	public int? AttackTypeId { get; init; }

	/// <summary>The fully qualified domain name (FQDN) of the attacked domain controller (<c>dc</c>).</summary>
	[JsonPropertyName("dc")]
	public string? Dc { get; init; }

	/// <summary>An ISO timestamp indicating the date and time when the attack was detected (<c>date</c>).</summary>
	[JsonPropertyName("date")]
	public DateTimeOffset? Date { get; init; }

	/// <summary>The attack vector, as a localized template and its attribute values (<c>vector</c>).</summary>
	[JsonPropertyName("vector")]
	public AttackVector? Vector { get; init; }

	/// <summary>The source of the attack (<c>source</c>).</summary>
	[JsonPropertyName("source")]
	public AttackEndpoint? Source { get; init; }

	/// <summary>The destination of the attack (<c>destination</c>).</summary>
	[JsonPropertyName("destination")]
	public AttackEndpoint? Destination { get; init; }

	/// <summary>Whether the attack has been closed (<c>isClosed</c>).</summary>
	[JsonPropertyName("isClosed")]
	public bool? IsClosed { get; init; }
}
