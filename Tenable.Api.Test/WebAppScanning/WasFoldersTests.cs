using System.Net;
using Tenable.Api.WebAppScanning.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.WebAppScanning;

public class WasFoldersTests
{
	private static readonly Guid FolderId = Guid.Parse("cccccccc-dddd-4eee-8fff-000000000000");

	private const string FolderPath = "/was/v2/folders/cccccccc-dddd-4eee-8fff-000000000000";

	private const string FolderJson = """{"folder_id": "cccccccc-dddd-4eee-8fff-000000000000", "name": "Production"}""";

	private static readonly WasFolder ExpectedFolder = new() { FolderId = FolderId, Name = "Production" };

	[Fact]
	public async Task List_ReadsFolders()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Folders.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/was/v2/folders");

		var folders = await TestClient.ReadAsync<TenableCloudClient, IReadOnlyList<WasFolder>>((c, ct) => c.WebAppScanning.Folders.ListAsync(ct), $"[{FolderJson}]");
		folders.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedFolder);
	}

	[Fact]
	public async Task Create_PostsName()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Folders.CreateAsync(new WasFolderRequest { Name = "Production" }, ct), FolderJson);
		call.ShouldBe(HttpMethod.Post, "/was/v2/folders", body: """{"name":"Production"}""");

		var folder = await TestClient.ReadAsync<TenableCloudClient, WasFolder>((c, ct) => c.WebAppScanning.Folders.CreateAsync(new WasFolderRequest { Name = "Production" }, ct), FolderJson);
		folder.Should().BeEquivalentTo(ExpectedFolder);
	}

	[Fact]
	public async Task Update_PutsName()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Folders.UpdateAsync(FolderId, new WasFolderRequest { Name = "Prod" }, ct), FolderJson);
		call.ShouldBe(HttpMethod.Put, FolderPath, body: """{"name":"Prod"}""");
	}

	[Fact]
	public async Task Delete_DeletesFolder()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Folders.DeleteAsync(FolderId, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, FolderPath);
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Folders.CreateAsync(new WasFolderRequest { Name = "x" }, ct), "POST", "was/v2/folders");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Folders.UpdateAsync(FolderId, new WasFolderRequest { Name = "x" }, ct), "PUT", FolderPath);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Folders.DeleteAsync(FolderId, ct), "DELETE", FolderPath);
	}

	[Fact]
	public Task FolderNameTaken_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Folders.CreateAsync(new WasFolderRequest { Name = "Production" }, ct),
			HttpStatusCode.Conflict,
			"""{"error": "A folder with this name already exists"}""",
			"A folder with this name already exists");
}
