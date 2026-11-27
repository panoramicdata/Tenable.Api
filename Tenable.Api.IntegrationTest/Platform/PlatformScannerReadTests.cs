using Tenable.Api.Platform.Models.Connectors;
using Tenable.Api.Platform.Models.Networks;
using Tenable.Api.Platform.Models.SensorProfiles;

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

	[Fact]
	public async Task Scanners_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var list = await fixture.Cloud.Platform.Scanners.ListAsync(ct);
		list.Scanners.Should().NotBeEmpty("every container has Tenable's cloud scanners");

		var first = list.Scanners[0];
		var scanner = await fixture.Cloud.Platform.Scanners.GetAsync(first.Id, ct);
		scanner.Id.Should().Be(first.Id);

		var running = await fixture.Cloud.Platform.Scanners.ListScansAsync(first.Id, ct);
		running.Scans.Should().NotBeNull();
	}

	[Fact]
	public async Task ScannerGroups_AreListedWithTheirScanners()
	{
		var ct = TestContext.Current.CancellationToken;
		var groups = await fixture.Cloud.Platform.ScannerGroups.ListAsync(ct);
		if (groups.ScannerPools.Count > 0)
		{
			var group = await fixture.Cloud.Platform.ScannerGroups.GetAsync(groups.ScannerPools[0].Id, ct);
			group.Id.Should().Be(groups.ScannerPools[0].Id);
			(await fixture.Cloud.Platform.ScannerGroups.ListScannersAsync(group.Id, ct)).Scanners.Should().NotBeNull();
			(await fixture.Cloud.Platform.ScannerGroups.ListRoutesAsync(group.Id, ct)).Should().NotBeNull();
		}
	}

	[Fact]
	public async Task Networks_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var list = await fixture.Cloud.Platform.Networks.ListAsync(new NetworkListOptions { Limit = 5 }, ct);
		list.Networks.Should().NotBeEmpty("every container has the default network");

		var networkId = list.Networks[0].Uuid!;
		var network = await fixture.Cloud.Platform.Networks.GetAsync(networkId, ct);
		network.Uuid.Should().Be(networkId);
		(await fixture.Cloud.Platform.Networks.ListScannersAsync(networkId, ct)).Scanners.Should().NotBeNull();
		(await fixture.Cloud.Platform.Networks.CountAssetsNotSeenAsync(networkId, 30, ct)).NumAssetsTotal.Should().NotBeNull();
	}

	[Fact]
	public async Task SensorProfiles_AreListed()
	{
		var ct = TestContext.Current.CancellationToken;
		var profiles = await fixture.Cloud.Platform.SensorProfiles.ListAsync(SensorProfileType.Scanners, ct);
		profiles.Profiles.Should().NotBeEmpty("the default profile always exists");

		var versions = await fixture.Cloud.Platform.SensorProfiles.ListFeedVersionsAsync(ct);
		versions.Should().NotBeEmpty();
	}

	[Fact]
	public async Task OtConnectors_AreListed()
	{
		var page = await fixture.Cloud.Platform.OtConnectors.ListAsync(SensorType.Ot, new OtConnectorListOptions { Limit = 5 }, TestContext.Current.CancellationToken);

		page.SensorList.Should().HaveCountLessThanOrEqualTo(5);
	}
}
