using Tenable.Api.Asm.Models;

namespace Tenable.Api.IntegrationTest.Asm;

[Collection(TenableTestGroup.Name)]
public class AsmReadTests(TenableFixture fixture)
{
	[Fact]
	public async Task Columns_AreListed()
	{
		var columns = await fixture.Asm.Global.GetColumnsAsync(TestContext.Current.CancellationToken);

		columns.Columns.Should().NotBeEmpty();
	}

	[Fact]
	public async Task Tags_AreListedAndSearchable()
	{
		var ct = TestContext.Current.CancellationToken;
		var tags = await fixture.Asm.Tags.ListAsync(null, ct);
		tags.Should().OnlyContain(t => t.Id > 0);

		if (tags.FirstOrDefault(t => !string.IsNullOrEmpty(t.Name)) is { } tag)
		{
			var found = await fixture.Asm.Tags.SearchAsync(new TagSearchRequest { Keyword = tag.Name! }, ct);
			found.Should().Contain(t => t.Id == tag.Id);
		}
	}

	[Fact]
	public async Task Alerts_AreListed()
	{
		var alerts = await fixture.Asm.Alerts.ListAsync(new AlertListOptions { Limit = 5 }, TestContext.Current.CancellationToken);

		alerts.Should().HaveCountLessThanOrEqualTo(5);
	}
}
