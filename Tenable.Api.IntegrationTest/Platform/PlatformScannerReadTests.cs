namespace Tenable.Api.IntegrationTest.Platform;

[Collection(TenableTestGroup.Name)]
public class PlatformScannerReadTests(TenableFixture fixture)
{
	[Fact]
	public async Task ScannerConfig_IsRead()
	{
		var config = await fixture.Cloud.Platform.ScannerConfig.GetAsync(TestContext.Current.CancellationToken);

		config.ConcurrentUpdate.Should().NotBeNull();
	}
}
