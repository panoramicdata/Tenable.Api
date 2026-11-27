using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureLockoutPolicyTests
{
	private const string PolicyJson = """{"enabled": true, "lockoutDuration": 900, "failedAttemptThreshold": 5, "failedAttemptPeriod": 300}""";

	[Fact]
	public async Task Get_SendsGetAndReadsPolicy()
	{
		var call = await CaptureIeAsync((c, ct) => c.LockoutPolicy.GetAsync(ct), PolicyJson);
		call.ShouldBe(HttpMethod.Get, "/api/lockout-policy");

		var policy = await ReadMappedAsync((c, ct) => c.LockoutPolicy.GetAsync(ct), PolicyJson);
		policy.Should().BeEquivalentTo(new LockoutPolicy { Enabled = true, LockoutDuration = 900, FailedAttemptThreshold = 5, FailedAttemptPeriod = 300 });
	}

	[Fact]
	public async Task Update_PatchesOnlyTheGivenFieldsAndIsRefusedWhenReadOnly()
	{
		var request = new LockoutPolicy { FailedAttemptThreshold = 3 };
		var call = await CaptureIeAsync((c, ct) => c.LockoutPolicy.UpdateAsync(request, ct), "");
		call.ShouldBe(HttpMethod.Patch, "/api/lockout-policy", body: """{"failedAttemptThreshold":3}""");

		await ShouldRefuseIeAsync((c, ct) => c.LockoutPolicy.UpdateAsync(request, ct), "PATCH", "api/lockout-policy");
	}

	[Fact]
	public Task Get_Forbidden_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.LockoutPolicy.GetAsync(ct), HttpStatusCode.Forbidden, "Missing permission read:lockout-policy");
}
