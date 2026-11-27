using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IntegrationTest.IdentityExposure;

/// <summary>
/// Read-only live tests of Identity Exposure. Operations that return secrets (API key, report access token, relay linking
/// key, LDAP, SAML and application settings), that sign in, or that act despite being GETs (test messages, SAML
/// certificate generation) are deliberately not called here.
/// </summary>
[Collection(TenableTestGroup.Name)]
public partial class IdentityExposureReadTests(TenableFixture fixture)
{
	private static CancellationToken Ct => TestContext.Current.CancellationToken;

	private TenableIdentityExposureClient Client => fixture.IdentityExposure;

	private static T? FirstOf<T>(IReadOnlyList<T> items)
		where T : class
		=> items.Count > 0 ? items[0] : null;

	[Fact]
	public async Task About_IsRead()
	{
		var about = await Client.About.GetAsync(Ct);

		about.Version.Should().NotBeNullOrEmpty();
	}

	[Fact]
	public async Task Infrastructures_AreListedAndRead()
	{
		var infrastructures = await Client.Infrastructures.ListAsync(Ct);
		infrastructures.Should().OnlyContain(i => i.Id > 0);

		if (FirstOf(infrastructures) is { } infrastructure)
		{
			(await Client.Infrastructures.GetAsync(infrastructure.Id, Ct)).Id.Should().Be(infrastructure.Id);
			var directories = await Client.Directories.ListByInfrastructureAsync(infrastructure.Id, Ct);
			directories.Should().OnlyContain(d => d.InfrastructureId == infrastructure.Id);
		}
	}

	[Fact]
	public async Task Directories_AreListedAndRead()
	{
		var directories = await Client.Directories.ListAsync(Ct);
		directories.Should().OnlyContain(d => d.Id > 0);

		if (FirstOf(directories) is { } directory)
		{
			(await Client.Directories.GetAsync(directory.Id, Ct)).Id.Should().Be(directory.Id);
			(await Client.Directories.GetByInfrastructureAsync(directory.InfrastructureId!.Value, directory.Id, Ct)).Id.Should().Be(directory.Id);
		}
	}

	[Fact]
	public async Task Profiles_AreListedAndRead()
	{
		var profiles = await Client.Profiles.ListAsync(Ct);
		profiles.Should().NotBeEmpty("every instance has the default Tenable profile");

		var profile = await Client.Profiles.GetAsync(profiles[0].Id, Ct);
		profile.Id.Should().Be(profiles[0].Id);
		(await Client.Topology.GetAsync(profile.Id, Ct)).Infrastructures.Should().NotBeNull();
	}

	[Fact]
	public async Task Categories_AreListedAndRead()
	{
		var categories = await Client.Categories.ListAsync(Ct);

		if (FirstOf(categories) is { } category)
		{
			(await Client.Categories.GetAsync(category.Id, Ct)).Name.Should().Be(category.Name);
		}
	}

	[Fact]
	public async Task Dashboards_AndWidgets_AreListedAndRead()
	{
		var dashboards = await Client.Dashboards.ListAsync(Ct);

		if (FirstOf(dashboards) is { } dashboard)
		{
			(await Client.Dashboards.GetAsync(dashboard.Id, Ct)).Id.Should().Be(dashboard.Id);
			var widgets = await Client.Widgets.ListAsync(dashboard.Id, Ct);
			if (FirstOf(widgets) is { } widget)
			{
				(await Client.Widgets.GetAsync(dashboard.Id, widget.Id, Ct)).Id.Should().Be(widget.Id);
				(await Client.Widgets.GetOptionsAsync(dashboard.Id, widget.Id, Ct)).Should().NotBeNull();
			}
		}
	}

	[Fact]
	public async Task Users_RolesAndPreferences_AreRead()
	{
		var me = await Client.Users.WhoAmIAsync(Ct);
		me.Id.Should().BePositive();

		(await Client.Users.ListAsync(Ct)).Should().Contain(u => u.Id == me.Id);
		(await Client.Users.GetAsync(me.Id, Ct)).Id.Should().Be(me.Id);
		(await Client.Preferences.GetAsync(Ct)).Should().NotBeNull();

		var roles = await Client.Roles.ListAsync(Ct);
		if (FirstOf(roles) is { } role)
		{
			(await Client.Roles.GetAsync(role.Id, Ct)).Id.Should().Be(role.Id);
		}
	}

	[Fact]
	public async Task License_AndLockoutPolicy_AreRead()
	{
		(await Client.License.GetAsync(Ct)).CustomerName.Should().NotBeNullOrEmpty();
		(await Client.License.GetProductAssociationAsync(Ct)).Should().NotBeNull();
		(await Client.LockoutPolicy.GetAsync(Ct)).Should().NotBeNull();
	}

	[Fact]
	public async Task Notifiers_AreListedAndRead()
	{
		var syslogs = await Client.Syslogs.ListAsync(Ct);
		if (FirstOf(syslogs) is { } syslog)
		{
			(await Client.Syslogs.GetAsync(syslog.Id, Ct)).Id.Should().Be(syslog.Id);
		}

		var emails = await Client.EmailNotifiers.ListAsync(Ct);
		if (FirstOf(emails) is { } email)
		{
			(await Client.EmailNotifiers.GetAsync(email.Id, Ct)).Id.Should().Be(email.Id);
		}
	}

	[Fact]
	public async Task Alerts_AreListedAndRead()
	{
		var profiles = await Client.Profiles.ListAsync(Ct);
		var alerts = await Client.Alerts.ListAsync(profiles[0].Id, new AlertListOptions { PerPage = 5 }, Ct);
		alerts.Should().HaveCountLessThanOrEqualTo(5);

		if (FirstOf(alerts) is { } alert)
		{
			(await Client.Alerts.GetAsync(alert.Id, Ct)).Id.Should().Be(alert.Id);
		}
	}
}
