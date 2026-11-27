using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureApplicationSettingsTests
{
	private const string SettingsJson = """
		{"userRegistration": false, "activityLogsIsActive": true, "activityLogsRetentionDurationInMonth": 6, "tls": false,
		"emailSender": "alerts@example.com", "defaultProfileId": 1, "internalCertificate": "-----BEGIN CERTIFICATE-----",
		"telemetryEnabled": true, "ioaAutomaticConfiguration": true, "cloudStatisticsIsActive": true,
		"healthCheckGlobalStatusDisplayEnabled": true, "smtpServerAddress": "smtp.example.com", "smtpServerPort": 587,
		"smtpAccount": "mailer", "smtpAccountPassword": "fake-password", "smtpUseStartTLS": true, "smtpRelayId": 2,
		"smtpRelayUuid": "relay-uuid", "smtpAuthenticationMethod": "office365", "smtpOffice365TenantId": "tenant",
		"smtpOffice365ClientId": "client", "smtpOffice365Secret": "fake-secret", "smtpOffice365SenderEmail": "sender@example.com",
		"smtpOffice365SenderName": "Sender", "defaultRoleIds": [2, 3]}
		""";

	[Fact]
	public async Task Get_SendsGetAndReadsEverySetting()
	{
		var call = await CaptureIeAsync((c, ct) => c.ApplicationSettings.GetAsync(ct), SettingsJson);
		call.ShouldBe(HttpMethod.Get, "/api/application-settings");

		var settings = await ReadMappedAsync((c, ct) => c.ApplicationSettings.GetAsync(ct), SettingsJson);
		settings.SmtpServerPort.Should().Be(587);
		settings.DefaultRoleIds.Should().Equal(2, 3);
	}

	[Fact]
	public async Task Update_PatchesOnlyTheGivenSettings()
	{
		var request = new ApplicationSettingsUpdateRequest { ActivityLogsRetentionDurationInMonth = 3, SmtpUseStartTls = false, DefaultRoleIds = [2] };
		var call = await CaptureIeAsync((c, ct) => c.ApplicationSettings.UpdateAsync(request, ct), SettingsJson);
		call.ShouldBe(HttpMethod.Patch, "/api/application-settings", body: """{"defaultRoleIds":[2],"activityLogsRetentionDurationInMonth":3,"smtpUseStartTLS":false}""");

		var settings = await TestClient.ReadAsync<TenableIdentityExposureClient, ApplicationSettings>((c, ct) => c.ApplicationSettings.UpdateAsync(request, ct), SettingsJson);
		settings.ActivityLogsRetentionDurationInMonth.Should().Be(6);
	}

	[Fact]
	public Task Update_IsRefusedWhenReadOnly()
		=> ShouldRefuseIeAsync((c, ct) => c.ApplicationSettings.UpdateAsync(new ApplicationSettingsUpdateRequest { Tls = true }, ct), "PATCH", "api/application-settings");

	[Fact]
	public Task Update_BadRequest_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.ApplicationSettings.UpdateAsync(new ApplicationSettingsUpdateRequest(), ct), HttpStatusCode.BadRequest, "Invalid settings");
}
