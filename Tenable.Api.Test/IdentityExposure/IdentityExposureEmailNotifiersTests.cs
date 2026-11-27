using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureEmailNotifiersTests
{
	private const string NotifierJson = """
		{"id": 5, "address": "soc@example.com", "criticityThreshold": 50, "directories": [1, 3], "description": "SOC", "checkers": [3],
		"attackTypes": [1], "profiles": [1], "shouldNotifyOnInitialFullSecurityCheck": false, "inputType": "deviances", "healthCheckNames": ["ldap"]}
		""";

	private const string TestBody = """{"address":"soc@example.com","criticityThreshold":50,"directories":[1],"inputType":"healthChecks"}""";

	[Fact]
	public async Task List_SendsGetAndReadsNotifiers()
	{
		var call = await CaptureIeAsync((c, ct) => c.EmailNotifiers.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/email-notifiers");

		var notifiers = await ReadMappedAsync((c, ct) => c.EmailNotifiers.ListAsync(ct), $"[{NotifierJson}]");
		notifiers.Should().ContainSingle().Which.InputType.Should().Be(NotifierInputType.Deviances);
	}

	[Fact]
	public async Task Create_PostsArrayOfNotifiers()
	{
		var request = new EmailNotifierCreateRequest
		{
			Address = "soc@example.com",
			CriticityThreshold = 50,
			Directories = [1, 3],
			Description = "SOC",
			InputType = NotifierInputType.Deviances,
			Checkers = [3],
			Profiles = [1],
			AttackTypes = [2],
			ShouldNotifyOnInitialFullSecurityCheck = false
		};
		var call = await CaptureIeAsync((c, ct) => c.EmailNotifiers.CreateAsync([request], ct), $"[{NotifierJson}]");
		call.ShouldBe(
			HttpMethod.Post,
			"/api/email-notifiers",
			body: """[{"shouldNotifyOnInitialFullSecurityCheck":false,"address":"soc@example.com","criticityThreshold":50,"directories":[1,3],"description":"SOC","inputType":"deviances","checkers":[3],"profiles":[1],"attackTypes":[2]}]""");
	}

	[Fact]
	public async Task Get_SendsIdAndReadsNotifier()
	{
		var call = await CaptureIeAsync((c, ct) => c.EmailNotifiers.GetAsync(5, ct), NotifierJson);
		call.ShouldBe(HttpMethod.Get, "/api/email-notifiers/5");

		var notifier = await ReadMappedAsync((c, ct) => c.EmailNotifiers.GetAsync(5, ct), NotifierJson);
		notifier.Address.Should().Be("soc@example.com");
	}

	[Fact]
	public async Task Update_PatchesOnlyTheGivenFields()
	{
		var request = new EmailNotifierUpdateRequest { Address = "it@example.com", CriticityThreshold = 30, Directories = [1], Description = "IT", Checkers = [3], AttackTypes = [1], Profiles = [1], InputType = NotifierInputType.Attacks };
		var call = await CaptureIeAsync((c, ct) => c.EmailNotifiers.UpdateAsync(5, request, ct), NotifierJson);
		call.ShouldBe(
			HttpMethod.Patch,
			"/api/email-notifiers/5",
			body: """{"address":"it@example.com","criticityThreshold":30,"directories":[1],"description":"IT","checkers":[3],"attackTypes":[1],"profiles":[1],"inputType":"attacks"}""");
	}

	[Fact]
	public async Task Delete_SendsDelete()
	{
		var call = await CaptureIeAsync((c, ct) => c.EmailNotifiers.DeleteAsync(5, ct), "");
		call.ShouldBe(HttpMethod.Delete, "/api/email-notifiers/5");
	}

	[Fact]
	public async Task SendTest_PostsUnsavedSettings()
	{
		var call = await CaptureIeAsync((c, ct) => c.EmailNotifiers.SendTestAsync(TestRequest(), ct), "");
		call.ShouldBe(HttpMethod.Post, "/api/email-notifiers/test-message", body: TestBody);
	}

	[Fact]
	public async Task SendSavedTest_SendsGet()
	{
		var call = await CaptureIeAsync((c, ct) => c.EmailNotifiers.SendSavedTestAsync(5, ct), "");
		call.ShouldBe(HttpMethod.Get, "/api/email-notifiers/test-message/5");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldRefuseIeAsync((c, ct) => c.EmailNotifiers.CreateAsync([], ct), "POST", "api/email-notifiers");
		await ShouldRefuseIeAsync((c, ct) => c.EmailNotifiers.UpdateAsync(5, new EmailNotifierUpdateRequest(), ct), "PATCH", "api/email-notifiers/5");
		await ShouldRefuseIeAsync((c, ct) => c.EmailNotifiers.DeleteAsync(5, ct), "DELETE", "api/email-notifiers/5");
		await ShouldRefuseIeAsync((c, ct) => c.EmailNotifiers.SendTestAsync(TestRequest(), ct), "POST", "api/email-notifiers/test-message");
	}

	[Fact]
	public Task Get_NotFound_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.EmailNotifiers.GetAsync(99, ct), HttpStatusCode.NotFound, "Email notifier not found");

	private static EmailNotifierTestRequest TestRequest()
		=> new() { Address = "soc@example.com", CriticityThreshold = 50, Directories = [1], InputType = NotifierInputType.HealthChecks };
}
