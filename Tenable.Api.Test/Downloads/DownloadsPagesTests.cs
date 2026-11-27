using System.Net;
using Tenable.Api.Downloads.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Downloads;

public class DownloadsPagesTests
{
	private const string FileJson = """
		{"file": "Nessus-8.2.1-debian6_i386.deb", "version": "8.2.1", "size": 67331530, "release_date": "01/24/2019",
		"product_release_date": "01/24/2019", "md5": "098f6bcd4621d373cade4e832627b4f6",
		"sha256": "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
		"file_url": "https://www.tenable.com/downloads/api/v2/pages/nessus/files/Nessus-8.2.1-debian6_i386.deb", "requires_auth": false}
		""";

	[Fact]
	public async Task List_ReadsPages()
	{
		const string Response = """
			[{"title": "Nessus", "page_slug": "nessus", "description": "Binary download files for Nessus.",
			"files_index_url": "https://www.tenable.com/downloads/api/v2/pages/nessus"}]
			""";
		var call = await TestClient.CaptureAsync<TenableDownloadsClient>((c, ct) => c.Pages.ListAsync(ct), Response);
		call.ShouldBe(HttpMethod.Get, "/pages");

		var pages = await ReadWhenReadOnlyAsync<TenableDownloadsClient, IReadOnlyList<DownloadPage>>((c, ct) => c.Pages.ListAsync(ct), Response);
		pages.Should().BeEquivalentTo([new DownloadPage
		{
			Title = "Nessus",
			Slug = "nessus",
			Description = "Binary download files for Nessus.",
			FilesIndexUrl = "https://www.tenable.com/downloads/api/v2/pages/nessus"
		}]);
	}

	[Fact]
	public async Task GetFiles_ReadsReleases()
	{
		const string Response = $$"""
			{"releases": {"latest": {"Nessus - 8.2.1": [{{FileJson}}]}, "Nessus - 8.2.1": [{{FileJson}}], "Nessus - 8.2.0": []},
			"signing_keys": [{"file": "Tenable GPG Key - 2048 bit", "size": 1764, "requires_auth": false}]}
			""";
		var call = await TestClient.CaptureAsync<TenableDownloadsClient>((c, ct) => c.Pages.GetFilesAsync("nessus", ct), Response);
		call.ShouldBe(HttpMethod.Get, "/pages/nessus");

		var files = await TestClient.ReadAsync<TenableDownloadsClient, DownloadPageFiles>((c, ct) => c.Pages.GetFilesAsync("nessus", ct), Response);
		files.Releases!.Latest.Should().ContainKey("Nessus - 8.2.1").WhoseValue.Should().BeEquivalentTo([ExpectedFile()]);
		var byName = files.Releases.ByName();
		byName.Should().HaveCount(2);
		byName["Nessus - 8.2.1"].Should().BeEquivalentTo([ExpectedFile()]);
		byName["Nessus - 8.2.0"].Should().BeEmpty();
		files.SigningKeys.Should().BeEquivalentTo([new DownloadFile { File = "Tenable GPG Key - 2048 bit", Size = 1764, RequiresAuthentication = false }]);

		var latestOnly = await TestClient.ReadAsync<TenableDownloadsClient, DownloadPageFiles>((c, ct) => c.Pages.GetFilesAsync("nessus", ct), """{"releases": {"latest": {}, "Old": null}}""");
		latestOnly.Releases!.ByName()["Old"].Should().BeEmpty("a null release reads as no files");
		new DownloadReleases().ByName().Should().BeEmpty();
	}

	[Fact]
	public async Task Download_ReturnsFile()
	{
		var call = await TestClient.CaptureAsync<TenableDownloadsClient>((c, ct) => c.Pages.DownloadAsync("nessus", "Nessus latest.msi", ct), "binary");
		call.ShouldBe(HttpMethod.Get, "/pages/nessus/files/Nessus%20latest.msi");

		using var file = await ReadWhenReadOnlyAsync<TenableDownloadsClient, HttpContent>((c, ct) => c.Pages.DownloadAsync("nessus", "tenable-2048.gpg", ct), "key");
		(await file.ReadAsStringAsync(TestContext.Current.CancellationToken)).Should().Be("key");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableDownloadsClient>(
			(c, ct) => c.Pages.GetFilesAsync("missing", ct),
			HttpStatusCode.NotFound,
			"""{"success": false, "statusCode": 404, "error": "Not Found", "message": "Page Not Found"}""",
			"Page Not Found");

	private static DownloadFile ExpectedFile() => new()
	{
		File = "Nessus-8.2.1-debian6_i386.deb",
		Version = "8.2.1",
		Size = 67331530,
		ReleaseDate = "01/24/2019",
		ProductReleaseDate = "01/24/2019",
		Md5 = "098f6bcd4621d373cade4e832627b4f6",
		Sha256 = "9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08",
		FileUrl = "https://www.tenable.com/downloads/api/v2/pages/nessus/files/Nessus-8.2.1-debian6_i386.deb",
		RequiresAuthentication = false
	};
}
