using System.Net;
using Tenable.Api.Asm.Models;
using Tenable.Api.Models;

namespace Tenable.Api.Test.Asm;

public class AsmGcpKeysTests
{
	private static GcpKeylessKeyCreateRequest Request() => new()
	{
		Name = "Prod",
		File = new TenableFile("wif.json", """{"type":"external_account"}"""u8.ToArray(), "application/json")
	};

	[Fact]
	public async Task CreateKeyless_PostsMultipart()
	{
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.GcpKeys.CreateKeylessAsync(Request(), ct), """{"id": 9}""");
		call.Method.Should().Be(HttpMethod.Post);
		call.Uri.AbsolutePath.Should().Be("/api/1.0/business/gcp-keys/keyless");
		call.ContentType.Should().Be("multipart/form-data");
		call.Parts.Should().HaveCount(2);
		call.Parts[0].Should().BeEquivalentTo(new { Name = "file", FileName = "wif.json", ContentType = "application/json" }, o => o.ExcludingMissingMembers());
		call.Parts[0].Text.Should().Be("""{"type":"external_account"}""");
		call.Parts[1].Name.Should().Be("name");
		call.Parts[1].Text.Should().Be("Prod");

		var created = await TestClient.ReadAsync<TenableAsmClient, CloudKeyCreated>((c, ct) => c.GcpKeys.CreateKeylessAsync(Request(), ct), """{"id": 9}""");
		created.Id.Should().Be(9);
	}

	[Fact]
	public Task CreateKeyless_IsRefusedWhenReadOnly()
		=> ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => c.GcpKeys.CreateKeylessAsync(Request(), ct), "POST", "business/gcp-keys/keyless");

	[Fact]
	public Task Unauthorized_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableAsmClient>(
			(c, ct) => c.GcpKeys.CreateKeylessAsync(Request(), ct),
			HttpStatusCode.Unauthorized,
			"""{"code": "UNAUTHORIZED", "message": "Not allowed"}""",
			"Not allowed");
}
