using System.Net;
using Tenable.Api.Models;
using Tenable.Api.Mssp.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Mssp;

public class MsspLogosTests
{
	private static readonly Guid LogoId = Guid.Parse("61a36add-d29b-4a52-bbce-c8215952ede5");

	private const string LogoPath = "/mssp/logos/61a36add-d29b-4a52-bbce-c8215952ede5";

	private const string LogoJson = """{"uuid": "61a36add-d29b-4a52-bbce-c8215952ede5", "container_uuid": "78093a9e-0992-4952-a984-328c44355804", "name": "Example", "filename": "example-logo.png"}""";

	private static readonly Logo ExpectedLogo = new()
	{
		Uuid = "61a36add-d29b-4a52-bbce-c8215952ede5",
		ContainerUuid = "78093a9e-0992-4952-a984-328c44355804",
		Name = "Example",
		FileName = "example-logo.png"
	};

	private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47];

	[Fact]
	public async Task List_ReadsLogos()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Logos.ListAsync(ct), """{"logos": []}""");
		call.ShouldBe(HttpMethod.Get, "/mssp/logos");

		var list = await TestClient.ReadAsync<TenableCloudClient, LogoList>((c, ct) => c.Mssp.Logos.ListAsync(ct), $$"""{"logos": [{{LogoJson}}]}""");
		list.Logos.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedLogo);
	}

	[Fact]
	public async Task Get_ReadsLogo()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Logos.GetAsync(LogoId, ct), LogoJson);
		call.ShouldBe(HttpMethod.Get, LogoPath);

		var logo = await TestClient.ReadAsync<TenableCloudClient, Logo>((c, ct) => c.Mssp.Logos.GetAsync(LogoId, ct), LogoJson);
		logo.Should().BeEquivalentTo(ExpectedLogo);
	}

	[Fact]
	public async Task Create_PostsMultipartFileAndName()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Logos.CreateAsync(Upload(), ct), """{"uuid": "09fe899c"}""");
		call.Method.Should().Be(HttpMethod.Post);
		call.Uri.AbsolutePath.Should().Be("/mssp/logos");
		ShouldBeLogoParts(call);

		var created = await TestClient.ReadAsync<TenableCloudClient, LogoReference>((c, ct) => c.Mssp.Logos.CreateAsync(Upload(), ct), """{"uuid": "09fe899c-12c9-4d69-a13f-38851d47a482"}""");
		created.Uuid.Should().Be("09fe899c-12c9-4d69-a13f-38851d47a482");
	}

	[Fact]
	public async Task Update_PatchesMultipartFileAndName()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Logos.UpdateAsync(LogoId, Upload(), ct), """{"uuid": "61a36add"}""");
		call.Method.Should().Be(HttpMethod.Patch);
		call.Uri.AbsolutePath.Should().Be(LogoPath);
		ShouldBeLogoParts(call);
	}

	[Fact]
	public async Task Delete_DeletesLogo()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Logos.DeleteAsync(LogoId, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, LogoPath);
	}

	[Fact]
	public async Task Assign_PutsLogoAndAccounts()
	{
		var request = new LogoAssignRequest { LogoUuid = "61a36add-d29b-4a52-bbce-c8215952ede5", AccountUuids = ["c3f75679-3e5f-4e14-a5c9-5f3d45e2c831"] };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Logos.AssignAsync(request, ct), "{}");
		call.ShouldBe(
			HttpMethod.Put,
			"/mssp/accounts/logos",
			body: """{"logo_uuid":"61a36add-d29b-4a52-bbce-c8215952ede5","account_uuids":["c3f75679-3e5f-4e14-a5c9-5f3d45e2c831"]}""");
	}

	[Fact]
	public async Task DownloadPng_ReturnsTheFile()
	{
		var stub = new StubHandler();
		stub.EnqueueFile(Png, "image/png", "logo.png");
		using var client = TestClient.Create<TenableCloudClient>(stub);

		using var content = await client.Mssp.Logos.DownloadPngAsync(LogoId, TestContext.Current.CancellationToken);

		(await content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken)).Should().Equal(Png);
		content.Headers.ContentType!.MediaType.Should().Be("image/png");
		stub.Calls.Should().ContainSingle().Which.ShouldBe(HttpMethod.Get, LogoPath + "/logo.png");
	}

	[Fact]
	public async Task DownloadBase64_ReturnsTheDataUri()
	{
		const string dataUri = "data:image/png;base64,iVBORw0KGgo=";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Logos.DownloadBase64Async(LogoId, ct), dataUri);
		call.ShouldBe(HttpMethod.Get, LogoPath + "/logo.base64");

		var text = await TestClient.ReadAsync<TenableCloudClient, string>((c, ct) => c.Mssp.Logos.DownloadBase64Async(LogoId, ct), dataUri);
		text.Should().Be(dataUri);
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Mssp.Logos.CreateAsync(Upload(), ct), "POST", "mssp/logos");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Mssp.Logos.UpdateAsync(LogoId, Upload(), ct), "PATCH", LogoPath);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Mssp.Logos.DeleteAsync(LogoId, ct), "DELETE", LogoPath);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.Logos.AssignAsync(new LogoAssignRequest { LogoUuid = "x", AccountUuids = [] }, ct), "PUT", "mssp/accounts/logos");
	}

	[Fact]
	public Task UnsupportedMediaType_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.Logos.CreateAsync(Upload(), ct),
			HttpStatusCode.BadRequest,
			"""{"message": "The logo must be a PNG no larger than 246x52 pixels"}""",
			"The logo must be a PNG no larger than 246x52 pixels");

	private static LogoUploadRequest Upload() => new() { Logo = new TenableFile("logo.png", Png, "image/png"), Name = "Example" };

	private static void ShouldBeLogoParts(RecordedCall call)
	{
		call.Parts.Should().HaveCount(2);
		call.Parts[0].Should().BeEquivalentTo(new RecordedPart("logo", "logo.png", "image/png", Png));
		call.Parts[1].Name.Should().Be("name");
		call.Parts[1].Text.Should().Be("Example");
	}
}
