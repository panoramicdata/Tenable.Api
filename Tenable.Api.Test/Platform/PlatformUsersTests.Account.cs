using Tenable.Api.Platform.Models.AccessControl;
using static Tenable.Api.Test.Support.PlatformAccessControlTestKit;

namespace Tenable.Api.Test.Platform;

public partial class PlatformUsersTests
{
	private const string UserPath = "/users/" + UserUuid;

	[Fact]
	public async Task GetAuthorizations_GetsAndReadsMethods()
	{
		const string json = """{"account_uuid": "6c8ffd08-53dc-493e-9823-9f99d4adeab4", "user_uuid": "4a5e55d6-fd20-465d-9a29-0f1f166d0f49", "api_permitted": true, "password_permitted": false, "saml_permitted": true}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.GetAuthorizationsAsync(UserUuid, ct), json);
		call.ShouldBe(HttpMethod.Get, $"{UserPath}/authorizations");

		var authorizations = await TestClient.ReadAsync<TenableCloudClient, UserAuthorizations>((c, ct) => c.Platform.Users.GetAuthorizationsAsync(UserUuid, ct), json);
		authorizations.Should().BeEquivalentTo(new UserAuthorizations
		{
			AccountUuid = "6c8ffd08-53dc-493e-9823-9f99d4adeab4",
			UserUuid = "4a5e55d6-fd20-465d-9a29-0f1f166d0f49",
			ApiPermitted = true,
			PasswordPermitted = false,
			SamlPermitted = true
		});
	}

	[Fact]
	public async Task UpdateAuthorizations_PutsMethods()
	{
		var request = new UserAuthorizationsRequest { ApiPermitted = true, PasswordPermitted = false, SamlPermitted = true, MfaEnrollmentRequired = true };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.UpdateAuthorizationsAsync(UserUuid, request, ct), "");
		call.ShouldBe(HttpMethod.Put, $"{UserPath}/authorizations",
			body: """{"api_permitted":true,"password_permitted":false,"saml_permitted":true,"mfa_enrollment_required":true}""");
	}

	[Fact]
	public async Task SetEnabled_PutsFlagAndReadsUser()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.SetEnabledAsync(UserUuid, new UserEnabledRequest { Enabled = false }, ct), """{"object": "user"}""");
		call.ShouldBe(HttpMethod.Put, $"{UserPath}/enabled", body: """{"enabled":false}""");

		var user = await TestClient.ReadAsync<TenableCloudClient, User>((c, ct) => c.Platform.Users.SetEnabledAsync(UserUuid, new UserEnabledRequest { Enabled = true }, ct), """{"object": "user"}""");
		user.ObjectType.Should().Be("user");
	}

	[Fact]
	public async Task GenerateKeys_PutsAndReadsKeys()
	{
		const string json = """{"accessKey": "fake-access-key", "secretKey": "fake-secret-key"}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.GenerateKeysAsync(UserUuid, ct), json);
		call.ShouldBe(HttpMethod.Put, $"{UserPath}/keys");

		var keys = await TestClient.ReadAsync<TenableCloudClient, UserApiKeys>((c, ct) => c.Platform.Users.GenerateKeysAsync(UserUuid, ct), json);
		keys.Should().BeEquivalentTo(new UserApiKeys { AccessKey = "fake-access-key", SecretKey = "fake-secret-key" });
	}

	[Fact]
	public async Task UpdateTwoFactor_PutsSettings()
	{
		var request = new TwoFactorSettingsRequest { EmailEnabled = true, SmsEnabled = true, SmsPhone = "15555550100" };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.UpdateTwoFactorAsync(UserUuid, request, ct), "{}");
		call.ShouldBe(HttpMethod.Put, $"{UserPath}/two-factor", body: """{"email_enabled":true,"sms_enabled":true,"sms_phone":"15555550100"}""");
	}

	[Fact]
	public async Task SendVerification_PostsPhone()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Users.SendVerificationAsync(UserUuid, new TwoFactorPhoneRequest { SmsPhone = "15555550100" }, ct), "{}");
		call.ShouldBe(HttpMethod.Post, $"{UserPath}/two-factor/send-verification", body: """{"sms_phone":"15555550100"}""");
	}

	[Fact]
	public async Task VerifyCode_PostsCode()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Users.VerifyCodeAsync(UserUuid, new TwoFactorCodeRequest { VerificationCode = "123456" }, ct), "{}");
		call.ShouldBe(HttpMethod.Post, $"{UserPath}/two-factor/verify-code", body: """{"verification_code":"123456"}""");
	}

	[Fact]
	public async Task ChangePassword_PutsPassword()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Users.ChangePasswordAsync(UserUuid, new UserPasswordRequest { Password = "Correct-Horse-9", Temporary = true }, ct), "{}");
		call.ShouldBe(HttpMethod.Put, $"{UserPath}/chpasswd", body: """{"password":"Correct-Horse-9","temporary":true}""");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Users.UpdateRolesAsync("u", new UserRoleRequest { RoleUuids = ["r"] }, ct), "PUT", "access-control/v1/users/u/roles");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Users.CreateAsync(new UserCreateRequest { Username = "u", Password = "p" }, ct), "POST", "users");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Users.UpdateAsync("u", new UserUpdateRequest(), ct), "PUT", "users/u");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Users.DeleteAsync("u", null, ct), "DELETE", "users/u");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Users.UpdateAuthorizationsAsync("u", new UserAuthorizationsRequest { ApiPermitted = false, PasswordPermitted = false, SamlPermitted = false }, ct),
			"PUT", "users/u/authorizations");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Users.SetEnabledAsync("u", new UserEnabledRequest { Enabled = false }, ct), "PUT", "users/u/enabled");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Users.GenerateKeysAsync("u", ct), "PUT", "users/u/keys");
	}

	[Fact]
	public async Task TwoFactorAndPasswordWrites_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Users.UpdateTwoFactorAsync("u", new TwoFactorSettingsRequest { EmailEnabled = false, SmsEnabled = false, SmsPhone = "1" }, ct),
			"PUT", "users/u/two-factor");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Users.SendVerificationAsync("u", new TwoFactorPhoneRequest { SmsPhone = "1" }, ct), "POST", "users/u/two-factor/send-verification");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Users.VerifyCodeAsync("u", new TwoFactorCodeRequest { VerificationCode = "1" }, ct), "POST", "users/u/two-factor/verify-code");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Users.ChangePasswordAsync("u", new UserPasswordRequest { Password = "p" }, ct), "PUT", "users/u/chpasswd");
	}
}
