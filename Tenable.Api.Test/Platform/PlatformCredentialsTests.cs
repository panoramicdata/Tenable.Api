using System.Net;
using System.Text.Json;
using Tenable.Api.Models;
using Tenable.Api.Platform.Models.Credentials;
using Tenable.Api.Platform.Models.Paging;

namespace Tenable.Api.Test.Platform;

public partial class PlatformCredentialsTests
{
	private const string CredentialUuid = "a3820211-a59c-4fdd-b6f9-65583f61bf61";

	private const string PageJson = """
		{"credentials": [{"uuid": "a3820211-a59c-4fdd-b6f9-65583f61bf61", "name": "Windows devices", "description": "Headquarters Windows devices.",
		"category": {"id": "Host", "name": "Host"}, "type": {"id": "Windows", "name": "Windows"}, "created_date": 1772220780,
		"created_by": {"id": 15, "display_name": "user@example.com"}, "last_used_by": {"id": null, "display_name": null}, "permissions": 64,
		"permission": 32, "user_permissions": 32}],
		"pagination": {"total": 1, "limit": 50, "offset": 0, "sort": [{"name": "created_date", "order": "desc"}]}}
		""";

	private const string DetailsJson = """
		{"name": "Windows devices", "description": "Headquarters Windows devices.", "category": {"id": "Host", "name": "Host"},
		"type": {"id": "Windows", "name": "Windows"}, "ad_hoc": false, "user_permissions": 64,
		"settings": {"domain": "", "username": "user@example.com", "auth_method": "Password", "password": "********"},
		"permissions": [{"grantee_uuid": "59042c90-5379-43a2-8cf4-87d97f7cb68f", "type": "user", "permissions": 64, "name": "user1@example.com"}]}
		""";

	[Fact]
	public async Task List_SendsOptionsAndReadsCredentials()
	{
		var options = new CredentialListOptions
		{
			Filters = ["name:match:windows"],
			FilterType = "OR",
			ReferrerOwnerUuid = "4a5e55d6-fd20-465d-9a29-0f1f166d0f49",
			Limit = 300,
			Offset = 0,
			Sort = "name:asc"
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Credentials.ListAsync(options, ct), PageJson);
		call.ShouldBe(HttpMethod.Get, "/credentials",
			"?referrer_owner_uuid=4a5e55d6-fd20-465d-9a29-0f1f166d0f49&f=name%3Amatch%3Awindows&ft=OR&limit=300&offset=0&sort=name%3Aasc");

		var page = await ReadWhenReadOnlyAsync<TenableCloudClient, ManagedCredentialPage>((c, ct) => c.Platform.Credentials.ListAsync(null, ct), PageJson);
		page.Pagination.Should().BeEquivalentTo(new ListPagination { Total = 1, Limit = 50, Offset = 0, Sort = [new ListSort { Name = "created_date", Order = "desc" }] });
		page.Credentials.Should().ContainSingle().Which.Should().BeEquivalentTo(new ManagedCredential
		{
			Uuid = CredentialUuid,
			Name = "Windows devices",
			Description = "Headquarters Windows devices.",
			Category = new CredentialLabel { Id = "Host", Name = "Host" },
			Type = new CredentialLabel { Id = "Windows", Name = "Windows" },
			CreatedDate = DateTimeOffset.FromUnixTimeSeconds(1772220780),
			CreatedBy = new CredentialUserReference { Id = 15, DisplayName = "user@example.com" },
			LastUsedBy = new CredentialUserReference(),
			Permissions = 64,
			Permission = 32,
			UserPermissions = 32
		});
	}

	[Fact]
	public async Task Create_PostsCredentialAndReadsUuid()
	{
		var request = new CredentialCreateRequest
		{
			Name = "Windows devices",
			Description = "Headquarters",
			Type = "Windows",
			Settings = JsonSerializer.SerializeToElement(new { username = "user@example.com", auth_method = "Password", password = "secret" }),
			Permissions = [new CredentialGrant { GranteeUuid = "59042c90-5379-43a2-8cf4-87d97f7cb68f", Type = "group", Permissions = 32 }]
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Credentials.CreateAsync(request, ct), """{"uuid": "d37f77aa-3d5c-45fb-863e-998dbe06763e"}""");
		call.ShouldBe(HttpMethod.Post, "/credentials",
			body: """{"name":"Windows devices","type":"Windows","settings":{"username":"user@example.com","auth_method":"Password","password":"secret"},"description":"Headquarters","permissions":[{"grantee_uuid":"59042c90-5379-43a2-8cf4-87d97f7cb68f","type":"group","permissions":32}]}""");

		var result = await TestClient.ReadAsync<TenableCloudClient, CredentialChangeResult>((c, ct) => c.Platform.Credentials.CreateAsync(request, ct), """{"uuid": "d37f77aa-3d5c-45fb-863e-998dbe06763e"}""");
		result.Should().BeEquivalentTo(new CredentialChangeResult { Uuid = "d37f77aa-3d5c-45fb-863e-998dbe06763e" });
	}

	[Fact]
	public async Task Get_GetsAndReadsDetails()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Credentials.GetAsync(CredentialUuid, ct), DetailsJson);
		call.ShouldBe(HttpMethod.Get, $"/credentials/{CredentialUuid}");

		var details = await TestClient.ReadAsync<TenableCloudClient, ManagedCredentialDetails>((c, ct) => c.Platform.Credentials.GetAsync(CredentialUuid, ct), DetailsJson);
		details.Should().BeEquivalentTo(new ManagedCredentialDetails
		{
			Name = "Windows devices",
			Description = "Headquarters Windows devices.",
			Category = new CredentialLabel { Id = "Host", Name = "Host" },
			Type = new CredentialLabel { Id = "Windows", Name = "Windows" },
			AdHoc = false,
			UserPermissions = 64,
			Permissions = [new CredentialGrant { GranteeUuid = "59042c90-5379-43a2-8cf4-87d97f7cb68f", Type = "user", Permissions = 64, Name = "user1@example.com" }]
		}, o => o.Excluding(d => d.Settings));
		details.Settings!.Value.GetProperty("username").GetString().Should().Be("user@example.com");
		details.Settings.Value.GetProperty("password").GetString().Should().Be("********");
	}

	[Fact]
	public async Task Update_PutsOnlyTheValuesGiven()
	{
		var request = new CredentialUpdateRequest { Name = "Renamed", AdHoc = false, Settings = JsonSerializer.SerializeToElement(new { password = "new" }) };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Credentials.UpdateAsync(CredentialUuid, request, ct), """{"updated": true}""");
		call.ShouldBe(HttpMethod.Put, $"/credentials/{CredentialUuid}", body: """{"name":"Renamed","ad_hoc":false,"settings":{"password":"new"}}""");

		var result = await TestClient.ReadAsync<TenableCloudClient, CredentialChangeResult>(
			(c, ct) => c.Platform.Credentials.UpdateAsync(CredentialUuid, new CredentialUpdateRequest { Description = "d" }, ct), """{"updated": true}""");
		result.Updated.Should().BeTrue();
	}

	[Fact]
	public async Task Delete_DeletesAndReadsResult()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Credentials.DeleteAsync(CredentialUuid, ct), """{"deleted": true}""");
		call.ShouldBe(HttpMethod.Delete, $"/credentials/{CredentialUuid}");

		var result = await TestClient.ReadAsync<TenableCloudClient, CredentialChangeResult>((c, ct) => c.Platform.Credentials.DeleteAsync(CredentialUuid, ct), """{"deleted": true}""");
		result.Deleted.Should().BeTrue();
	}

	[Theory]
	[InlineData(CredentialFileType.X509, "x.509")]
	[InlineData(CredentialFileType.Ssh, "ssh")]
	public async Task UploadFile_PostsFiledataWithFileType(CredentialFileType fileType, string wire)
	{
		var request = new CredentialFileUploadRequest { Filedata = new TenableFile("key.pem", "-----BEGIN KEY-----"u8.ToArray(), "application/x-pem-file") };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Credentials.UploadFileAsync(fileType, request, ct), """{"fileuploaded": "key_1.pem"}""");
		call.Method.Should().Be(HttpMethod.Post);
		call.Uri.AbsolutePath.Should().Be("/credentials/files");
		call.Uri.Query.Should().Be($"?fileType={wire}");
		var part = call.Parts.Should().ContainSingle().Subject;
		part.Name.Should().Be("Filedata");
		part.FileName.Should().Be("key.pem");
		part.ContentType.Should().Be("application/x-pem-file");
		part.Text.Should().Be("-----BEGIN KEY-----");

		var upload = await TestClient.ReadAsync<TenableCloudClient, CredentialFileUpload>((c, ct) => c.Platform.Credentials.UploadFileAsync(fileType, request, ct), """{"fileuploaded": "key_1.pem"}""");
		upload.FileUploaded.Should().Be("key_1.pem");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		var create = new CredentialCreateRequest { Name = "n", Type = "Windows", Settings = JsonSerializer.SerializeToElement(new { }) };
		var upload = new CredentialFileUploadRequest { Filedata = new TenableFile("k", new byte[] { 1 }) };
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Credentials.CreateAsync(create, ct), "POST", "credentials");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Credentials.UpdateAsync("u", new CredentialUpdateRequest(), ct), "PUT", "credentials/u");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Credentials.DeleteAsync("u", ct), "DELETE", "credentials/u");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.Credentials.UploadFileAsync(CredentialFileType.Pem, upload, ct), "POST", "credentials/files");
	}

	[Fact]
	public Task NotFound_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.Credentials.GetAsync(CredentialUuid, ct),
			HttpStatusCode.NotFound,
			"""{"error": "Credential not found"}""",
			"Credential not found");
}
