using Tenable.Api.ReadOnly;

namespace Tenable.Api.Test.Core;

public class ReadOnlyRoutesTests
{
	[Theory]
	[InlineData("source/{#}", "source/42", true)]
	[InlineData("source/{#}", "source/add", false)]
	[InlineData("scans/{scan_id}/search", "scans/abc-1/search", true)]
	[InlineData("scans/{scan_id}/search", "scans/a/b/search", false)]
	[InlineData("tags/search", "tags/search/more", false)]
	[InlineData("tags/search", "x/tags/search", false)]
	[InlineData("v1.0/search", "v1x0/search", false)]
	[InlineData("v1.0/search", "v1.0/search", true)]
	public void Templates_MatchWholePathsSegmentBySegment(string template, string path, bool expected)
		=> new ReadOnlyRoutes([template], [template]).IsReadOnlyPost(path).Should().Be(expected);

	[Fact]
	public void SideEffectGets_AreMatchedSeparatelyFromReadOnlyPosts()
	{
		var routes = new ReadOnlyRoutes(["search"], ["send/{id}"]);

		routes.IsReadOnlyPost("search").Should().BeTrue();
		routes.IsReadOnlyPost("send/1").Should().BeFalse();
		routes.IsSideEffectGet("send/1").Should().BeTrue();
		routes.IsSideEffectGet("search").Should().BeFalse();
	}

	[Fact]
	public void NoTemplates_MatchNothing()
	{
		var routes = new ReadOnlyRoutes([], []);

		routes.IsReadOnlyPost(string.Empty).Should().BeFalse();
		routes.IsSideEffectGet("anything").Should().BeFalse();
	}

	[Fact]
	public void Cloud_CoversEveryCloudProduct()
		=> ReadOnlyRouteTable.Cloud.Should().Equal(
			ReadOnlyRouteTable.VulnerabilityManagement,
			ReadOnlyRouteTable.Platform,
			ReadOnlyRouteTable.WebAppScanning,
			ReadOnlyRouteTable.Mssp,
			ReadOnlyRouteTable.ExposureManagement,
			ReadOnlyRouteTable.PciAsv);
}
