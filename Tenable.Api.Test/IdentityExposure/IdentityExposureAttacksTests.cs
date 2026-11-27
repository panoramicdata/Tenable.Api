using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureAttacksTests
{
	private const string AttackJson = """
		{"id": 48213, "directoryId": 3, "attackTypeId": 2, "dc": "DC01", "date": "2026-10-14T08:21:37.512Z",
		"vector": {"template": "Ticket for <%= username %>", "attributes": [{"name": "username", "value": "jsmith", "valueType": "string"}]},
		"source": {"ip": "192.0.2.45", "type": "computer", "hostname": "WKS-0042"},
		"destination": {"ip": "198.51.100.10", "type": "dc", "hostname": "DC01"}, "isClosed": false}
		""";

	private const string FullQuery = "?resourceType=directory&resourceValue=3&attackTypeIds=1&attackTypeIds=2&dateStart=2026-10-01T00%3A00%3A00Z&dateEnd=2026-10-31T00%3A00%3A00Z&includeClosed=true&limit=10&order=desc&search=DC01";

	private static readonly AttackListOptions Options = new()
	{
		AttackTypeIds = [1, 2],
		DateStart = new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero),
		DateEnd = new DateTimeOffset(2026, 10, 31, 0, 0, 0, TimeSpan.Zero),
		IncludeClosed = true,
		Limit = 10,
		Order = SortDirection.Descending,
		Search = "DC01"
	};

	[Fact]
	public async Task List_SendsResourceAndFiltersAndReadsAttacks()
	{
		var call = await CaptureIeAsync((c, ct) => c.Attacks.ListAsync(1, AttackResourceType.Directory, "3", Options, ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/profiles/1/attacks", FullQuery);

		var plain = await CaptureIeAsync((c, ct) => c.Attacks.ListAsync(1, AttackResourceType.Ip, "192.0.2.45", null, ct), "[]");
		plain.Uri.Query.Should().Be("?resourceType=ip&resourceValue=192.0.2.45");

		var attacks = await ReadMappedAsync((c, ct) => c.Attacks.ListAsync(1, AttackResourceType.Hostname, "DC01", null, ct), $"[{AttackJson}]");
		var attack = attacks.Should().ContainSingle().Subject;
		attack.Source!.Ip.Should().Be("192.0.2.45");
		attack.Vector!.Attributes.Should().ContainSingle().Which.Value.Should().Be("jsmith");
	}

	[Fact]
	public async Task Export_SendsFiltersAndReturnsCsv()
	{
		const string Csv = "\"Date\";\"Attack Vector\"\n\"2026-10-02T14:05:31.000Z\";\"DCSync\"\n";
		var call = await CaptureIeAsync((c, ct) => c.Attacks.ExportAsync(1, AttackResourceType.Directory, "3", Options, ct), Csv);
		call.ShouldBe(HttpMethod.Get, "/api/profiles/1/attacks/export", FullQuery);

		using var content = await TestClient.ReadAsync<TenableIdentityExposureClient, HttpContent>((c, ct) => c.Attacks.ExportAsync(1, AttackResourceType.Infrastructure, "1", null, ct), Csv);
		(await content.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Be(Csv);
	}

	[Fact]
	public Task List_BadRequest_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Attacks.ListAsync(1, AttackResourceType.Directory, "x", null, ct), HttpStatusCode.BadRequest, "resourceValue is invalid");
}
