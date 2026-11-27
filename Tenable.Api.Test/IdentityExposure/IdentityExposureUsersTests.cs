using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureUsersTests
{
	private const string UserJson = """
		{"id": 16, "surname": "Lee", "name": "Jordan", "email": "jordan.lee@example.com", "lockedOut": false, "department": "Security",
		"biography": "SOC analyst", "active": true, "roles": [1, 2], "identifier": "jordan.lee", "provider": "tenable", "eulaVersion": 3,
		"latestReadReleaseNotesVersion": "3.126"}
		""";

	private static readonly UserCreateRequest NewUser = new()
	{
		Surname = "Lee",
		Name = "Jordan",
		Email = "jordan.lee@example.com",
		Password = "fake-password",
		Department = "Security",
		Biography = "SOC analyst",
		Active = true
	};

	[Fact]
	public async Task Login_PostsCredentialsAndReadsToken()
	{
		const string Json = """{"authToken": "fake-session-token", "needPasswordReset": false}""";
		var call = await CaptureIeAsync((c, ct) => c.Users.LoginAsync(new LoginRequest { Email = "jordan.lee@example.com", Password = "fake-password" }, ct), Json);
		call.ShouldBe(HttpMethod.Post, "/api/login", body: """{"password":"fake-password","email":"jordan.lee@example.com"}""");

		var result = await ReadMappedAsync((c, ct) => c.Users.LoginAsync(new LoginRequest { Email = "x@example.com", Password = "x" }, ct), Json);
		result.AuthToken.Should().Be("fake-session-token");
	}

	[Fact]
	public async Task Logout_PostsWithoutBody()
	{
		var call = await CaptureIeAsync((c, ct) => c.Users.LogoutAsync(ct), "");
		call.ShouldBe(HttpMethod.Post, "/api/logout");
	}

	[Fact]
	public async Task List_SendsGetAndReadsUsers()
	{
		var call = await CaptureIeAsync((c, ct) => c.Users.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/users");

		var users = await ReadMappedAsync((c, ct) => c.Users.ListAsync(ct), $"[{UserJson}]");
		users.Should().ContainSingle().Which.Roles.Should().Equal(1, 2);
	}

	[Fact]
	public async Task Create_PostsArrayOfUsers()
	{
		var call = await CaptureIeAsync((c, ct) => c.Users.CreateAsync([NewUser], ct), $"[{UserJson}]");
		call.ShouldBe(
			HttpMethod.Post,
			"/api/users",
			body: """[{"surname":"Lee","name":"Jordan","email":"jordan.lee@example.com","password":"fake-password","department":"Security","biography":"SOC analyst","active":true}]""");
	}

	[Fact]
	public async Task Get_SendsIdAndReadsUser()
	{
		var call = await CaptureIeAsync((c, ct) => c.Users.GetAsync(16, ct), UserJson);
		call.ShouldBe(HttpMethod.Get, "/api/users/16");

		var user = await ReadMappedAsync((c, ct) => c.Users.GetAsync(16, ct), UserJson);
		user.Email.Should().Be("jordan.lee@example.com");
	}

	[Fact]
	public async Task Update_PatchesOnlyTheGivenFields()
	{
		var request = new UserUpdateRequest { Surname = "Lee", Name = "Jo", Password = "fake-password", Email = "jo@example.com", Department = "IT", Biography = "x", Active = false, LockedOut = false };
		var call = await CaptureIeAsync((c, ct) => c.Users.UpdateAsync(16, request, ct), UserJson);
		call.ShouldBe(
			HttpMethod.Patch,
			"/api/users/16",
			body: """{"surname":"Lee","name":"Jo","password":"fake-password","email":"jo@example.com","department":"IT","biography":"x","active":false,"lockedOut":false}""");
	}

	[Fact]
	public async Task Delete_SendsDelete()
	{
		var call = await CaptureIeAsync((c, ct) => c.Users.DeleteAsync(16, ct), "");
		call.ShouldBe(HttpMethod.Delete, "/api/users/16");
	}

	[Fact]
	public async Task SetRoles_PutsRolesAndReadsThem()
	{
		const string Json = """{"roles": [1, 2]}""";
		var call = await CaptureIeAsync((c, ct) => c.Users.SetRolesAsync(16, new UserRoles { Roles = [1, 2] }, ct), Json);
		call.ShouldBe(HttpMethod.Put, "/api/users/16/roles", body: """{"roles":[1,2]}""");

		var roles = await ReadMappedAsync((c, ct) => c.Users.SetRolesAsync(16, new UserRoles { Roles = [1, 2] }, ct), Json);
		roles.Roles.Should().Equal(1, 2);
	}

	[Fact]
	public async Task ChangePassword_PatchesPasswords()
	{
		var call = await CaptureIeAsync((c, ct) => c.Users.ChangePasswordAsync(new PasswordChangeRequest { OldPassword = "fake-old", NewPassword = "fake-new" }, ct), "");
		call.ShouldBe(HttpMethod.Patch, "/api/users/password", body: """{"oldPassword":"fake-old","newPassword":"fake-new"}""");
	}

	[Fact]
	public async Task WhoAmI_SendsGetAndReadsCurrentUser()
	{
		var json = $$$"""
			{"id": 16, "surname": "Lee", "name": "Jordan", "email": "jordan.lee@example.com", "provider": "tenable", "lockedOut": false,
			"department": "Security", "roles": [{{{IdentityExposureRolesTests.RoleJson}}}], "biography": "SOC analyst", "active": true,
			"identifier": "jordan.lee", "eulaVersion": 3, "internal": false, "tenableCloudUserName": "jordan.lee@example.com",
			"latestReadReleaseNotesVersion": "3.126"}
			""";
		var call = await CaptureIeAsync((c, ct) => c.Users.WhoAmIAsync(ct), json);
		call.ShouldBe(HttpMethod.Get, "/api/users/whoami");

		var me = await ReadMappedAsync((c, ct) => c.Users.WhoAmIAsync(ct), json);
		me.Roles.Should().ContainSingle().Which.Permissions.Should().ContainSingle();
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldRefuseIeAsync((c, ct) => c.Users.LoginAsync(new LoginRequest { Email = "x@example.com", Password = "x" }, ct), "POST", "api/login");
		await ShouldRefuseIeAsync((c, ct) => c.Users.LogoutAsync(ct), "POST", "api/logout");
		await ShouldRefuseIeAsync((c, ct) => c.Users.CreateAsync([NewUser], ct), "POST", "api/users");
		await ShouldRefuseIeAsync((c, ct) => c.Users.UpdateAsync(16, new UserUpdateRequest(), ct), "PATCH", "api/users/16");
		await ShouldRefuseIeAsync((c, ct) => c.Users.DeleteAsync(16, ct), "DELETE", "api/users/16");
		await ShouldRefuseIeAsync((c, ct) => c.Users.SetRolesAsync(16, new UserRoles(), ct), "PUT", "api/users/16/roles");
		await ShouldRefuseIeAsync((c, ct) => c.Users.ChangePasswordAsync(new PasswordChangeRequest { OldPassword = "a", NewPassword = "b" }, ct), "PATCH", "api/users/password");
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Users.GetAsync(99, ct), HttpStatusCode.NotFound, "User not found");
}
