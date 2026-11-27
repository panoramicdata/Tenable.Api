using Tenable.Api.Platform.Models.Paging;
using Tenable.Api.Platform.Models.RecastRules;
using Tenable.Api.Platform.Models.Tags;

namespace Tenable.Api.IntegrationTest.Platform;

[Collection(TenableTestGroup.Name)]
public class PlatformSettingsReadTests(TenableFixture fixture)
{
	[Fact]
	public async Task CloudConnectors_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var list = await fixture.Cloud.Platform.CloudConnectors.ListAsync(new PlatformListOptions { Limit = 5 }, ct);
		list.Connectors.Should().HaveCountLessThanOrEqualTo(5);

		if (list.Connectors.FirstOrDefault(c => c.Id is not null) is { } first)
		{
			var connector = await fixture.Cloud.Platform.CloudConnectors.GetAsync(first.Id!, ct);
			connector.Connector!.Id.Should().Be(first.Id);
		}
	}

	[Fact]
	public async Task RecastRules_AreSearchedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var filters = await fixture.Cloud.Platform.RecastRules.ListFiltersAsync(ct);
		filters.Should().NotBeEmpty();

		var page = await fixture.Cloud.Platform.RecastRules.SearchAsync(new RecastRuleSearchRequest { Limit = 5 }, ct);
		if (page.Rules.FirstOrDefault(r => r.RuleId is not null) is { } first)
		{
			var rule = await fixture.Cloud.Platform.RecastRules.GetAsync(first.RuleId!, ct);
			rule.RuleId.Should().Be(first.RuleId);
		}
	}

	[Fact]
	public async Task Tags_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var categories = await fixture.Cloud.Platform.Tags.ListCategoriesAsync(new PlatformFilteredListOptions { Limit = 5 }, ct);
		if (categories.Categories.FirstOrDefault(c => c.Uuid is not null) is { } category)
		{
			(await fixture.Cloud.Platform.Tags.GetCategoryAsync(Guid.Parse(category.Uuid!), ct)).Uuid.Should().Be(category.Uuid);
		}

		var values = await fixture.Cloud.Platform.Tags.ListValuesAsync(new TagValueListOptions { Limit = 5 }, ct);
		if (values.Values.FirstOrDefault(v => v.Uuid is not null) is { } value)
		{
			(await fixture.Cloud.Platform.Tags.GetValueAsync(Guid.Parse(value.Uuid!), ct)).Uuid.Should().Be(value.Uuid);
			(await fixture.Cloud.Platform.Tags.ListExclusionsAsync(Guid.Parse(value.Uuid!), null, ct)).ExcludedTargets.Should().NotBeNull();
		}

		var filters = await fixture.Cloud.Platform.Tags.ListAssetFiltersAsync(ct);
		filters.Filters.Should().NotBeEmpty();
	}
}
