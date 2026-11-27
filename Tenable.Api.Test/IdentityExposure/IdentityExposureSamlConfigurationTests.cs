using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureSamlConfigurationTests
{
	private const string SamlJson = """
		{"enabled": true, "providerLoginUrl": "https://idp.example.com/sso", "signatureCertificate": "MIIC-signature", "activateCreatedUsers": true,
		"encryptionCertificate": "MIIC-encryption", "serviceProviderUrl": "https://customer.tenable.ad/saml", "assertEndpoint": "https://customer.tenable.ad/saml/assert",
		"allowedGroups": [{"name": "TenableUsers", "defaultRoleIds": [2], "defaultProfileId": 1}]}
		""";

	[Fact]
	public async Task Get_SendsGetAndReadsSettings()
	{
		var call = await CaptureIeAsync((c, ct) => c.SamlConfiguration.GetAsync(ct), SamlJson);
		call.ShouldBe(HttpMethod.Get, "/api/saml-configuration");

		var settings = await ReadMappedAsync((c, ct) => c.SamlConfiguration.GetAsync(ct), SamlJson);
		settings.AssertEndpoint.Should().Be("https://customer.tenable.ad/saml/assert");
	}

	[Fact]
	public async Task Update_PatchesSettingsAndIsRefusedWhenReadOnly()
	{
		var request = new SamlConfigurationUpdateRequest
		{
			Enabled = true,
			ProviderLoginUrl = "https://idp.example.com/sso",
			SignatureCertificate = "MIIC-signature",
			ActivateCreatedUsers = false,
			AllowedGroups = [new AllowedGroup { Name = "TenableUsers", DefaultProfileId = 1, DefaultRoleIds = [2] }]
		};
		var call = await CaptureIeAsync((c, ct) => c.SamlConfiguration.UpdateAsync(request, ct), SamlJson);
		call.ShouldBe(
			HttpMethod.Patch,
			"/api/saml-configuration",
			body: """{"allowedGroups":[{"name":"TenableUsers","defaultRoleIds":[2],"defaultProfileId":1}],"enabled":true,"providerLoginUrl":"https://idp.example.com/sso","signatureCertificate":"MIIC-signature","activateCreatedUsers":false}""");

		await ShouldRefuseIeAsync((c, ct) => c.SamlConfiguration.UpdateAsync(request, ct), "PATCH", "api/saml-configuration");
	}

	[Fact]
	public async Task GenerateCertificate_SendsGetAndReadsCertificate()
	{
		const string Json = """{"encryptionCertificate": "MIIC-new"}""";
		var call = await CaptureIeAsync((c, ct) => c.SamlConfiguration.GenerateCertificateAsync(ct), Json);
		call.ShouldBe(HttpMethod.Get, "/api/saml-configuration/generate-certificate");

		var certificate = await ReadMappedAsync((c, ct) => c.SamlConfiguration.GenerateCertificateAsync(ct), Json);
		certificate.EncryptionCertificate.Should().Be("MIIC-new");
	}

	[Fact]
	public Task Get_Forbidden_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.SamlConfiguration.GetAsync(ct), HttpStatusCode.Forbidden, "Missing permission read:saml-configuration");
}
