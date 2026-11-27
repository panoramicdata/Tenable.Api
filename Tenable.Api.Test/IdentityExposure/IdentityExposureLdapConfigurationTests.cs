using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureLdapConfigurationTests
{
	private const string LdapJson = """
		{"enabled": true, "url": "ldaps://dc01.example.com:636", "searchUserDN": "CN=svc,DC=example,DC=com", "searchUserPassword": "fake-password",
		"userSearchBase": "DC=example,DC=com", "userSearchFilter": "(sAMAccountName={{login}})", "enableSaslBinding": false, "relayId": 2,
		"allowedGroups": [{"name": "TenableAdmins", "defaultRoleIds": [1], "defaultProfileId": 1}], "relayUuid": "relay-1"}
		""";

	[Fact]
	public async Task Get_SendsGetAndReadsSettings()
	{
		var call = await CaptureIeAsync((c, ct) => c.LdapConfiguration.GetAsync(ct), LdapJson);
		call.ShouldBe(HttpMethod.Get, "/api/ldap-configuration");

		var settings = await ReadMappedAsync((c, ct) => c.LdapConfiguration.GetAsync(ct), LdapJson);
		settings.AllowedGroups.Should().ContainSingle().Which.DefaultRoleIds.Should().Equal(1);
	}

	[Fact]
	public async Task Update_PatchesSettingsAndIsRefusedWhenReadOnly()
	{
		var request = new LdapConfigurationUpdateRequest
		{
			Enabled = true,
			Url = "ldaps://dc01.example.com:636",
			SearchUserDn = "CN=svc,DC=example,DC=com",
			SearchUserPassword = "fake-password",
			UserSearchBase = "DC=example,DC=com",
			UserSearchFilter = "(mail=x)",
			EnableSaslBinding = true,
			RelayId = 2,
			AllowedGroups = [new AllowedGroup { Name = "TenableAdmins", DefaultRoleIds = [1], DefaultProfileId = 1 }]
		};
		var call = await CaptureIeAsync((c, ct) => c.LdapConfiguration.UpdateAsync(request, ct), LdapJson);
		call.ShouldBe(
			HttpMethod.Patch,
			"/api/ldap-configuration",
			body: """{"allowedGroups":[{"name":"TenableAdmins","defaultRoleIds":[1],"defaultProfileId":1}],"enabled":true,"url":"ldaps://dc01.example.com:636","searchUserDN":"CN=svc,DC=example,DC=com","searchUserPassword":"fake-password","userSearchBase":"DC=example,DC=com","userSearchFilter":"(mail=x)","enableSaslBinding":true,"relayId":2}""");

		await ShouldRefuseIeAsync((c, ct) => c.LdapConfiguration.UpdateAsync(request, ct), "PATCH", "api/ldap-configuration");
	}

	[Fact]
	public Task Get_Forbidden_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.LdapConfiguration.GetAsync(ct), HttpStatusCode.Forbidden, "Missing permission read:ldap-configuration");
}
