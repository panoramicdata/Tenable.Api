using System.Net;
using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.AsmAssetsTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Asm;

public class AsmExportsTests
{
	private const string TokenJson = """{"token": "tok-1"}""";

	[Fact]
	public async Task ExportAssets_PostsRequestForEachFormat()
	{
		var request = new AssetExportRequest { Filters = Filters(), Columns = ["id", "bd.ip_address"] };
		var body = $$"""{"filters":{{FiltersJson}},"columns":["id","bd.ip_address"]}""";
		var csv = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Exports.ExportAssetsCsvAsync(request, ct), TokenJson);
		csv.ShouldBe(HttpMethod.Post, "/api/1.0/assets/export/csv", body: body);
		var json = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Exports.ExportAssetsJsonAsync(request, ct), TokenJson);
		json.ShouldBe(HttpMethod.Post, "/api/1.0/assets/export/json", body: body);
		var xlsx = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Exports.ExportAssetsXlsxAsync(new AssetExportRequest(), ct), TokenJson);
		xlsx.ShouldBe(HttpMethod.Post, "/api/1.0/assets/export/xlsx", body: "{}");

		var token = await ReadWhenReadOnlyAsync<TenableAsmClient, ExportToken>((c, ct) => c.Exports.ExportAssetsCsvAsync(request, ct), TokenJson);
		token.Token.Should().Be("tok-1");
		await ReadWhenReadOnlyAsync<TenableAsmClient, ExportToken>((c, ct) => c.Exports.ExportAssetsJsonAsync(request, ct), TokenJson);
		await ReadWhenReadOnlyAsync<TenableAsmClient, ExportToken>((c, ct) => c.Exports.ExportAssetsXlsxAsync(request, ct), TokenJson);
	}

	[Fact]
	public async Task ExportSources_PostsNoBody()
	{
		var csv = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Exports.ExportSourcesCsvAsync(ct), TokenJson);
		csv.ShouldBe(HttpMethod.Post, "/api/1.0/sources/export/csv");
		var xlsx = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Exports.ExportSourcesXlsxAsync(ct), TokenJson);
		xlsx.ShouldBe(HttpMethod.Post, "/api/1.0/sources/export/xlsx");

		var token = await ReadWhenReadOnlyAsync<TenableAsmClient, ExportToken>((c, ct) => c.Exports.ExportSourcesXlsxAsync(ct), TokenJson);
		token.Token.Should().Be("tok-1");
		await ReadWhenReadOnlyAsync<TenableAsmClient, ExportToken>((c, ct) => c.Exports.ExportSourcesCsvAsync(ct), TokenJson);
	}

	[Fact]
	public async Task Download_PostsTokenFormAndReturnsFile()
	{
		const string Csv = "id,bd.ip_address\na1,192.0.2.3\n";
		var request = new ExportDownloadRequest { Token = "tok 1" };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Exports.DownloadAsync(request, ct), Csv);
		call.ShouldBe(HttpMethod.Post, "/api/1.0/export/download", body: "token=tok+1", contentType: Form);

		using var file = await ReadWhenReadOnlyAsync<TenableAsmClient, HttpContent>((c, ct) => c.Exports.DownloadAsync(request, ct), Csv);
		(await file.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Be(Csv);
	}

	[Fact]
	public Task Locked_RaisesApiExceptionWhileTheExportIsBuilding()
		=> TestClient.ShouldFailAsync<TenableAsmClient>(
			(c, ct) => c.Exports.DownloadAsync(new ExportDownloadRequest { Token = "tok-1" }, ct),
			HttpStatusCode.Locked,
			"""{"code": "LOCKED", "message": "Export is not ready"}""",
			"Export is not ready");
}
