using System.Net;
using Tenable.Api.IdentityExposure.Models;
using static Tenable.Api.Test.Support.IdentityExposureTestKit;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.IdentityExposure;

public class IdentityExposureProfilesTests
{
	private const string ProfileJson = """{"id": 2, "name": "SOC", "deleted": false, "directories": [1, 3], "dirty": true, "hasEverBeenCommitted": true}""";

	private static readonly ProfileCreateRequest Request = new() { Name = "SOC", Directories = [1, 3] };

	[Fact]
	public async Task List_SendsGetAndReadsProfiles()
	{
		var call = await CaptureIeAsync((c, ct) => c.Profiles.ListAsync(ct), "[]");
		call.ShouldBe(HttpMethod.Get, "/api/profiles");

		var profiles = await ReadMappedAsync((c, ct) => c.Profiles.ListAsync(ct), $"[{ProfileJson}]");
		profiles.Should().ContainSingle().Which.Should().BeEquivalentTo(new Profile { Id = 2, Name = "SOC", Deleted = false, Directories = [1, 3], Dirty = true, HasEverBeenCommitted = true });
	}

	[Fact]
	public async Task Create_PostsArrayOfProfiles()
	{
		var call = await CaptureIeAsync((c, ct) => c.Profiles.CreateAsync([Request], ct), $"[{ProfileJson}]");
		call.ShouldBe(HttpMethod.Post, "/api/profiles", body: """[{"name":"SOC","directories":[1,3]}]""");
	}

	[Fact]
	public async Task Get_SendsIdAndReadsProfile()
	{
		var call = await CaptureIeAsync((c, ct) => c.Profiles.GetAsync(2, ct), ProfileJson);
		call.ShouldBe(HttpMethod.Get, "/api/profiles/2");

		var profile = await ReadMappedAsync((c, ct) => c.Profiles.GetAsync(2, ct), ProfileJson);
		profile.Dirty.Should().BeTrue();
	}

	[Fact]
	public async Task Update_PatchesOnlyTheGivenFields()
	{
		var call = await CaptureIeAsync((c, ct) => c.Profiles.UpdateAsync(2, new ProfileUpdateRequest { Name = "SOC 2", Deleted = false, Directories = [3] }, ct), ProfileJson);
		call.ShouldBe(HttpMethod.Patch, "/api/profiles/2", body: """{"name":"SOC 2","deleted":false,"directories":[3]}""");
	}

	[Fact]
	public async Task Delete_Commit_Unstage_SendTheirRequests()
	{
		(await CaptureIeAsync((c, ct) => c.Profiles.DeleteAsync(2, ct), "")).ShouldBe(HttpMethod.Delete, "/api/profiles/2");
		(await CaptureIeAsync((c, ct) => c.Profiles.CommitAsync(2, ct), "")).ShouldBe(HttpMethod.Post, "/api/profiles/2/commit");
		(await CaptureIeAsync((c, ct) => c.Profiles.UnstageAsync(2, ct), "")).ShouldBe(HttpMethod.Post, "/api/profiles/2/unstage");
	}

	[Fact]
	public async Task Copy_PostsNameAndDirectoriesAndReadsProfile()
	{
		var call = await CaptureIeAsync((c, ct) => c.Profiles.CopyAsync(1, Request, ct), ProfileJson);
		call.ShouldBe(HttpMethod.Post, "/api/profiles/from/1", body: """{"name":"SOC","directories":[1,3]}""");

		var copy = await ReadMappedAsync((c, ct) => c.Profiles.CopyAsync(1, Request, ct), ProfileJson);
		copy.Id.Should().Be(2);
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldRefuseIeAsync((c, ct) => c.Profiles.CreateAsync([Request], ct), "POST", "api/profiles");
		await ShouldRefuseIeAsync((c, ct) => c.Profiles.UpdateAsync(2, new ProfileUpdateRequest(), ct), "PATCH", "api/profiles/2");
		await ShouldRefuseIeAsync((c, ct) => c.Profiles.DeleteAsync(2, ct), "DELETE", "api/profiles/2");
		await ShouldRefuseIeAsync((c, ct) => c.Profiles.CommitAsync(2, ct), "POST", "api/profiles/2/commit");
		await ShouldRefuseIeAsync((c, ct) => c.Profiles.UnstageAsync(2, ct), "POST", "api/profiles/2/unstage");
		await ShouldRefuseIeAsync((c, ct) => c.Profiles.CopyAsync(1, Request, ct), "POST", "api/profiles/from/1");
	}

	[Fact]
	public Task Create_LimitReached_RaisesApiException()
		=> ShouldFailIeAsync((c, ct) => c.Profiles.CreateAsync([Request], ct), HttpStatusCode.BadRequest, "MAX_ENTITY_COUNT_REACHED");
}
