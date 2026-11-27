using Tenable.Api.ExposureManagement.Models;

namespace Tenable.Api.IntegrationTest.ExposureManagement;

[Collection(TenableTestGroup.Name)]
public class ExposureManagementReadTests(TenableFixture fixture)
{
	private static readonly InventorySearchRequest Everything = new() { Query = new InventoryQuery { Mode = "simple", Text = "" } };

	[Fact]
	public async Task AttackPathsAndTechniques_AreSearched()
	{
		var ct = TestContext.Current.CancellationToken;

		var paths = await fixture.Cloud.ExposureManagement.AttackPaths.SearchPathsAsync(new AttackPathSearchOptions { Limit = 100 }, new AttackPathFilter(), ct);
		paths.Data.Should().HaveCountLessThanOrEqualTo(100);

		var techniques = await fixture.Cloud.ExposureManagement.AttackPaths.SearchTechniquesAsync(new AttackTechniqueSearchOptions { Limit = 100 }, new AttackPathFilter(), ct);
		techniques.Data.Should().HaveCountLessThanOrEqualTo(100);
	}

	[Fact]
	public async Task InventoryAndTags_AreListedAndSearched()
	{
		var ct = TestContext.Current.CancellationToken;
		var inventory = fixture.Cloud.ExposureManagement.Inventory;
		var paging = new InventorySearchOptions { Limit = 5 };

		(await inventory.ListAssetPropertiesAsync(null, ct)).Data.Should().NotBeEmpty();
		(await inventory.ListFindingPropertiesAsync(ct)).Data.Should().NotBeEmpty();
		(await inventory.ListSoftwarePropertiesAsync(ct)).Data.Should().NotBeEmpty();
		(await inventory.SearchAssetsAsync(paging, Everything, ct)).Data.Should().HaveCountLessThanOrEqualTo(5);
		(await inventory.SearchFindingsAsync(paging, Everything, ct)).Data.Should().HaveCountLessThanOrEqualTo(5);
		(await inventory.SearchSoftwareAsync(paging, Everything, ct)).Data.Should().HaveCountLessThanOrEqualTo(5);
		(await fixture.Cloud.ExposureManagement.Tags.ListPropertiesAsync(ct)).Data.Should().NotBeEmpty();
		(await fixture.Cloud.ExposureManagement.Tags.SearchAsync(paging, Everything, ct)).Data.Should().HaveCountLessThanOrEqualTo(5);
	}

	[Fact]
	public async Task ExposureViewCards_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var cards = await fixture.Cloud.ExposureManagement.ExposureView.ListCardsAsync(new ExposureCardListOptions { Limit = 5 }, ct);
		cards.Data.Should().HaveCountLessThanOrEqualTo(5);

		if (cards.Data is [{ Id: { } id }, ..])
		{
			(await fixture.Cloud.ExposureManagement.ExposureView.GetCardAsync(id, null, ct)).Id.Should().Be(id);
		}
	}

	[Fact]
	public async Task ConnectorLogsAndExportJobs_AreListed()
	{
		var ct = TestContext.Current.CancellationToken;

		(await fixture.Cloud.ExposureManagement.Connectors.ListLogsAsync(null, ct)).Items.Should().NotBeNull();
		var jobs = await fixture.Cloud.ExposureManagement.InventoryExports.ListAssetExportsAsync(new InventoryExportJobOptions { Limit = 5 }, ct);
		(await fixture.Cloud.ExposureManagement.InventoryExports.ListFindingExportsAsync(new InventoryExportJobOptions { Limit = 5 }, ct)).Exports.Should().HaveCountLessThanOrEqualTo(5);

		if (jobs.Exports is [{ ExportId: { } id }, ..])
		{
			(await fixture.Cloud.ExposureManagement.InventoryExports.GetStatusAsync(id, ct)).ExportId.Should().Be(id);
		}
	}
}
