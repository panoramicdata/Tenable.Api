using Tenable.Api.Asm.Models;

namespace Tenable.Api.IntegrationTest.Asm;

/// <summary>Read-only live tests of the ASM inventory, its assets, sources and subscriptions.</summary>
[Collection(TenableTestGroup.Name)]
public class AsmInventoryReadTests(TenableFixture fixture)
{
	[Fact]
	public async Task Inventories_AreListedWithTheCurrentOne()
	{
		var ct = TestContext.Current.CancellationToken;
		var list = await fixture.Asm.Inventories.ListAsync(new InventoryListOptions { Limit = 5 }, ct);
		list.Inventories.Should().HaveCountLessThanOrEqualTo(5);
		list.CurrentInventory.Should().NotBeNull();

		var limit = await fixture.Asm.Inventories.GetAssetLimitAsync(ct);
		limit.Limit.Should().BePositive();
	}

	[Fact]
	public async Task Assets_ArePagedAndReadable()
	{
		var ct = TestContext.Current.CancellationToken;
		var page = await fixture.Asm.Inventories.ListAssetsAsync(5, null, [], ct);
		page.Assets.Should().HaveCountLessThanOrEqualTo(5);

		if (page.Assets.FirstOrDefault(a => !string.IsNullOrEmpty(a.Id)) is { } first)
		{
			var asset = await fixture.Asm.Assets.GetAsync(first.Id!, ct);
			asset.Id.Should().Be(first.Id);
			var byId = await fixture.Asm.Assets.ListAsync([first.Id!], "id", ct);
			byId.Should().Contain(a => a.Id == first.Id);
			var history = await fixture.Asm.Assets.GetHistoryAsync(first.Id!, ct);
			history.Events.Should().NotBeNull();
			var breakdown = await fixture.Asm.Assets.GetSeverityBreakdownAsync(first.Id!, ct);
			breakdown.SeverityRanking.Should().NotBeNull();
		}

		var archived = await fixture.Asm.Assets.ListArchivedAsync(5, null, [], ct);
		archived.Assets.Should().HaveCountLessThanOrEqualTo(5);
	}

	[Fact]
	public async Task Sources_AreListedAndReadable()
	{
		var ct = TestContext.Current.CancellationToken;
		var list = await fixture.Asm.Sources.ListAsync(5, null, ct);
		list.Sources.Should().HaveCountLessThanOrEqualTo(5);

		if (list.Sources is [var source, ..])
		{
			var page = await fixture.Asm.Sources.GetAsync(source.Id, 5, null, [], ct);
			page.Id.Should().Be(source.Id);
		}

		var records = await fixture.Asm.TxtRecords.SearchAsync(new TxtRecordSearchOptions { Limit = 5 }, [], ct);
		records.Records.Should().HaveCountLessThanOrEqualTo(5);
	}

	[Fact]
	public async Task Subscriptions_AreListedAndReadable()
	{
		var ct = TestContext.Current.CancellationToken;
		var subscriptions = await fixture.Asm.Subscriptions.ListAsync(ct);
		subscriptions.Should().OnlyContain(s => s.Id > 0);

		if (subscriptions is [var subscription, ..])
		{
			var page = await fixture.Asm.Subscriptions.GetAssetsAsync(subscription.Id, 5, null, ct);
			page.Assets.Should().HaveCountLessThanOrEqualTo(5);
			var recent = await fixture.Asm.Subscriptions.GetRecentAssetsAsync(subscription.Id, 5, null, ct);
			recent.Assets.Should().HaveCountLessThanOrEqualTo(5);
			var history = await fixture.Asm.Subscriptions.GetHistoryAsync(subscription.Id, ct);
			history.Days.Should().NotBeNull();
		}
	}

	[Fact]
	public async Task DashboardLogsAndSuggestions_AreReadable()
	{
		var ct = TestContext.Current.CancellationToken;
		var dashboard = await fixture.Asm.Dashboard.GetAsync("ipgeo.asn", true, [], ct);
		dashboard.Aggregations.Should().OnlyContain(a => a.Column == "ipgeo.asn");

		var logs = await fixture.Asm.Logs.ListAsync(new UserActionLogOptions { Limit = 5 }, [], ct);
		logs.Items.Should().HaveCountLessThanOrEqualTo(5);

		var count = await fixture.Asm.Suggestions.CountAsync(false, [], ct);
		count.Count.Should().BeGreaterThanOrEqualTo(0);
		var suggestions = await fixture.Asm.Suggestions.ListAsync(5, false, null, [], ct);
		suggestions.Suggestions.Should().HaveCountLessThanOrEqualTo(5);
	}

	[Fact]
	public async Task CloudKeys_AreListed()
	{
		var ct = TestContext.Current.CancellationToken;
		(await fixture.Asm.AwsKeys.ListAsync(ct)).Should().OnlyContain(k => k.Id > 0);
		(await fixture.Asm.AzureKeys.ListAsync(ct)).Should().OnlyContain(k => k.Id > 0);
		var cloudflare = await fixture.Asm.CloudflareKeys.ListAsync(ct);
		cloudflare.Should().OnlyContain(k => k.Id > 0);

		if (cloudflare is [var key, ..])
		{
			var zones = await fixture.Asm.CloudflareKeys.ListZonesAsync(key.Id, ct);
			zones.Zones.Should().NotBeNull();
		}
	}
}
