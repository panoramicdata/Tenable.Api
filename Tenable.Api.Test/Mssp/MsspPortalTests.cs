using System.Net;
using Tenable.Api.Mssp.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Mssp;

public class MsspPortalTests
{
	[Fact]
	public async Task GetDashboardWidget_SendsWidgetAndReadsLicensingData()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Portal.GetDashboardWidgetAsync(DashboardWidget.CustomerLicensingData, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/mssp/dashboard", "?widget=customer_licensing_data");

		var data = await TestClient.ReadAsync<TenableCloudClient, DashboardWidgetData>(
			(c, ct) => c.Mssp.Portal.GetDashboardWidgetAsync(DashboardWidget.CustomerLicensingData, ct),
			$$$"""{"customer_licensing_data": {"accounts": [{{{MsspAccountsTests.AccountJson}}}]}}""");
		data.CustomerLicensingData!.Accounts.Should().ContainSingle().Which.Should().BeEquivalentTo(MsspAccountsTests.ExpectedAccount);
		data.ScanResults.Should().BeEmpty();
	}

	[Fact]
	public async Task GetDashboardWidget_ReadsScanResults()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Portal.GetDashboardWidgetAsync(DashboardWidget.ScanResults, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/mssp/dashboard", "?widget=scan_results");

		const string json = """
			{"scan_results": [{"child_container_uuid": "728774a4-d7a7-4d14-aff9-5f4a51665e6c", "child_container_name": "example account",
			"created_date": 1765568738, "modified_date": 1769545153, "scan_status_count": {
				"days_all": {"running_scans_count": "1", "aborted_scans_count": "4", "completed_scans_count": "39", "canceled_scans_count": "0"},
				"days7": {"running_scans_count": "2"}, "days30": {"aborted_scans_count": "3"}, "days90": {"completed_scans_count": "38"},
				"days180": {"canceled_scans_count": "5"}, "days365": {"running_scans_count": "6"}}}]}
			""";
		var data = await TestClient.ReadAsync<TenableCloudClient, DashboardWidgetData>((c, ct) => c.Mssp.Portal.GetDashboardWidgetAsync(DashboardWidget.ScanResults, ct), json);
		data.CustomerLicensingData.Should().BeNull();
		data.ScanResults.Should().ContainSingle().Which.Should().BeEquivalentTo(new ChildScanResults
		{
			ChildContainerUuid = Guid.Parse("728774a4-d7a7-4d14-aff9-5f4a51665e6c"),
			ChildContainerName = "example account",
			CreatedDate = DateTimeOffset.FromUnixTimeSeconds(1765568738),
			ModifiedDate = DateTimeOffset.FromUnixTimeSeconds(1769545153),
			ScanStatusCount = new ScanStatusPeriods
			{
				AllTime = new ScanStatusCount { Running = 1, Aborted = 4, Completed = 39, Canceled = 0 },
				Days7 = new ScanStatusCount { Running = 2 },
				Days30 = new ScanStatusCount { Aborted = 3 },
				Days90 = new ScanStatusCount { Completed = 38 },
				Days180 = new ScanStatusCount { Canceled = 5 },
				Days365 = new ScanStatusCount { Running = 6 }
			}
		});
	}

	[Fact]
	public async Task ListAccountFilters_ReadsFilters()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Portal.ListAccountFiltersAsync(ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/filters/mssp/accounts");

		const string json = """
			{"wildcard_fields": ["container_name", "notes"], "filters": [
				{"name": "license_expiration_date", "readable_name": "License Expiring", "group_name": null, "operators": ["lte", "gt"],
				"control": {"readable_regex": "Enter no. of days", "type": "entry", "regex": "^[0-9]+$", "maxlength": 6}},
				{"name": "licensed_apps", "readable_name": "Licensed Apps", "operators": ["eq"],
				"control": {"type": "dropdown_multi", "maxlength": "10", "list": [{"name": "WAS", "id": "was"}]}}]}
			""";
		var filters = await TestClient.ReadAsync<TenableCloudClient, AccountFilters>((c, ct) => c.Mssp.Portal.ListAccountFiltersAsync(ct), json);
		filters.Should().BeEquivalentTo(new AccountFilters
		{
			WildcardFields = ["container_name", "notes"],
			Filters =
			[
				new AccountFilter
				{
					Name = "license_expiration_date",
					ReadableName = "License Expiring",
					Operators = ["lte", "gt"],
					Control = new AccountFilterControl { ReadableRegex = "Enter no. of days", Type = "entry", Regex = "^[0-9]+$", MaxLength = "6" }
				},
				new AccountFilter
				{
					Name = "licensed_apps",
					ReadableName = "Licensed Apps",
					Operators = ["eq"],
					Control = new AccountFilterControl { Type = "dropdown_multi", MaxLength = "10", Choices = [new AccountFilterChoice { Name = "WAS", Id = "was" }] }
				}
			]
		});
	}

	[Fact]
	public async Task GetLicense_ReadsQuotedCounts()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Portal.GetLicenseAsync(ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/mssp/license");

		var license = await TestClient.ReadAsync<TenableCloudClient, MsspLicense>((c, ct) => c.Mssp.Portal.GetLicenseAsync(ct), """{"license_used": "195484", "license_purchased": "200000"}""");
		license.Should().BeEquivalentTo(new MsspLicense { LicenseUsed = 195484, LicensePurchased = 200000 });
	}

	[Fact]
	public async Task GetPartnerDetails_ReadsPartnerDistributorsAndProducts()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Portal.GetPartnerDetailsAsync(ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/mssp/partner/details");

		const string json = """
			{"partner": {"id": "001We0000024vrNIAQ", "name": "Partner_1", "lms_customer_id": "629774", "contact_email": "partner@example.com"},
			"distributor": [{"id": "0013a00001nzGalAAE", "name": "Example Networks Ltd", "lms_customer_id": "68062", "countries": ["US", "CA"]}],
			"products": [{"name": "Tenable Vulnerability Management", "sku": "TIOVM", "minQuantity": 1011, "maxQuantity": 1111}]}
			""";
		var details = await TestClient.ReadAsync<TenableCloudClient, MsspPartnerDetails>((c, ct) => c.Mssp.Portal.GetPartnerDetailsAsync(ct), json);
		details.Should().BeEquivalentTo(new MsspPartnerDetails
		{
			Partner = new MsspPartner { Id = "001We0000024vrNIAQ", Name = "Partner_1", LmsCustomerId = "629774", ContactEmail = "partner@example.com" },
			Distributors = [new MsspDistributor { Id = "0013a00001nzGalAAE", Name = "Example Networks Ltd", LmsCustomerId = "68062", Countries = ["US", "CA"] }],
			Products = [new MsspProduct { Name = "Tenable Vulnerability Management", Sku = "TIOVM", MinQuantity = 1011, MaxQuantity = 1111 }]
		});
	}

	[Fact]
	public Task Unauthorized_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.Portal.GetLicenseAsync(ct),
			HttpStatusCode.Unauthorized,
			"""{"error": "Invalid Credentials"}""",
			"Invalid Credentials");
}
