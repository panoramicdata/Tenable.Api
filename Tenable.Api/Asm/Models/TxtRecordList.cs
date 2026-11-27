using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <summary>One page of DNS TXT records (<c>POST txt-records/search</c>).</summary>
public sealed class TxtRecordList
{
	/// <summary>How many records match (<c>total</c>).</summary>
	[JsonPropertyName("total")]
	public int? Total { get; init; }

	/// <summary>The records (<c>txt_records</c>).</summary>
	[JsonPropertyName("txt_records")]
	public IReadOnlyList<DnsTxtRecord> Records { get; init; } = [];
}
