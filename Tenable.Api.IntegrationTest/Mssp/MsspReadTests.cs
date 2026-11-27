using Tenable.Api.Mssp.Models;

namespace Tenable.Api.IntegrationTest.Mssp;

[Collection(TenableTestGroup.Name)]
public class MsspReadTests(TenableFixture fixture)
{
	[Fact]
	public async Task Accounts_AreListedWithTheirDetailsDomainsAndLinks()
	{
		var ct = TestContext.Current.CancellationToken;
		var accounts = await fixture.Cloud.Mssp.Accounts.ListAsync(null, ct);
		accounts.Accounts.Should().OnlyContain(a => a.Uuid != null);

		if (accounts.Accounts is [{ Uuid: { } id }, ..])
		{
			(await fixture.Cloud.Mssp.Accounts.GetAsync(id, ct)).Uuid.Should().Be(id);
			(await fixture.Cloud.Mssp.Accounts.ListDomainsAsync(id, ct)).Domains.Should().NotBeNull();
			(await fixture.Cloud.Mssp.Domains.GetAsync(id, ct)).Domains.Should().NotBeNull();
			(await fixture.Cloud.Mssp.ResourceLinks.ListAsync(id, ct)).ResourceLinks.Should().NotBeNull();
		}
	}

	[Fact]
	public async Task AccountGroups_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var groups = await fixture.Cloud.Mssp.AccountGroups.ListAsync(ct);

		if (groups is [{ AccountGroupUuid: { } id }, ..])
		{
			(await fixture.Cloud.Mssp.AccountGroups.GetAsync(id, ct)).AccountGroupUuid.Should().Be(id);
		}
	}

	[Fact]
	public async Task Logos_AreListedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var logos = await fixture.Cloud.Mssp.Logos.ListAsync(ct);

		if (logos.Logos is [{ Uuid: { } text }, ..] && Guid.TryParse(text, out var id))
		{
			(await fixture.Cloud.Mssp.Logos.GetAsync(id, ct)).Uuid.Should().Be(text);
			(await fixture.Cloud.Mssp.Logos.DownloadBase64Async(id, ct)).Should().StartWith("data:image/png;base64,");
			using var png = await fixture.Cloud.Mssp.Logos.DownloadPngAsync(id, ct);
			(await png.ReadAsByteArrayAsync(ct)).Should().NotBeEmpty();
		}
	}

	[Fact]
	public async Task PortalInformation_IsRead()
	{
		var ct = TestContext.Current.CancellationToken;

		(await fixture.Cloud.Mssp.Portal.GetLicenseAsync(ct)).LicenseUsed.Should().BeGreaterThanOrEqualTo(0);
		(await fixture.Cloud.Mssp.Portal.ListAccountFiltersAsync(ct)).Filters.Should().NotBeEmpty();
		(await fixture.Cloud.Mssp.Portal.GetPartnerDetailsAsync(ct)).Products.Should().NotBeNull();
		(await fixture.Cloud.Mssp.Portal.GetDashboardWidgetAsync(DashboardWidget.CustomerLicensingData, ct)).CustomerLicensingData.Should().NotBeNull();
		(await fixture.Cloud.Mssp.Domains.ListAsync(ct)).Should().NotBeNull();
	}
}
