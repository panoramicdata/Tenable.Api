using Tenable.Api.Enclave.Models;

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

	[Fact]
	public async Task Images_AreSearchedAndCounted()
	{
		var ct = TestContext.Current.CancellationToken;
		var page = await fixture.Enclave.Images.SearchAsync(new SearchRequest { Limit = 5 }, ct);
		page.Items.Should().HaveCountLessThanOrEqualTo(5);

		var count = await fixture.Enclave.Images.CountAsync(new SearchRequest(), ct);
		count.Total.Should().BeGreaterThanOrEqualTo(page.Items.Count);

		var tags = await fixture.Enclave.Images.ListTagsAsync(ct);
		tags.Tags.Should().NotBeNull();

		var tree = await fixture.Enclave.Images.GetSourceTreeAsync(SourceTreeGrid.Images, ct);
		tree.Registries.Should().NotBeNull();
	}

	[Fact]
	public async Task LayersPackagesAndVulnerabilities_AreSearched()
	{
		var ct = TestContext.Current.CancellationToken;
		var request = new SearchRequest { Limit = 5 };

		(await fixture.Enclave.Layers.SearchAsync(request, ct)).Items.Should().HaveCountLessThanOrEqualTo(5);
		(await fixture.Enclave.Packages.SearchAsync(request, ct)).Items.Should().HaveCountLessThanOrEqualTo(5);
		(await fixture.Enclave.Vulnerabilities.SearchAsync(request, ct)).Items.Should().HaveCountLessThanOrEqualTo(5);
		(await fixture.Enclave.Vulnerabilities.CountAsync(new SearchRequest(), ct)).Total.Should().NotBeNull();
	}

	[Fact]
	public async Task QueryTypes_AreListedAndDescribed()
	{
		var ct = TestContext.Current.CancellationToken;
		var types = await fixture.Enclave.Queries.ListTypesAsync(ct);
		types.Types.Should().NotBeEmpty();

		var definition = await fixture.Enclave.Queries.GetTypeAsync(types.Types[0].Name!, ct);
		definition.Name.Should().Be(types.Types[0].Name);
	}

	[Fact]
	public async Task ScannersAndScans_AreSearched()
	{
		var ct = TestContext.Current.CancellationToken;
		var scanners = await fixture.Enclave.Scanners.SearchAsync(new SearchRequest { Limit = 5 }, ct);
		if (scanners.Items.FirstOrDefault(s => s.ScannerId is not null) is { } scanner)
		{
			var jobs = await fixture.Enclave.Scanners.ListJobsAsync(scanner.ScannerId!, ct);
			jobs.ScanIds.Should().NotBeNull();
		}

		var scans = await fixture.Enclave.Scans.SearchAsync(new SearchRequest { Limit = 5 }, ct);
		if (scans.Items.FirstOrDefault(s => s.Id is not null) is { } summary)
		{
			var scan = await fixture.Enclave.Scans.GetAsync(summary.Id!, ct);
			scan.Id.Should().Be(summary.Id);
		}
	}

	[Fact]
	public async Task ImageLayers_AreExported()
	{
		var rows = await fixture.Enclave.Exports.ExportImageLayersAsync(new ExportRequest { Limit = 5 }, TestContext.Current.CancellationToken);

		rows.Items.Should().HaveCountLessThanOrEqualTo(5);
	}

	[Fact]
	public async Task License_AndUtilization_AreRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var license = await fixture.Enclave.License.GetAsync(ct);
		license.Status.Should().NotBeNullOrEmpty();

		var usage = await fixture.Enclave.License.GetUtilizationAsync(ct);
		usage.Blades.Should().NotBeNull();
	}
}
