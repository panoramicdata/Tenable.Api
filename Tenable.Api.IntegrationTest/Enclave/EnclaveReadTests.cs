namespace Tenable.Api.IntegrationTest.Enclave;

[Collection(TenableTestGroup.Name)]
public class EnclaveReadTests(TenableFixture fixture)
{
	[Fact]
	public async Task AssetAgeOut_IsRead()
	{
		var settings = await fixture.Enclave.GlobalSettings.GetAssetAgeOutAsync(TestContext.Current.CancellationToken);

		settings.Enabled.Should().NotBeNull();
	}
}
