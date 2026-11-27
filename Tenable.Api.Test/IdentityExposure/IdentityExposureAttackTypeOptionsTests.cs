using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureAttackTypeOptionsTests
{
	private const string OptionJson = """
		{"id": 66, "codename": "O-WHITELISTED-SOURCE-HOSTNAMES", "profileId": 1, "directoryId": 3, "value": "[\"adconnect\"]",
		"valueType": "array/string", "name": "Whitelisted source hostnames", "description": "Allow attacks from these hostnames.",
		"translations": ["en"], "staged": true, "attackTypeId": 1}
		""";

	internal const string OptionRequestBody = """[{"codename":"O-WHITELISTED-SOURCE-HOSTNAMES","directoryId":3,"value":"[445]","valueType":"array/integer"}]""";

	internal static IReadOnlyList<ProfileOptionRequest> OptionRequests() =>
		[new ProfileOptionRequest { Codename = "O-WHITELISTED-SOURCE-HOSTNAMES", DirectoryId = 3, Value = "[445]", ValueType = "array/integer" }];

	[Fact]
	public async Task List_SendsStageAndReadsOptions()
	{
		var call = await CaptureIeAsync((c, ct) => c.AttackTypeOptions.ListAsync(1, 2, OptionStage.Staged, ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/profiles/1/attack-types/2/attack-type-options", "?staged=1");

		var applied = await CaptureIeAsync((c, ct) => c.AttackTypeOptions.ListAsync(1, 2, OptionStage.Applied, ct), "[]");
		applied.Uri.Query.Should().Be("?staged=0");

		var options = await ReadMappedAsync((c, ct) => c.AttackTypeOptions.ListAsync(1, 2, null, ct), $"[{OptionJson}]");
		options.Should().ContainSingle().Which.AttackTypeId.Should().Be(1);
	}

	[Fact]
	public async Task Create_PostsOptionsAndIsRefusedWhenReadOnly()
	{
		var call = await CaptureIeAsync((c, ct) => c.AttackTypeOptions.CreateAsync(1, 2, OptionRequests(), ct), $"[{OptionJson}]");
		call.ShouldBe(HttpMethod.Post, "/api/profiles/1/attack-types/2/attack-type-options", body: OptionRequestBody);

		await ShouldRefuseIeAsync((c, ct) => c.AttackTypeOptions.CreateAsync(1, 2, OptionRequests(), ct), "POST", "api/profiles/1/attack-types/2/attack-type-options");
	}

	[Fact]
	public Task List_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.AttackTypeOptions.ListAsync(9, 2, null, ct), HttpStatusCode.NotFound, "Profile not found");
}
