using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureSyslogsTests
{
	private const string SyslogJson = """
		{"id": 7, "ip": "192.0.2.50", "port": 514, "protocol": "TCP", "tls": true, "criticityThreshold": 50, "description": "SIEM",
		"filterExpression": {"AND": [{"dc": "DC01"}], "OR": [{"cn": "admin"}]}, "inputType": "adObjectChanges", "directories": [1], "checkers": [3], "attackTypes": [1],
		"profiles": [1], "shouldNotifyOnInitialFullSecurityCheck": false, "relayId": 2, "healthCheckNames": ["ldap"]}
		""";

	private const string TestBody = """{"ip":"192.0.2.50","port":514,"protocol":"UDP","tls":false,"criticityThreshold":50,"directories":[1],"inputType":"attacks"}""";

	[Fact]
	public async Task List_SendsGetAndReadsNotifiers()
	{
		var call = await CaptureIeAsync((c, ct) => c.Syslogs.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/syslogs");

		var syslogs = await ReadMappedAsync((c, ct) => c.Syslogs.ListAsync(ct), $"[{SyslogJson}]");
		var syslog = syslogs.Should().ContainSingle().Subject;
		syslog.Protocol.Should().Be(SyslogProtocol.Tcp);
		syslog.InputType.Should().Be(NotifierInputType.AdObjectChanges);
	}

	[Fact]
	public async Task Create_PostsArrayOfNotifiers()
	{
		var request = new SyslogCreateRequest
		{
			Ip = "192.0.2.50",
			Port = 514,
			Protocol = SyslogProtocol.Tcp,
			Tls = true,
			CriticityThreshold = 50,
			Directories = [1],
			Description = "SIEM",
			InputType = NotifierInputType.Deviances,
			RelayId = 2,
			Checkers = [3],
			Profiles = [1],
			AttackTypes = [1],
			FilterExpression = new SearchExpression { Or = [new Dictionary<string, string> { ["cn"] = "admin" }] },
			HealthCheckNames = ["ldap"],
			ShouldNotifyOnInitialFullSecurityCheck = true
		};
		var call = await CaptureIeAsync((c, ct) => c.Syslogs.CreateAsync([request], ct), $"[{SyslogJson}]");
		call.ShouldBe(
			HttpMethod.Post,
			"/api/syslogs",
			body: """[{"shouldNotifyOnInitialFullSecurityCheck":true,"ip":"192.0.2.50","port":514,"protocol":"TCP","tls":true,"criticityThreshold":50,"directories":[1],"description":"SIEM","inputType":"deviances","relayId":2,"checkers":[3],"profiles":[1],"attackTypes":[1],"filterExpression":{"OR":[{"cn":"admin"}]},"healthCheckNames":["ldap"]}]""");
	}

	[Fact]
	public async Task Get_SendsIdAndReadsNotifier()
	{
		var call = await CaptureIeAsync((c, ct) => c.Syslogs.GetAsync(7, ct), SyslogJson);
		call.ShouldBe(HttpMethod.Get, "/api/syslogs/7");

		var syslog = await ReadMappedAsync((c, ct) => c.Syslogs.GetAsync(7, ct), SyslogJson);
		syslog.FilterExpression!.Or.Should().ContainSingle();
	}

	[Fact]
	public async Task Update_PatchesOnlyTheGivenFields()
	{
		var request = new SyslogUpdateRequest
		{
			Ip = "192.0.2.51",
			Port = 6514,
			Protocol = SyslogProtocol.Tcp,
			Tls = true,
			CriticityThreshold = 30,
			Description = "SIEM 2",
			FilterExpression = new SearchExpression(),
			InputType = NotifierInputType.Attacks,
			Directories = [1],
			Checkers = [3],
			Profiles = [1],
			AttackTypes = [2],
			RelayId = 2
		};
		var call = await CaptureIeAsync((c, ct) => c.Syslogs.UpdateAsync(7, request, ct), SyslogJson);
		call.ShouldBe(
			HttpMethod.Patch,
			"/api/syslogs/7",
			body: """{"ip":"192.0.2.51","port":6514,"protocol":"TCP","tls":true,"criticityThreshold":30,"description":"SIEM 2","filterExpression":{},"inputType":"attacks","directories":[1],"checkers":[3],"profiles":[1],"attackTypes":[2],"relayId":2}""");
	}

	[Fact]
	public async Task Delete_SendsDelete()
	{
		var call = await CaptureIeAsync((c, ct) => c.Syslogs.DeleteAsync(7, ct), "");
		call.ShouldBe(HttpMethod.Delete, "/api/syslogs/7");
	}

	[Fact]
	public async Task SendTest_PostsUnsavedSettings()
	{
		var call = await CaptureIeAsync((c, ct) => c.Syslogs.SendTestAsync(TestRequest(), ct), "");
		call.ShouldBe(HttpMethod.Post, "/api/syslogs/test-message", body: TestBody);
	}

	[Fact]
	public async Task SendSavedTest_SendsGet()
	{
		var call = await CaptureIeAsync((c, ct) => c.Syslogs.SendSavedTestAsync(7, ct), "");
		call.ShouldBe(HttpMethod.Get, "/api/syslogs/test-message/7");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldRefuseIeAsync((c, ct) => c.Syslogs.CreateAsync([], ct), "POST", "api/syslogs");
		await ShouldRefuseIeAsync((c, ct) => c.Syslogs.UpdateAsync(7, new SyslogUpdateRequest(), ct), "PATCH", "api/syslogs/7");
		await ShouldRefuseIeAsync((c, ct) => c.Syslogs.DeleteAsync(7, ct), "DELETE", "api/syslogs/7");
		await ShouldRefuseIeAsync((c, ct) => c.Syslogs.SendTestAsync(TestRequest(), ct), "POST", "api/syslogs/test-message");
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Syslogs.GetAsync(99, ct), HttpStatusCode.NotFound, "Syslog not found");

	private static SyslogTestRequest TestRequest() => new()
	{
		Ip = "192.0.2.50",
		Port = 514,
		Protocol = SyslogProtocol.Udp,
		Tls = false,
		CriticityThreshold = 50,
		Directories = [1],
		InputType = NotifierInputType.Attacks
	};
}
