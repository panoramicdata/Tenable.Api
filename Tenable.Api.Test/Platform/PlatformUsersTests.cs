using System.Net;
using Tenable.Api.Platform.Models.AccessControl;
using static Tenable.Api.Test.Support.PlatformAccessControlTestKit;

namespace Tenable.Api.Test.Platform;

public partial class PlatformUsersTests
{
	private const string RolesJson = """{"container_uuid": "9b42306b-3ebb-451d-a250-0a1985509880", "user_uuid": "0d67d2fa-558c-4f89-b506-41b4b73101e1", "role_uuids": ["7a26f80f-732c-4a2e-b962-d1d9b9511030"]}""";

	[Fact]
	public async Task GetRoles_GetsAndReadsRole()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.GetRolesAsync(UserUuid, ct), RolesJson);
		call.ShouldBe(HttpMethod.Get, $"/access-control/v1/users/{UserUuid}/roles");

		var roles = await TestClient.ReadAsync<TenableCloudClient, UserRoleAssignment>((c, ct) => c.Platform.Users.GetRolesAsync(UserUuid, ct), RolesJson);
		roles.Should().BeEquivalentTo(new UserRoleAssignment
		{
			ContainerUuid = "9b42306b-3ebb-451d-a250-0a1985509880",
			UserUuid = UserUuid,
			RoleUuids = ["7a26f80f-732c-4a2e-b962-d1d9b9511030"]
		});
	}

	[Fact]
	public async Task UpdateRoles_PutsRole()
	{
		var request = new UserRoleRequest { RoleUuids = ["7a26f80f-732c-4a2e-b962-d1d9b9511030"] };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.UpdateRolesAsync(UserUuid, request, ct), RolesJson);
		call.ShouldBe(HttpMethod.Put, $"/access-control/v1/users/{UserUuid}/roles", body: """{"role_uuids":["7a26f80f-732c-4a2e-b962-d1d9b9511030"]}""");

		var roles = await TestClient.ReadAsync<TenableCloudClient, UserRoleAssignment>((c, ct) => c.Platform.Users.UpdateRolesAsync(UserUuid, request, ct), RolesJson);
		roles.RoleUuids.Should().Equal("7a26f80f-732c-4a2e-b962-d1d9b9511030");
	}

	[Fact]
	public async Task List_SendsWithRolesAndReadsUsers()
	{
		var json = $$"""{"users": [{{UserJson}}, {"uuid": "1eddf745-7f6b-440a-90c6-df88efe2cf77", "id": 2, "username": "user2@example.com", "email": "user2@example.com"}]}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.ListAsync(true, ct), json);
		call.ShouldBe(HttpMethod.Get, "/users", "?withRoles=true");

		var list = await ReadWhenReadOnlyAsync<TenableCloudClient, UserList>((c, ct) => c.Platform.Users.ListAsync(null, ct), json);
		list.Users.Should().HaveCount(2);
		list.Users[0].Should().BeEquivalentTo(ExpectedUser());
		list.Users[1].Should().BeEquivalentTo(new User { Uuid = "1eddf745-7f6b-440a-90c6-df88efe2cf77", Id = 2, Username = "user2@example.com", Email = "user2@example.com" });
	}

	[Fact]
	public async Task List_WithoutRoles_SendsNoQuery()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.ListAsync(null, ct), """{"users": []}""");
		call.ShouldBe(HttpMethod.Get, "/users");
	}

	[Fact]
	public async Task Create_PostsUser()
	{
		var request = new UserCreateRequest { Username = "user4@example.com", Password = "Correct-Horse-9", Permissions = 32, Name = "User Four", Email = "four@example.com" };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.CreateAsync(request, ct), UserJson);
		call.ShouldBe(HttpMethod.Post, "/users",
			body: """{"username":"user4@example.com","password":"Correct-Horse-9","permissions":32,"name":"User Four","email":"four@example.com"}""");

		var minimal = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Users.CreateAsync(new UserCreateRequest { Username = "u@example.com", Password = "p" }, ct), UserJson);
		minimal.Body.Should().Be("""{"username":"u@example.com","password":"p"}""");

		var user = await TestClient.ReadAsync<TenableCloudClient, User>((c, ct) => c.Platform.Users.CreateAsync(request, ct), UserJson);
		user.Should().BeEquivalentTo(ExpectedUser());
	}

	[Fact]
	public async Task Get_GetsUser()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.GetAsync("2247978", ct), UserJson);
		call.ShouldBe(HttpMethod.Get, "/users/2247978");

		var user = await TestClient.ReadAsync<TenableCloudClient, User>((c, ct) => c.Platform.Users.GetAsync(UserUuid, ct), UserJson);
		user.Should().BeEquivalentTo(ExpectedUser());
	}

	[Fact]
	public async Task Update_PutsOnlyTheValuesGiven()
	{
		var request = new UserUpdateRequest { Permissions = 32, Name = "Test User", Email = "test@example.com", Enabled = false };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.UpdateAsync(UserUuid, request, ct), UserJson);
		call.ShouldBe(HttpMethod.Put, $"/users/{UserUuid}", body: """{"permissions":32,"name":"Test User","email":"test@example.com","enabled":false}""");

		var renamed = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.UpdateAsync(UserUuid, new UserUpdateRequest { Name = "N" }, ct), UserJson);
		renamed.Body.Should().Be("""{"name":"N"}""");
	}

	[Fact]
	public async Task Delete_SendsSuccessorWhenGiven()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.DeleteAsync(UserUuid, "1eddf745-7f6b-440a-90c6-df88efe2cf77", ct), "{}");
		call.ShouldBe(HttpMethod.Delete, $"/users/{UserUuid}", "?successor_user_uuid=1eddf745-7f6b-440a-90c6-df88efe2cf77");

		var plain = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Users.DeleteAsync(UserUuid, null, ct), "{}");
		plain.ShouldBe(HttpMethod.Delete, $"/users/{UserUuid}");
	}

	[Fact]
	public Task Conflict_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Users.DeleteAsync(UserUuid, "1eddf745-7f6b-440a-90c6-df88efe2cf77", ct),
			HttpStatusCode.Conflict,
			"""{"error": "Successor cannot own these objects"}""",
			"Successor cannot own these objects");
}
