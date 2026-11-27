using System.Net;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureAttackTypesTests
{
	private const string AttackTypeJson = """
		{"id": 1, "codeName": "I-DCSync", "name": "DCSync", "yaraRules": "rule example {}", "description": "Replication abuse.",
		"mitreAttackDescription": "T1003.006", "criticity": "critical", "resources": [{"name": "MITRE", "url": "https://attack.mitre.org/", "type": "hyperlink"}],
		"vectorTemplate": "<%= source_hostname %> replicated secrets", "vectorTemplateReplacements": [{"name": "source_hostname", "valueType": "string"}],
		"eventWeight": "high"}
		""";

	[Fact]
	public async Task List_SendsGetAndReadsAttackTypes()
	{
		var call = await CaptureIeAsync((c, ct) => c.AttackTypes.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/attack-types");

		var types = await ReadMappedAsync((c, ct) => c.AttackTypes.ListAsync(ct), $"[{AttackTypeJson}]");
		types.Should().ContainSingle().Which.VectorTemplateReplacements.Should().ContainSingle().Which.Name.Should().Be("source_hostname");
	}

	[Fact]
	public Task List_Forbidden_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.AttackTypes.ListAsync(ct), HttpStatusCode.Forbidden, "Missing permission read:attack-type");
}
