using System.Net;
using Tenable.Api.Mssp.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Mssp;

public class MsspAccountGroupsTests
{
	private static readonly Guid GroupId = Guid.Parse("bc3f43f5-500f-4467-b5d1-717937543f54");

	private const string GroupPath = "/mssp/accountGroup/bc3f43f5-500f-4467-b5d1-717937543f54";

	private const string GroupJson = """
		{"accountGroupUuid": "bc3f43f5-500f-4467-b5d1-717937543f54", "parentContainerUuid": "14c45ae7-9ac6-40f4-a841-252e6e8db4eb",
		"name": "EMEA Accounts", "lastModified": 1773328717, "count": 2,
		"accountUuids": ["3ed176de-6b00-4de7-9f36-f49f43cee892", "c7eb056c-1a94-4fd2-8345-36430dd44d87"]}
		""";

	private static readonly AccountGroup ExpectedGroup = new()
	{
		AccountGroupUuid = GroupId,
		ParentContainerUuid = Guid.Parse("14c45ae7-9ac6-40f4-a841-252e6e8db4eb"),
		Name = "EMEA Accounts",
		LastModified = DateTimeOffset.FromUnixTimeSeconds(1773328717),
		Count = 2,
		AccountUuids = ["3ed176de-6b00-4de7-9f36-f49f43cee892", "c7eb056c-1a94-4fd2-8345-36430dd44d87"]
	};

	[Fact]
	public async Task List_ReadsGroups()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.AccountGroups.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/mssp/accountGroup");

		var groups = await TestClient.ReadAsync<TenableCloudClient, IReadOnlyList<AccountGroup>>((c, ct) => c.Mssp.AccountGroups.ListAsync(ct), $"[{GroupJson}]");
		groups.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedGroup);
	}

	[Fact]
	public async Task Get_ReadsGroup()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.AccountGroups.GetAsync(GroupId, ct), GroupJson);
		call.ShouldBe(HttpMethod.Get, GroupPath);

		var group = await TestClient.ReadAsync<TenableCloudClient, AccountGroup>((c, ct) => c.Mssp.AccountGroups.GetAsync(GroupId, ct), GroupJson);
		group.Should().BeEquivalentTo(ExpectedGroup);
	}

	[Fact]
	public async Task Create_PostsNameAndAccounts()
	{
		var request = new AccountGroupRequest { Name = "APAC Accounts", AccountUuids = ["24518810-a27d-4244-8c68-9d8195b84312"] };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.AccountGroups.CreateAsync(request, ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/mssp/accountGroup", body: """{"name":"APAC Accounts","accountUuids":["24518810-a27d-4244-8c68-9d8195b84312"]}""");

		var created = await TestClient.ReadAsync<TenableCloudClient, AccountGroupCreated>(
			(c, ct) => c.Mssp.AccountGroups.CreateAsync(new AccountGroupRequest { Name = "Empty" }, ct),
			"""{"account_group_uuid": "04435a26-9da9-48f1-a782-63b2d2ca45fa"}""");
		created.AccountGroupUuid.Should().Be(Guid.Parse("04435a26-9da9-48f1-a782-63b2d2ca45fa"));
	}

	[Fact]
	public async Task Update_PutsGroup()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.AccountGroups.UpdateAsync(GroupId, new AccountGroupRequest { Name = "EMEA" }, ct), "{}");
		call.ShouldBe(HttpMethod.Put, GroupPath, body: """{"name":"EMEA"}""");
	}

	[Fact]
	public async Task Delete_DeletesGroup()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.AccountGroups.DeleteAsync(GroupId, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, GroupPath);
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Mssp.AccountGroups.CreateAsync(new AccountGroupRequest { Name = "x" }, ct), "POST", "mssp/accountGroup");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Mssp.AccountGroups.UpdateAsync(GroupId, new AccountGroupRequest { Name = "x" }, ct), "PUT", GroupPath);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Mssp.AccountGroups.DeleteAsync(GroupId, ct), "DELETE", GroupPath);
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.AccountGroups.GetAsync(GroupId, ct),
			HttpStatusCode.NotFound,
			"""{"error": "Account group not found"}""",
			"Account group not found");

	[Fact]
	public void Groups_AreCreatedOnceAndReused()
	{
		using var client = TestClient.Create<TenableCloudClient>(new StubHandler());
		var mssp = client.Mssp;

		mssp.Should().BeSameAs(client.Mssp);
		mssp.AccountGroups.Should().BeSameAs(mssp.AccountGroups);
		mssp.Accounts.Should().BeSameAs(mssp.Accounts);
		mssp.ChildContainers.Should().BeSameAs(mssp.ChildContainers);
		mssp.Domains.Should().BeSameAs(mssp.Domains);
		mssp.Logos.Should().BeSameAs(mssp.Logos);
		mssp.ResourceLinks.Should().BeSameAs(mssp.ResourceLinks);
		mssp.Portal.Should().BeSameAs(mssp.Portal);
	}
}
