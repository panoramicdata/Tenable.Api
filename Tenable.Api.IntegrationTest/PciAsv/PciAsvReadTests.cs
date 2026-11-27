using Tenable.Api.PciAsv.Models;

namespace Tenable.Api.IntegrationTest.PciAsv;

[Collection(TenableTestGroup.Name)]
public class PciAsvReadTests(TenableFixture fixture)
{
	[Fact]
	public async Task Scans_AreListed()
	{
		var scans = await fixture.Cloud.PciAsv.Scans.ListAsync(new PciAsvListOptions { Limit = 5 }, TestContext.Current.CancellationToken);

		scans.Scans.Should().HaveCountLessThanOrEqualTo(5);
	}

	[Fact]
	public async Task Attestations_AreListedWithTheirDetails()
	{
		var ct = TestContext.Current.CancellationToken;
		var attestations = await fixture.Cloud.PciAsv.Attestations.ListAsync(new AttestationListOptions { Limit = 5 }, ct);
		attestations.Attestations.Should().HaveCountLessThanOrEqualTo(5);

		if (attestations.Attestations.FirstOrDefault(a => a.Uuid is not null) is { Uuid: { } id })
		{
			var attestation = await fixture.Cloud.PciAsv.Attestations.GetAsync(id, ct);
			attestation.Uuid.Should().Be(id);

			var paging = new PciAsvListOptions { Limit = 5 };
			(await fixture.Cloud.PciAsv.Attestations.ListDisputesAsync(id, paging, ct)).Disputes.Should().OnlyContain(d => d.AttestationUuid == null || d.AttestationUuid == id);
			(await fixture.Cloud.PciAsv.Attestations.ListUndisputedFailuresAsync(id, paging, ct)).Failures.Should().HaveCountLessThanOrEqualTo(5);
			(await fixture.Cloud.PciAsv.Attestations.ListAssetsAsync(id, paging, ct)).Assets.Should().HaveCountLessThanOrEqualTo(5);
		}
	}
}
