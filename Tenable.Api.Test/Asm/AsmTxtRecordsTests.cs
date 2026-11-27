using System.Net;
using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Asm;

public class AsmTxtRecordsTests
{
	private const string Response = """{"total": 1, "txt_records": [{"id": "r1", "hostname": "example.com", "value": "v=spf1 -all"}]}""";

	[Fact]
	public async Task Search_PostsFiltersAndReadsRecords()
	{
		var options = new TxtRecordSearchOptions { SourceId = 21, Offset = 5, Limit = 10, SortBy = "hostname", SortAscending = true };
		AsmFilter[] filters = [new() { Column = "value", Type = "contains", Value = "spf" }];
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.TxtRecords.SearchAsync(options, filters, ct), Response);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/txt-records/search", "?source_id=21&limit=10&offset=5&sortby=hostname&sortorder=true", body: """[{"column":"value","type":"contains","value":"spf"}]""");

		var records = await ReadWhenReadOnlyAsync<TenableAsmClient, TxtRecordList>((c, ct) => c.TxtRecords.SearchAsync(null, [], ct), Response);
		records.Total.Should().Be(1);
		records.Records.Should().BeEquivalentTo([new DnsTxtRecord { Id = "r1", Hostname = "example.com", Value = "v=spf1 -all" }]);
	}

	[Fact]
	public Task ServerError_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableAsmClient>(
			(c, ct) => c.TxtRecords.SearchAsync(null, [], ct),
			HttpStatusCode.InternalServerError,
			"""{"code": "INTERNAL", "message": "Search failed"}""",
			"Search failed");
}
