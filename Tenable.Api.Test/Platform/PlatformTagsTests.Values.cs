using System.Text.Json;
using Tenable.Api.Platform.Models.Paging;
using Tenable.Api.Platform.Models.Queries;
using Tenable.Api.Platform.Models.Tags;

namespace Tenable.Api.Test.Platform;

public partial class PlatformTagsTests
{
	private const string ValueId = "fcdd2e84-a78c-4b0d-b174-d50c2fa11e4c";

	private const string ValueJson = """
		{"uuid": "fcdd2e84-a78c-4b0d-b174-d50c2fa11e4c", "created_at": "2025-12-31T17:11:26Z", "created_by": "user@example.com",
		 "updated_at": "2025-12-31T17:11:27Z", "updated_by": "user2@example.com", "category_uuid": "840f1877-8c63-4922-a613-5c18e8ff172c",
		 "value": "freebsd", "description": "FreeBSD hosts", "type": "dynamic", "category_name": "unix", "category_description": "Unix hosts",
		 "access_control": {"current_user_permissions": ["ALL"], "defined_domain_permissions": ["ALL", "CAN_EDIT"], "all_users_permissions": ["CAN_EDIT"],
		   "current_domain_permissions": [{"id": "51f28c8e-dfee-4704-bcb0-45987cafb808", "name": "user3@example.com", "type": "USER", "permissions": ["ALL"]}], "version": 2},
		 "filters": {"asset": "{\"and\":[]}"}}
		""";

	[Fact]
	public async Task ListValues_SendsOptionsAndReadsValues()
	{
		var response = $$"""{"values": [{{ValueJson}}], "pagination": {"offset": 0, "limit": 5000, "total": 1} }""";
		var options = new TagValueListOptions { Wildcard = "free", WildcardFields = "value", Offset = 5, Sort = "value:desc" };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.ListValuesAsync(options, ct), response);
		call.ShouldBe(HttpMethod.Get, "/tags/values", "?w=free&wf=value&offset=5&sort=value%3Adesc");

		var list = await ReadWhenReadOnlyAsync<TenableCloudClient, TagValueList>((c, ct) => c.Platform.Tags.ListValuesAsync(null, ct), response);
		list.Pagination.Should().BeEquivalentTo(Pagination(1));
		list.Values.Should().ContainSingle().Which.Should().BeEquivalentTo(new TagValue
		{
			Uuid = ValueId,
			CreatedAt = new DateTimeOffset(2025, 12, 31, 17, 11, 26, TimeSpan.Zero),
			CreatedBy = "user@example.com",
			UpdatedAt = new DateTimeOffset(2025, 12, 31, 17, 11, 27, TimeSpan.Zero),
			UpdatedBy = "user2@example.com",
			CategoryUuid = "840f1877-8c63-4922-a613-5c18e8ff172c",
			Value = "freebsd",
			Description = "FreeBSD hosts",
			Type = "dynamic",
			CategoryName = "unix",
			CategoryDescription = "Unix hosts",
			AccessControl = new TagAccessControl
			{
				CurrentUserPermissions = ["ALL"],
				DefinedDomainPermissions = ["ALL", "CAN_EDIT"],
				AllUsersPermissions = ["CAN_EDIT"],
				CurrentDomainPermissions = [new TagPermissionGrant { Id = "51f28c8e-dfee-4704-bcb0-45987cafb808", Name = "user3@example.com", Type = "USER", Permissions = ["ALL"] }],
				Version = 2
			},
			Filters = new TagValueFilterText { Asset = """{"and":[]}""" }
		});
	}

	[Fact]
	public async Task CreateValue_PostsValueAndFilters()
	{
		var request = new TagValueCreateRequest
		{
			CategoryName = "Location",
			CategoryUuid = "e50a526c-966f-4b80-a641-6dd359b8202e",
			CategoryDescription = "cd",
			Value = "San Diego",
			Description = "d",
			AccessControl = new TagAccessControl { AllUsersPermissions = ["CAN_EDIT"] },
			Filters = new TagValueFilters { Asset = new ConditionGroup { And = [new Condition { Property = "ipv4", Operator = "eq", Value = JsonSerializer.SerializeToElement("192.0.2.0/24") }] } }
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.CreateValueAsync(request, ct), ValueJson);
		call.ShouldBe(HttpMethod.Post, "/tags/values", body: """{"category_name":"Location","category_uuid":"e50a526c-966f-4b80-a641-6dd359b8202e","category_description":"cd","value":"San Diego","description":"d","access_control":{"all_users_permissions":["CAN_EDIT"]},"filters":{"asset":{"and":[{"property":"ipv4","operator":"eq","value":"192.0.2.0/24"}]}}}""");

		var value = await TestClient.ReadAsync<TenableCloudClient, TagValue>((c, ct) => c.Platform.Tags.CreateValueAsync(request, ct), ValueJson);
		value.Uuid.Should().Be(ValueId);
	}

	[Fact]
	public async Task GetUpdateAndDeleteValue_AddressValue()
	{
		var get = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.GetValueAsync(Guid.Parse(ValueId), ct), ValueJson);
		get.ShouldBe(HttpMethod.Get, "/tags/values/" + ValueId);

		var request = new TagValueUpdateRequest { Value = "FreeBSD", Description = "d", Version = 2 };
		var update = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.UpdateValueAsync(Guid.Parse(ValueId), request, ct), ValueJson);
		update.ShouldBe(HttpMethod.Put, "/tags/values/" + ValueId, body: """{"value":"FreeBSD","description":"d","version":2}""");

		var delete = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.DeleteValueAsync(Guid.Parse(ValueId), ct), "{}");
		delete.ShouldBe(HttpMethod.Delete, "/tags/values/" + ValueId);
	}

	[Fact]
	public async Task ListExclusions_SendsOptionsAndReadsExclusions()
	{
		const string Response = """
			{"excluded_targets": [{"value_uuid": "abecbae3-dec7-4d85-b41b-9d2d85b32b3b", "container_uuid": "9a42306b-3ebb-451d-a250-0a1985509880",
			  "asset_uuid": "90fbe69d-c54b-4ad5-964f-dea20d99c6cb", "name": "example.com", "ipv4": ["203.0.113.78"], "sources": ["WAS"]}],
			 "pagination": {"offset": 0, "limit": 5000, "total": 1}}
			""";
		var options = new TagExclusionListOptions { TargetType = "assets", Limit = 10, Offset = 20 };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.ListExclusionsAsync(Guid.Parse(ValueId), options, ct), Response);
		call.ShouldBe(HttpMethod.Get, "/tags/values/" + ValueId + "/exclusions", "?target_type=assets&limit=10&offset=20");

		var list = await TestClient.ReadAsync<TenableCloudClient, TagExclusionList>((c, ct) => c.Platform.Tags.ListExclusionsAsync(Guid.Parse(ValueId), null, ct), Response);
		list.Pagination.Should().BeEquivalentTo(Pagination(1));
		list.ExcludedTargets.Should().ContainSingle().Which.Should().BeEquivalentTo(new TagExclusion
		{
			ValueUuid = "abecbae3-dec7-4d85-b41b-9d2d85b32b3b",
			ContainerUuid = "9a42306b-3ebb-451d-a250-0a1985509880",
			AssetUuid = "90fbe69d-c54b-4ad5-964f-dea20d99c6cb",
			Name = "example.com",
			Ipv4 = ["203.0.113.78"],
			Sources = ["WAS"]
		});
	}

	[Fact]
	public async Task DeleteValues_PostsUuids()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Tags.DeleteValuesAsync(new TagValueDeleteRequest { Values = [Guid.Parse(ValueId)] }, ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/tags/values/delete-requests", body: $$"""{"values":["{{ValueId}}"]}""");
	}
}
