using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureDirectoriesTests
{
	private const string DirectoryJson = """
		{"id": 3, "name": "AMER", "ip": "192.0.2.10", "type": "ADDS", "ldapPort": 389, "globalCatalogPort": 3268, "smbPort": 445,
		"dns": "amer.example.com", "infrastructureId": 1, "infrastructureName": "example.com", "ldapInitialized": 2301802,
		"sysvolInitialized": 2301555, "ldapCrawlingStatus": "success", "sysvolCrawlingStatus": "ongoing", "honeyAccountAdObjectId": 77,
		"honeyAccountDistinguishedName": "CN=honey,DC=example,DC=com", "honeyAccountConfigurationStatus": "configured",
		"sensitiveDataCollectionIsEnabled": true, "sensitiveDataCollectionStatus": "success", "ioaProcedureInstalled": false,
		"ioaProcedureFailureReason": "gpo_not_found", "ioaProcedureFailureDescription": "The GPO was not found.", "relayId": 2,
		"relayUuid": "relay-1", "directoryUuid": "8f0c9a2e-3b4d-4c5e-9f60-718293a4b5c6"}
		""";

	[Fact]
	public async Task List_SendsGetAndReadsDirectories()
	{
		var call = await CaptureIeAsync((c, ct) => c.Directories.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/directories");

		var directories = await ReadMappedAsync((c, ct) => c.Directories.ListAsync(ct), $"[{DirectoryJson}]");
		var directory = directories.Should().ContainSingle().Subject;
		directory.DirectoryUuid.Should().Be(Guid.Parse("8f0c9a2e-3b4d-4c5e-9f60-718293a4b5c6"));
		directory.LdapInitialized.Should().Be(2301802);
	}

	[Fact]
	public async Task Create_PostsArrayOfDirectories()
	{
		var request = new DirectoryCreateRequest
		{
			InfrastructureId = 1,
			Name = "AMER",
			Ip = "192.0.2.10",
			Type = "ADDS",
			LdapPort = 389,
			GlobalCatalogPort = 3268,
			SmbPort = 445,
			Dns = "amer.example.com",
			SensitiveDataCollectionIsEnabled = true,
			RelayId = 2
		};
		var call = await CaptureIeAsync((c, ct) => c.Directories.CreateAsync([request], ct), $"[{DirectoryJson}]");
		call.ShouldBe(
			HttpMethod.Post,
			"/api/directories",
			body: """[{"infrastructureId":1,"name":"AMER","ip":"192.0.2.10","dns":"amer.example.com","relayId":2,"type":"ADDS","ldapPort":389,"globalCatalogPort":3268,"smbPort":445,"sensitiveDataCollectionIsEnabled":true}]""");
	}

	[Fact]
	public async Task Get_SendsIdAndReadsDirectory()
	{
		var call = await CaptureIeAsync((c, ct) => c.Directories.GetAsync(3, ct), DirectoryJson);
		call.ShouldBe(HttpMethod.Get, "/api/directories/3");

		var directory = await ReadMappedAsync((c, ct) => c.Directories.GetAsync(3, ct), DirectoryJson);
		directory.Name.Should().Be("AMER");
	}

	[Fact]
	public async Task ListByInfrastructure_SendsPath()
	{
		var call = await CaptureIeAsync((c, ct) => c.Directories.ListByInfrastructureAsync(1, ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/infrastructures/1/directories");
	}

	[Fact]
	public async Task GetByInfrastructure_SendsPath()
	{
		var call = await CaptureIeAsync((c, ct) => c.Directories.GetByInfrastructureAsync(1, 3, ct), DirectoryJson);
		call.ShouldBe(HttpMethod.Get, "/api/infrastructures/1/directories/3");
	}

	[Fact]
	public async Task Update_PatchesOnlyTheGivenFields()
	{
		var request = new DirectoryUpdateRequest { Name = "AMER-2", Ip = "192.0.2.11", Dns = "amer2.example.com", LdapPort = 636, GlobalCatalogPort = 3269, SmbPort = 445, Type = "ADDS", SensitiveDataCollectionIsEnabled = false, RelayId = 3 };
		var call = await CaptureIeAsync((c, ct) => c.Directories.UpdateAsync(1, 3, request, ct), DirectoryJson);
		call.ShouldBe(
			HttpMethod.Patch,
			"/api/infrastructures/1/directories/3",
			body: """{"name":"AMER-2","ip":"192.0.2.11","dns":"amer2.example.com","relayId":3,"type":"ADDS","ldapPort":636,"globalCatalogPort":3269,"smbPort":445,"sensitiveDataCollectionIsEnabled":false}""");
	}

	[Fact]
	public async Task Delete_SendsDelete()
	{
		var call = await CaptureIeAsync((c, ct) => c.Directories.DeleteAsync(1, 3, ct), "");
		call.ShouldBe(HttpMethod.Delete, "/api/infrastructures/1/directories/3");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldRefuseIeAsync((c, ct) => c.Directories.CreateAsync([], ct), "POST", "api/directories");
		await ShouldRefuseIeAsync((c, ct) => c.Directories.UpdateAsync(1, 3, new DirectoryUpdateRequest(), ct), "PATCH", "api/infrastructures/1/directories/3");
		await ShouldRefuseIeAsync((c, ct) => c.Directories.DeleteAsync(1, 3, ct), "DELETE", "api/infrastructures/1/directories/3");
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Directories.GetAsync(99, ct), HttpStatusCode.NotFound, "Directory not found");
}
