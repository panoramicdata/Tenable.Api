using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>The properties every exposure view card has.</summary>
public abstract class ExposureCardBase
{
	/// <summary>The ID of the card (<c>id</c>).</summary>
	[JsonPropertyName("id")]
	public string? Id { get; init; }

	/// <summary>The name of the card (<c>name</c>).</summary>
	[JsonPropertyName("name")]
	public string? Name { get; init; }

	/// <summary>The type: <c>GLOBAL</c>, <c>CATEGORY</c>, <c>EXPOSURE</c> or <c>CUSTOM</c> (<c>card_type</c>).</summary>
	[JsonPropertyName("card_type")]
	public string? CardType { get; init; }

	/// <summary>Whether the card is provided by Tenable (<c>is_global_card</c>).</summary>
	[JsonPropertyName("is_global_card")]
	public bool? IsGlobalCard { get; init; }

	/// <summary>The number of tags associated with the card (<c>tag_count</c>).</summary>
	[JsonPropertyName("tag_count")]
	public int? TagCount { get; init; }

	/// <summary>When the card was created (<c>created_at</c>).</summary>
	[JsonPropertyName("created_at")]
	public DateTimeOffset? CreatedAt { get; init; }

	/// <summary>When the card was last updated (<c>updated_at</c>).</summary>
	[JsonPropertyName("updated_at")]
	public DateTimeOffset? UpdatedAt { get; init; }

	/// <summary>When the card's data was last updated (<c>last_data_update_date</c>).</summary>
	[JsonPropertyName("last_data_update_date")]
	public DateTimeOffset? LastDataUpdateDate { get; init; }

	/// <summary>The sources that supply the card's data (<c>sources</c>).</summary>
	[JsonPropertyName("sources")]
	public IReadOnlyList<string> Sources { get; init; } = [];

	/// <summary>The Cyber Exposure Score over time (<c>ces_trend</c>).</summary>
	[JsonPropertyName("ces_trend")]
	public IReadOnlyList<CesTrendPoint> CesTrend { get; init; } = [];
}
