namespace Tenable.Api.IntegrationTest.Downloads;

/// <summary>Read-only live tests of the Tenable Downloads API. Files are listed, never downloaded.</summary>
[Collection(TenableTestGroup.Name)]
public class DownloadsReadTests(TenableFixture fixture)
{
	[Fact]
	public async Task Pages_AreListedWithTheirFiles()
	{
		var ct = TestContext.Current.CancellationToken;
		var pages = await fixture.Downloads.Pages.ListAsync(ct);
		pages.Should().NotBeEmpty();

		var page = pages.FirstOrDefault(p => p.Slug == "nessus") ?? pages[0];
		var files = await fixture.Downloads.Pages.GetFilesAsync(page.Slug!, ct);
		files.Releases.Should().NotBeNull();
	}
}
