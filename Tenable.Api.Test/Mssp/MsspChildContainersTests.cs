using System.Net;
using Tenable.Api.Mssp.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Mssp;

public class MsspChildContainersTests
{
	private static readonly Guid Id = Guid.Parse("a1b2c3d4-0000-4000-8000-000000000001");

	[Fact]
	public async Task List_ReadsContainersOfUser()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.ChildContainers.ListAsync(Id, ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/mssp/accounts/childContainers/a1b2c3d4-0000-4000-8000-000000000001");

		var containers = await TestClient.ReadAsync<TenableCloudClient, IReadOnlyList<ChildContainer>>(
			(c, ct) => c.Mssp.ChildContainers.ListAsync(Id, ct),
			"""[{"parent_uuid": "a1b2c3d4-0000-4000-8000-000000000001", "account_uuids": ["b1"], "child_container_uuid": "e5f6g7h8"}]""");
		containers.Should().ContainSingle().Which.Should().BeEquivalentTo(new ChildContainer { ParentUuid = Id, AccountUuids = ["b1"], ChildContainerUuid = "e5f6g7h8" });
	}

	[Fact]
	public async Task GetHistory_ReadsChanges()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.ChildContainers.GetHistoryAsync(Id, ct), """{"history": []}""");
		call.ShouldBe(HttpMethod.Get, "/mssp/accounts/childContainers/a1b2c3d4-0000-4000-8000-000000000001/history");

		const string json = """
			{"history": [{"uuid": "c3f75679-3e5f-4e14-a5c9-5f3d45e2c831", "child_container_uuid": "b1c2d3e4-0000-4000-8000-000000000001",
			"user_name": "Jane Doe", "old_value": "Old value", "new_value": "New value", "updated_value": "Updated value", "created": "2026-01-16T12:00:00Z"}]}
			""";
		var history = await TestClient.ReadAsync<TenableCloudClient, ChildContainerHistory>((c, ct) => c.Mssp.ChildContainers.GetHistoryAsync(Id, ct), json);
		history.History.Should().ContainSingle().Which.Should().BeEquivalentTo(new ChildContainerChange
		{
			Uuid = Guid.Parse("c3f75679-3e5f-4e14-a5c9-5f3d45e2c831"),
			ChildContainerUuid = Guid.Parse("b1c2d3e4-0000-4000-8000-000000000001"),
			UserName = "Jane Doe",
			OldValue = "Old value",
			NewValue = "New value",
			UpdatedValue = "Updated value",
			Created = new DateTimeOffset(2026, 1, 16, 12, 0, 0, TimeSpan.Zero)
		});
	}

	[Fact]
	public async Task CreateKeys_PostsContainerAndReadsKeys()
	{
		var request = new ChildKeysRequest { ChildContainerUuid = "ab5e06fd-0534-416e-95f2-f05be2c60897", ValidityDurationSeconds = 60 };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.ChildContainers.CreateKeysAsync(request, ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/mssp/accounts/mssp-child-keys", body: """{"child_container_uuid":"ab5e06fd-0534-416e-95f2-f05be2c60897","keys_validity_duration_seconds":60}""");

		const string json = """
			{"parent_container_uuid": "2e9436cf-e482-4548-adbc-6bc37a97a847", "child_container_uuid": "ab5e06fd-0534-416e-95f2-f05be2c60897",
			"child_container_site": "us-2b", "keys_user_uuid": "180d3c62-0b93-45d0-995a-e20ff1d79386", "access_key": "fake-child-access",
			"secret_key": "fake-child-secret", "keys_expiration_epoch_seconds": 1775322075, "remote": true,
			"_validity_info": "1775322075 60s PT1M 2026-04-04T17:01:15Z"}
			""";
		var keys = await TestClient.ReadAsync<TenableCloudClient, ChildKeys>((c, ct) => c.Mssp.ChildContainers.CreateKeysAsync(request, ct), json);
		keys.Should().BeEquivalentTo(new ChildKeys
		{
			ParentContainerUuid = Guid.Parse("2e9436cf-e482-4548-adbc-6bc37a97a847"),
			ChildContainerUuid = Guid.Parse("ab5e06fd-0534-416e-95f2-f05be2c60897"),
			ChildContainerSite = "us-2b",
			KeysUserUuid = Guid.Parse("180d3c62-0b93-45d0-995a-e20ff1d79386"),
			AccessKey = "fake-child-access",
			SecretKey = "fake-child-secret",
			ExpiresAt = DateTimeOffset.FromUnixTimeSeconds(1775322075),
			Remote = true,
			ValidityInfo = "1775322075 60s PT1M 2026-04-04T17:01:15Z"
		});
	}

	[Fact]
	public Task CreateKeys_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.ChildContainers.CreateKeysAsync(new ChildKeysRequest { ChildContainerUuid = "x" }, ct),
			"POST",
			"mssp/accounts/mssp-child-keys");

	[Fact]
	public Task Forbidden_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.ChildContainers.GetHistoryAsync(Id, ct),
			HttpStatusCode.Forbidden,
			"""{"error": "Forbidden"}""",
			"Forbidden");
}
