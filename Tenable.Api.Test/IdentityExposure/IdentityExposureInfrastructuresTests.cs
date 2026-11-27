using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureInfrastructuresTests
{
	private const string InfrastructureJson = """{"id": 1, "name": "example.com", "login": "svc-tenable@example.com", "directories": [1, 3]}""";

	[Fact]
	public async Task List_SendsGetAndReadsInfrastructures()
	{
		var call = await CaptureIeAsync((c, ct) => c.Infrastructures.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/infrastructures");

		var infrastructures = await ReadMappedAsync((c, ct) => c.Infrastructures.ListAsync(ct), $"[{InfrastructureJson}]");
		infrastructures.Should().ContainSingle().Which.Should().BeEquivalentTo(new Infrastructure { Id = 1, Name = "example.com", Login = "svc-tenable@example.com", Directories = [1, 3] });
	}

	[Fact]
	public async Task Create_PostsArrayWithCredentials()
	{
		var request = new InfrastructureCreateRequest { Name = "example.com", Login = "svc-tenable@example.com", Password = "fake-password" };
		var call = await CaptureIeAsync((c, ct) => c.Infrastructures.CreateAsync([request], ct), $"[{InfrastructureJson}]");
		call.ShouldBe(HttpMethod.Post, "/api/infrastructures", body: """[{"name":"example.com","login":"svc-tenable@example.com","password":"fake-password"}]""");
	}

	[Fact]
	public async Task Get_SendsIdAndReadsInfrastructure()
	{
		var call = await CaptureIeAsync((c, ct) => c.Infrastructures.GetAsync(1, ct), InfrastructureJson);
		call.ShouldBe(HttpMethod.Get, "/api/infrastructures/1");

		var infrastructure = await ReadMappedAsync((c, ct) => c.Infrastructures.GetAsync(1, ct), InfrastructureJson);
		infrastructure.Directories.Should().Equal(1, 3);
	}

	[Fact]
	public async Task Update_PatchesOnlyTheGivenFields()
	{
		var request = new InfrastructureUpdateRequest { Name = "corp.example.com", Login = "svc@example.com", Password = "fake-password" };
		var call = await CaptureIeAsync((c, ct) => c.Infrastructures.UpdateAsync(1, request, ct), """{"id": 1, "name": "corp.example.com", "login": "svc@example.com"}""");
		call.ShouldBe(HttpMethod.Patch, "/api/infrastructures/1", body: """{"name":"corp.example.com","login":"svc@example.com","password":"fake-password"}""");
	}

	[Fact]
	public async Task Delete_SendsDelete()
	{
		var call = await CaptureIeAsync((c, ct) => c.Infrastructures.DeleteAsync(1, ct), "");
		call.ShouldBe(HttpMethod.Delete, "/api/infrastructures/1");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldRefuseIeAsync((c, ct) => c.Infrastructures.CreateAsync([], ct), "POST", "api/infrastructures");
		await ShouldRefuseIeAsync((c, ct) => c.Infrastructures.UpdateAsync(1, new InfrastructureUpdateRequest(), ct), "PATCH", "api/infrastructures/1");
		await ShouldRefuseIeAsync((c, ct) => c.Infrastructures.DeleteAsync(1, ct), "DELETE", "api/infrastructures/1");
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Infrastructures.GetAsync(99, ct), HttpStatusCode.NotFound, "Infrastructure not found");
}
