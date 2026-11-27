using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposurePreferencesTests
{
	private const string PreferencesJson = """{"language": "en", "preferredProfileId": 1}""";

	[Fact]
	public async Task Get_SendsGetAndReadsPreferences()
	{
		var call = await CaptureIeAsync((c, ct) => c.Preferences.GetAsync(ct), PreferencesJson);
		call.ShouldBe(HttpMethod.Get, "/api/preferences");

		var preferences = await ReadMappedAsync((c, ct) => c.Preferences.GetAsync(ct), PreferencesJson);
		preferences.Should().BeEquivalentTo(new Preferences { Language = "en", PreferredProfileId = 1 });
	}

	[Fact]
	public async Task Update_PatchesLanguageAndIsRefusedWhenReadOnly()
	{
		var request = new Preferences { Language = "fr" };
		var call = await CaptureIeAsync((c, ct) => c.Preferences.UpdateAsync(request, ct), PreferencesJson);
		call.ShouldBe(HttpMethod.Patch, "/api/preferences", body: """{"language":"fr"}""");

		await ShouldRefuseIeAsync((c, ct) => c.Preferences.UpdateAsync(request, ct), "PATCH", "api/preferences");
	}

	[Fact]
	public Task Update_BadRequest_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Preferences.UpdateAsync(new Preferences { Language = "xx" }, ct), HttpStatusCode.BadRequest, "Unknown language");
}
