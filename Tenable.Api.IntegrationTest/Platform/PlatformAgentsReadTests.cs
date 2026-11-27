using Tenable.Api.Platform.Models.Agents;
using Tenable.Api.Platform.Models.Credentials;
using Tenable.Api.Platform.Models.Paging;

namespace Tenable.Api.IntegrationTest.Platform;

/// <summary>Read-only live tests of the Platform agent, credential and exclusion groups. Nothing here writes.</summary>
[Collection(TenableTestGroup.Name)]
public class PlatformAgentsReadTests(TenableFixture fixture)
{
	[Fact]
	public async Task Agents_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var page = await fixture.Cloud.Platform.Agents.ListAsync(new AgentListOptions { Limit = 5 }, ct);
		page.Agents.Should().HaveCountLessThanOrEqualTo(5);

		if (page.Agents.FirstOrDefault(a => a.Id is not null) is { } first)
		{
			var agent = await fixture.Cloud.Platform.Agents.GetAsync(first.Id!.Value, ct);
			agent.Id.Should().Be(first.Id);
		}

		var summary = await fixture.Cloud.Platform.Agents.GetSafeModeSummaryAsync(ct);
		summary.Should().NotBeNull();
	}

	[Fact]
	public async Task AgentGroups_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var list = await fixture.Cloud.Platform.AgentGroups.ListAsync(ct);
		if (list.Groups.FirstOrDefault(g => g.Id is not null) is { } first)
		{
			var group = await fixture.Cloud.Platform.AgentGroups.GetAsync(first.Id!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture), new AgentListOptions { Limit = 5 }, ct);
			group.Id.Should().Be(first.Id);

			var agents = await fixture.Cloud.Platform.Agents.ListByGroupAsync(first.Id.Value, new AgentListOptions { Limit = 5 }, ct);
			agents.Agents.Should().HaveCountLessThanOrEqualTo(5);
		}
	}

	[Fact]
	public async Task AgentConfigAndExclusions_AreRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var config = await fixture.Cloud.Platform.AgentConfig.GetAsync(ct);
		config.Should().NotBeNull();

		var exclusions = await fixture.Cloud.Platform.AgentExclusions.ListAsync(ct);
		if (exclusions.Exclusions.FirstOrDefault(e => e.Id is not null) is { } first)
		{
			var exclusion = await fixture.Cloud.Platform.AgentExclusions.GetAsync(first.Id!.Value, ct);
			exclusion.Id.Should().Be(first.Id);
		}
	}

	[Fact]
	public async Task Credentials_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var types = await fixture.Cloud.Platform.Credentials.ListTypesAsync(ct);
		types.Credentials.Should().NotBeEmpty();

		var page = await fixture.Cloud.Platform.Credentials.ListAsync(new CredentialListOptions { Limit = 5 }, ct);
		if (page.Credentials.FirstOrDefault(c => !string.IsNullOrEmpty(c.Uuid)) is { } first)
		{
			var details = await fixture.Cloud.Platform.Credentials.GetAsync(first.Uuid!, ct);
			details.Name.Should().Be(first.Name);
		}
	}

	[Fact]
	public async Task Exclusions_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var list = await fixture.Cloud.Platform.Exclusions.ListAsync(new PlatformListOptions { Limit = 5 }, ct);
		list.Exclusions.Should().HaveCountLessThanOrEqualTo(5);

		if (list.Exclusions.FirstOrDefault(e => !string.IsNullOrEmpty(e.Uuid)) is { } first)
		{
			var exclusion = await fixture.Cloud.Platform.Exclusions.GetAsync(first.Uuid!, ct);
			exclusion.Uuid.Should().Be(first.Uuid);
		}
	}
}
