using System.Net;
using Tenable.Api.Platform.Models.Server;

namespace Tenable.Api.Test.Platform;

public class PlatformServerTests
{
	private const string PropertiesJson = """
		{"limitEnabled": false, "region": "US East", "loaded_plugin_set": "201812271241", "server_uuid": "b6a6d233-9f14-4ce9-b4cf-7440e027cf5c",
		"update": {"href": null, "new_version": false, "restart": true}, "expiration": 1772085600, "nessus_ui_version": "11.0.52",
		"nessus_type": "Nessus Cloud", "notifications": ["maintenance"], "expiration_time": 60,
		"license": {"type": "ep", "enterprise_pause": false, "expiration_date": 1772085600, "ips": 1024, "agents": 512, "users": 10, "scanners": 2,
			"evaluation": false, "hide_classic_ui": true, "tenable_one_mode": "enterprise", "export_storage_quota": 10737418240,
			"export_max_expiration_delay": 30, "scanners_used": 1, "agents_used": 7,
			"apps": {"was": {"display_name": "Web App Scanning", "enabled": true, "expired": false, "mode": "eval", "expiration_date": 1770223901,
				"link": "/was", "ordinal": 3, "assets": -1, "agents": 5, "users": 4, "ratio": 0.5, "resources": 6, "asset_limit": 100,
				"max_active_user": 9, "concurrent_scan_limit": 2, "web_assets": 8, "ui_mode": "NEW", "activation_code": "ABCD-1234",
				"version": 2, "evaluation": true, "refresh_frequency": "2weeks", "monthly_weighted_token_quota": 1000,
				"vm_expiration_date": 1770223902, "agents_expiration_date": 1770223903}}},
		"enterprise": true, "analytics": {"key": "8fbd8613-075b-4dff-99c9-ea5decc0b7cf", "enabled": true, "site_id": "us-2b"},
		"msp": true, "server_build": "C20023", "force_ui_reload": true,
		"capabilities": {"multi_user": "full", "multi_scanner": true, "report_email_config": true, "two_factor": {"twilio": true, "smtp": false}},
		"plugin_set": "201812271242", "idle_timeout": "30", "nessus_ui_build": "161", "scanner_boottime": 1766116536,
		"evaluation": {"limitEnabled": true, "scans": 3, "targets": 25}, "container_db_version": "10.43.0", "login_banner": null,
		"server_version": "6.9.1", "captchaWidgetId": "widget-1", "site_id": "us-2b"}
		""";

	[Fact]
	public async Task GetProperties_GetsAndReadsEveryField()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Server.GetPropertiesAsync(ct), PropertiesJson);
		call.ShouldBe(HttpMethod.Get, "/server/properties");

		var properties = await TestClient.ReadAsync<TenableCloudClient, ServerProperties>((c, ct) => c.Platform.Server.GetPropertiesAsync(ct), PropertiesJson);
		properties.Should().BeEquivalentTo(new ServerProperties
		{
			LimitEnabled = false,
			Region = "US East",
			LoadedPluginSet = "201812271241",
			ServerUuid = "b6a6d233-9f14-4ce9-b4cf-7440e027cf5c",
			Update = new ServerUpdate { Href = null, NewVersion = false, Restart = true },
			Expiration = DateTimeOffset.FromUnixTimeSeconds(1772085600),
			NessusUiVersion = "11.0.52",
			NessusType = "Nessus Cloud",
			Notifications = ["maintenance"],
			ExpirationTime = 60,
			License = ExpectedLicense(),
			Enterprise = true,
			Analytics = new ServerAnalytics { Key = "8fbd8613-075b-4dff-99c9-ea5decc0b7cf", Enabled = true, SiteId = "us-2b" },
			Msp = true,
			ServerBuild = "C20023",
			ForceUiReload = true,
			Capabilities = new ServerCapabilities
			{
				MultiUser = "full",
				MultiScanner = true,
				ReportEmailConfig = true,
				TwoFactor = new ServerTwoFactorMethods { Twilio = true, Smtp = false }
			},
			PluginSet = "201812271242",
			IdleTimeout = "30",
			NessusUiBuild = "161",
			ScannerBootTime = DateTimeOffset.FromUnixTimeSeconds(1766116536),
			Evaluation = new ServerEvaluation { LimitEnabled = true, Scans = 3, Targets = 25 },
			ContainerDbVersion = "10.43.0",
			LoginBanner = null,
			ServerVersion = "6.9.1",
			CaptchaWidgetId = "widget-1",
			SiteId = "us-2b"
		});
	}

	[Fact]
	public async Task GetStatus_GetsAndReadsStatus()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Server.GetStatusAsync(ct), """{"code": 200, "status": "ready"}""");
		call.ShouldBe(HttpMethod.Get, "/server/status");

		var status = await ReadWhenReadOnlyAsync<TenableCloudClient, ServerStatus>((c, ct) => c.Platform.Server.GetStatusAsync(ct), """{"code": 200, "status": "ready"}""");
		status.Should().BeEquivalentTo(new ServerStatus { Code = 200, Status = "ready" });
	}

	[Fact]
	public Task Unauthorized_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Server.GetStatusAsync(ct),
			HttpStatusCode.Unauthorized,
			"""{"error": "Invalid Credentials"}""",
			"Invalid Credentials");

	private static ServerLicense ExpectedLicense() => new()
	{
		Type = "ep",
		EnterprisePause = false,
		ExpirationDate = DateTimeOffset.FromUnixTimeSeconds(1772085600),
		Ips = 1024,
		Agents = 512,
		Users = 10,
		Scanners = 2,
		Evaluation = false,
		HideClassicUi = true,
		TenableOneMode = "enterprise",
		ExportStorageQuota = 10737418240,
		ExportMaxExpirationDelay = 30,
		ScannersUsed = 1,
		AgentsUsed = 7,
		Apps = new Dictionary<string, ServerLicensedApp>
		{
			["was"] = new()
			{
				DisplayName = "Web App Scanning",
				Enabled = true,
				Expired = false,
				Mode = "eval",
				ExpirationDate = DateTimeOffset.FromUnixTimeSeconds(1770223901),
				Link = "/was",
				Ordinal = 3,
				Assets = -1,
				Agents = 5,
				Users = 4,
				Ratio = 0.5,
				Resources = 6,
				AssetLimit = 100,
				MaxActiveUser = 9,
				ConcurrentScanLimit = 2,
				WebAssets = 8,
				UiMode = "NEW",
				ActivationCode = "ABCD-1234",
				Version = 2,
				Evaluation = true,
				RefreshFrequency = "2weeks",
				MonthlyWeightedTokenQuota = 1000,
				VmExpirationDate = DateTimeOffset.FromUnixTimeSeconds(1770223902),
				AgentsExpirationDate = DateTimeOffset.FromUnixTimeSeconds(1770223903)
			}
		}
	};
}
