using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureAttackTypeConfigurationTests
{
	private const string ConfigurationJson = """{"version": 4, "configuration": [{"attackTypeId": 1, "directoryId": 2, "detectedEvents": true, "autoDisabledForPerfAt": "2026-10-01T12:00:00Z"}], "permissions": {"canEdit": true}}""";

	[Fact]
	public async Task Get_SendsGetAndReadsConfiguration()
	{
		var call = await CaptureIeAsync((c, ct) => c.AttackTypeConfiguration.GetAsync(ct), ConfigurationJson);
		call.ShouldBe(HttpMethod.Get, "/api/attack-type-configuration");

		var configuration = await ReadMappedAsync((c, ct) => c.AttackTypeConfiguration.GetAsync(ct), ConfigurationJson);
		configuration.Configuration.Should().ContainSingle().Which.AutoDisabledForPerfAt.Should().Be(new DateTimeOffset(2026, 10, 1, 12, 0, 0, TimeSpan.Zero));
		configuration.Permissions!.CanEdit.Should().BeTrue();
	}

	[Fact]
	public async Task Update_PatchesPairs()
	{
		var request = new AttackTypeConfigurationUpdateRequest { Configuration = [new AttackTypeDirectory { AttackTypeId = 1, DirectoryId = 2 }] };
		var call = await CaptureIeAsync((c, ct) => c.AttackTypeConfiguration.UpdateAsync(request, ct), "");
		call.ShouldBe(HttpMethod.Patch, "/api/attack-type-configuration", body: """{"configuration":[{"attackTypeId":1,"directoryId":2}]}""");

		await ShouldRefuseIeAsync((c, ct) => c.AttackTypeConfiguration.UpdateAsync(request, ct), "PATCH", "api/attack-type-configuration");
	}

	[Fact]
	public Task Get_Forbidden_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.AttackTypeConfiguration.GetAsync(ct), HttpStatusCode.Forbidden, "License does not allow IoA");
}
