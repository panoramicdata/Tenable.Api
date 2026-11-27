namespace Tenable.Api.Test.Platform;

/// <summary>The Platform access control, agent, credential, exclusion, activity log and server groups are created once per client.</summary>
public class PlatformAccessAndAgentsGroupsTests
{
	[Fact]
	public void Groups_AreCreatedOnceAndReused()
	{
		using var client = TestClient.Create<TenableCloudClient>(new StubHandler());
		var platform = client.Platform;

		platform.ApiSecurity.Should().BeSameAs(platform.ApiSecurity);
		platform.ObjectPermissions.Should().BeSameAs(platform.ObjectPermissions);
		platform.Users.Should().BeSameAs(platform.Users);
		platform.UserGroups.Should().BeSameAs(platform.UserGroups);
		platform.Roles.Should().BeSameAs(platform.Roles);
		platform.AccessPermissions.Should().BeSameAs(platform.AccessPermissions);
		platform.Agents.Should().BeSameAs(platform.Agents);
		platform.AgentGroups.Should().BeSameAs(platform.AgentGroups);
		platform.AgentConfig.Should().BeSameAs(platform.AgentConfig);
		platform.AgentExclusions.Should().BeSameAs(platform.AgentExclusions);
		platform.AgentTasks.Should().BeSameAs(platform.AgentTasks);
		platform.Credentials.Should().BeSameAs(platform.Credentials);
		platform.Exclusions.Should().BeSameAs(platform.Exclusions);
		platform.ActivityLog.Should().BeSameAs(platform.ActivityLog);
		platform.Server.Should().BeSameAs(platform.Server);
	}
}
