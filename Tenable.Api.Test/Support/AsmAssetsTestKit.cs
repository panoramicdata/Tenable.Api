using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Test.Support;

/// <summary>Shared ASM asset JSON, filters and assertions for the asset, inventory, source and subscription tests.</summary>
internal static class AsmAssetsTestKit
{
	/// <summary>A realistic asset, from the definition's examples (addresses from RFC 5737).</summary>
	public const string AssetJson = """
		{"id": "0e89f6e0003a7f402d0be3ba14ad5dc3babdf88f", "bd.original_hostname": "api.example.com", "bd.ip_address": "192.0.2.3",
		"bd.addedtoportfolio": 1576486797508, "bd.severity_ranking": "critical", "bd.tags": [1], "ports.ports": [80, 443],
		"ipgeo.latitude": 41.6006, "bd.tag_42_keyword": "eu-west"}
		""";

	/// <summary>The JSON of <see cref="Filters"/>.</summary>
	public const string FiltersJson = """[{"column":"bd.original_hostname","type":"contains","value":"example"},{"or":[{"column":"created_at","type":"less than","value":"2","endLabel":"days ago"}]}]""";

	/// <summary>The shared page envelope fields, to embed in a page response.</summary>
	public const string PageFieldsJson = $$"""
		"sortAfter": "a2", "sortBefore": "a0", "freeLimitReached": false, "assets": [{{AssetJson}}]
		""";

	/// <summary>A leaf filter and a group with a relative date.</summary>
	public static IReadOnlyList<AsmFilter> Filters() =>
	[
		new AsmFilter { Column = "bd.original_hostname", Type = "contains", Value = "example" },
		new AsmFilter { Or = [new AsmFilter { Column = "created_at", Type = "less than", Value = "2", EndLabel = "days ago" }] }
	];

	/// <summary>Every paging option set, and the query they make with <c>limit=50</c> first.</summary>
	public static AssetPageOptions PageOptions() => new()
	{
		Offset = 100,
		After = "a1",
		SortBy = "bd.ip_address",
		SortAscending = false,
		Columns = "id,bd.ip_address"
	};

	/// <summary>The query of <see cref="PageOptions"/> after <c>limit=50</c>.</summary>
	public const string PageQuery = "?limit=50&after=a1&columns=id%2Cbd.ip_address&offset=100&sortby=bd.ip_address&sortorder=false";

	/// <summary>Asserts the page envelope read from <see cref="PageFieldsJson"/>.</summary>
	public static void ShouldMatchPageFields(this AssetPage page)
	{
		page.SortAfter.Should().Be("a2");
		page.SortBefore.Should().Be("a0");
		page.FreeLimitReached.Should().BeFalse();
		page.Assets.Should().ContainSingle().Which.ShouldMatchSampleAsset();
	}

	/// <summary>Asserts the asset read from <see cref="AssetJson"/>.</summary>
	public static void ShouldMatchSampleAsset(this Asset asset)
	{
		asset.Id.Should().Be("0e89f6e0003a7f402d0be3ba14ad5dc3babdf88f");
		asset.OriginalHostname.Should().Be("api.example.com");
		asset.IpAddress.Should().Be("192.0.2.3");
		asset.AddedToInventory.Should().Be(1576486797508);
		asset.SeverityRanking.Should().Be(AsmSeverityRanking.Critical);
		asset.TagIds.Should().Equal(1);
		asset.Ports.Should().Equal(80, 443);
		asset.GeoLatitude.Should().Be(41.6006);
		asset.AdditionalProperties.Should().ContainKey("bd.tag_42_keyword").WhoseValue.GetString().Should().Be("eu-west");
	}

	/// <summary>
	/// An asset with a distinct value in every modelled column, and those values by property, to prove each property reads
	/// its column.
	/// </summary>
	public static (string Json, IReadOnlyDictionary<PropertyInfo, object> Expected) EveryColumn()
	{
		var json = new JsonObject();
		var expected = new Dictionary<PropertyInfo, object>();
		var index = 0;
		foreach (var property in typeof(Asset).GetProperties())
		{
			if (property.GetCustomAttribute<JsonPropertyNameAttribute>() is not { } name)
			{
				continue;
			}

			index++;
			var (node, value) = Samples[property.PropertyType](index);
			json[name.Name] = node;
			expected[property] = value;
		}

		return (json.ToJsonString(), expected);
	}

	private static readonly DateTimeOffset BaseTime = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

	private static readonly Dictionary<Type, Func<int, (JsonNode Node, object Value)>> Samples = new()
	{
		[typeof(string)] = i => (JsonValue.Create($"v{i}"), $"v{i}"),
		[typeof(bool?)] = i => (JsonValue.Create(i % 2 == 0), i % 2 == 0),
		[typeof(int?)] = i => (JsonValue.Create(i), i),
		[typeof(long?)] = i => (JsonValue.Create(i * 1000L), i * 1000L),
		[typeof(double?)] = i => (JsonValue.Create(i + 0.5), i + 0.5),
		[typeof(DateTimeOffset?)] = i => (JsonValue.Create(BaseTime.AddDays(i).ToString("O")), BaseTime.AddDays(i)),
		[typeof(AsmSeverityRanking?)] = _ => (JsonValue.Create("high"), AsmSeverityRanking.High),
		[typeof(AssetAppUpdates)] = AppUpdatesSample,
		[typeof(IReadOnlyList<string>)] = i => (new JsonArray($"v{i}"), new[] { $"v{i}" }),
		[typeof(IReadOnlyList<int>)] = i => (new JsonArray(i), new[] { i }),
		[typeof(IReadOnlyList<double>)] = i => (new JsonArray(i + 0.5), new[] { i + 0.5 }),
		[typeof(IReadOnlyList<DateTimeOffset>)] = i => (new JsonArray(BaseTime.AddDays(i).ToString("O")), new[] { BaseTime.AddDays(i) }),
		[typeof(IReadOnlyList<DateOnly>)] = i => (new JsonArray($"2019-11-{i % 28 + 1:00}"), new[] { new DateOnly(2019, 11, i % 28 + 1) }),
		[typeof(IReadOnlyList<JsonElement>)] = i => (new JsonArray(new JsonObject { ["id"] = i }), $$"""[{"id":{{i}}}]"""),
	};

	private static (JsonNode Node, object Value) AppUpdatesSample(int index)
	{
		string[] namespaces = ["domaininfo", "ipgeo", "own_body", "own_header", "ports", "rbls", "screenshot", "ssl", "wtech"];
		var node = new JsonObject();
		for (var i = 0; i < namespaces.Length; i++)
		{
			node[namespaces[i]] = BaseTime.AddDays(index).AddHours(i).ToString("O");
		}

		var expected = new AssetAppUpdates
		{
			Domaininfo = BaseTime.AddDays(index),
			Ipgeo = BaseTime.AddDays(index).AddHours(1),
			OwnBody = BaseTime.AddDays(index).AddHours(2),
			OwnHeader = BaseTime.AddDays(index).AddHours(3),
			Ports = BaseTime.AddDays(index).AddHours(4),
			Rbls = BaseTime.AddDays(index).AddHours(5),
			Screenshot = BaseTime.AddDays(index).AddHours(6),
			Ssl = BaseTime.AddDays(index).AddHours(7),
			Wtech = BaseTime.AddDays(index).AddHours(8)
		};
		return (node, expected);
	}

	/// <summary>Asserts that every property of <paramref name="asset"/> holds its expected value.</summary>
	public static void ShouldHoldEveryColumn(this Asset asset, IReadOnlyDictionary<PropertyInfo, object> expected)
	{
		expected.Should().HaveCountGreaterThan(190, "the definition documents about 200 asset columns");
		foreach (var (property, value) in expected)
		{
			var actual = property.GetValue(asset);
			if (actual is IReadOnlyList<JsonElement> elements)
			{
				JsonSerializer.Serialize(elements).Should().Be((string)value, property.Name);
				continue;
			}

			actual.Should().BeEquivalentTo(value, property.Name);
		}
	}
}
