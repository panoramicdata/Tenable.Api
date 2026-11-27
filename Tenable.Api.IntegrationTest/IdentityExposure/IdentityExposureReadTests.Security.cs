using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IntegrationTest.IdentityExposure;

public partial class IdentityExposureReadTests
{
	[Fact]
	public async Task Checkers_ReasonsAndOptions_AreRead()
	{
		var checkers = await Client.Checkers.ListAsync(Ct);
		if (FirstOf(checkers) is not { } checker)
		{
			return;
		}

		(await Client.Checkers.GetAsync(checker.Id, Ct)).Id.Should().Be(checker.Id);
		var profiles = await Client.Profiles.ListAsync(Ct);
		(await Client.CheckerOptions.ListAsync(profiles[0].Id, checker.Id, OptionStage.Applied, Ct)).Should().OnlyContain(o => o.CheckerId == checker.Id);
		(await Client.Reasons.ListByCheckerAsync(profiles[0].Id, checker.Id, Ct)).Should().NotBeNull();

		var reasons = await Client.Reasons.ListAsync(Ct);
		if (FirstOf(reasons) is { } reason)
		{
			(await Client.Reasons.GetAsync(reason.Id, Ct)).Id.Should().Be(reason.Id);
		}
	}

	[Fact]
	public async Task Deviances_AreListedSearchedAndRead()
	{
		var directories = await Client.Directories.ListAsync(Ct);
		if (FirstOf(directories) is not { } directory)
		{
			return;
		}

		var deviances = await Client.Deviances.ListAsync(directory.InfrastructureId!.Value, directory.Id, new DevianceListOptions { PerPage = 5 }, Ct);
		deviances.Should().HaveCountLessThanOrEqualTo(5);
		if (FirstOf(deviances) is { } deviance)
		{
			(await Client.Deviances.GetAsync(directory.Id, deviance.Id, Ct)).Id.Should().Be(deviance.Id);
			var found = await Client.Deviances.SearchByCheckerAsync(
				deviance.ProfileId!.Value,
				deviance.CheckerId!.Value,
				new DevianceCheckerSearchRequest { Expression = new SearchExpression() },
				new DeviancePageOptions { PerPage = 5 },
				Ct);
			found.Should().OnlyContain(d => d.CheckerId == deviance.CheckerId);
			(await Client.AdObjects.GetAsync(directory.Id, deviance.AdObjectId!.Value, Ct)).Id.Should().Be(deviance.AdObjectId);
		}

		(await Client.Deviances.ListChangedAsync(new ChangedDevianceOptions { BatchSize = 5 }, Ct)).Should().NotBeNull();
	}

	[Fact]
	public async Task Scores_AreListed()
	{
		var profiles = await Client.Profiles.ListAsync(Ct);

		var scores = await Client.Scores.ListAsync(profiles[0].Id, null, Ct);

		scores.Should().OnlyContain(s => s.DirectoryId > 0);
	}

	[Fact]
	public async Task AttackTypes_AndConfiguration_AreRead()
	{
		var types = await Client.AttackTypes.ListAsync(Ct);
		types.Should().OnlyContain(t => t.Id > 0);

		var configuration = await Client.AttackTypeConfiguration.GetAsync(Ct);
		configuration.Configuration.Should().OnlyContain(c => c.AttackTypeId > 0);
	}
}
