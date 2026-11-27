using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.Test.Core;

/// <summary>GETs that act (send a message, replace a certificate) are refused by a read-only client like any write.</summary>
public class ActingGetTests
{
	[Fact]
	public Task IdentityExposure_GenerateCertificate_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync<TenableIdentityExposureClient>(
			(c, ct) => c.SamlConfiguration.GenerateCertificateAsync(ct), "GET", "api/saml-configuration/generate-certificate");

	[Fact]
	public Task IdentityExposure_SyslogTestMessage_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync<TenableIdentityExposureClient>(
			(c, ct) => c.Syslogs.SendSavedTestAsync(3, ct), "GET", "api/syslogs/test-message/3");

	[Fact]
	public Task IdentityExposure_EmailTestMessage_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync<TenableIdentityExposureClient>(
			(c, ct) => c.EmailNotifiers.SendSavedTestAsync(4, ct), "GET", "api/email-notifiers/test-message/4");

	[Fact]
	public Task Platform_AzureArmTemplate_IsStillSentWhenReadOnly()
		=> ReadWhenReadOnlyAsync<TenableCloudClient, System.Text.Json.JsonElement>(
			(c, ct) => c.Platform.CloudConnectors.GetArmTemplateAsync("c1", ct), "{}");

	[Fact]
	public Task Enclave_ScannerDownload_IsStillSentWhenReadOnly()
		=> ReadWhenReadOnlyAsync<TenableEnclaveClient, HttpContent>(
			(c, ct) => c.Scanners.DownloadAsync("s1", ct), "{}");

	[Fact]
	public async Task IdentityExposure_AGetThatOnlyReads_IsStillSentWhenReadOnly()
	{
		var syslog = await ReadWhenReadOnlyAsync<TenableIdentityExposureClient, Syslog>((c, ct) => c.Syslogs.GetAsync(3, ct), "{}");

		syslog.Should().NotBeNull();
	}
}
