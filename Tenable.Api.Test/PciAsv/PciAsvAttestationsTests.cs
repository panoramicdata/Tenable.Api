using System.Net;
using Tenable.Api.PciAsv.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.PciAsv;

public class PciAsvAttestationsTests
{
	private static readonly Guid AttestationId = Guid.Parse("a13b1497-5fec-41be-a9d6-ffef794c304c");

	private const string AttestationPath = "/pci-asv/attestations/details/a13b1497-5fec-41be-a9d6-ffef794c304c";

	private const string PaginationJson = """{"total": 2, "offset": 0, "limit": 200, "sort": [{"name": "name", "order": "asc"}]}""";

	private const string AttestationJson = """
		{
			"owner": "owner@example.com", "latest_comment": "None", "submitted_at": "2026-02-12T10:27:21.988Z", "assessor": "assessor@example.com",
			"dispute_count": 3, "customer_uuid": "0010d632-4c24-4b71-9a4f-71416c375d47", "attestation_internal_notes_count": "4",
			"scan_completion_date": "2026-01-28T12:42:21Z", "created_at": "2026-02-12T10:25:48Z", "failure_count": 15, "created_by": "creator@example.com",
			"uuid": "a13b1497-5fec-41be-a9d6-ffef794c304c", "asset_count": 1, "passed_dispute_count": 1, "undisputed_failure_count": 12,
			"scan_expiration_date": "2026-04-28T12:42:21Z", "updated_at": "2026-09-08T05:07:18Z", "updated_by": "updater@example.com",
			"name": "PCI Attestation", "failed_dispute_count": 1, "cde.uuid": "4e533e20-bb69-d12d-9336-3ce52b679552", "company": "Example",
			"undetermined_dispute_count": 1, "excluded_asset_count": 0, "status": "needs-work",
			"contact": {
				"contact_name": "Person", "email": "person@example.com", "title": "SW", "phone_number": "123456789", "company_name": "Example, Inc.",
				"company_url": "example.com", "city": "San Jose", "state": "CA", "zip_code": "95116", "country": "US",
				"submitted_at": "2026-02-12T10:27:21Z", "submitted_by_username": "submitter@example.com", "submitted_by_id": "9b0aae86-71f8-40f0-bfd7-c5b7f16602a8",
				"dispute_failure_reason": "Insufficient evidence", "dispute_failure_comments": "Resubmit", "address_1": "1234 Main St.", "address_2": "Suite 5"
			}
		}
		""";

	[Fact]
	public async Task List_SendsStatusTypesAndPagingAndReadsAttestations()
	{
		var options = new AttestationListOptions { StatusTypes = [AttestationStatusType.InProgress, AttestationStatusType.NeedsWork], Sort = "name:asc", Limit = 50, Offset = 10 };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.PciAsv.Attestations.ListAsync(options, ct), """{"pagination": {}, "attestations": []}""");
		call.ShouldBe(HttpMethod.Get, "/pci-asv/attestations/list", "?status_type=IN_PROGRESS&status_type=NEEDS_WORK&sort=name%3Aasc&limit=50&offset=10");

		var list = await TestClient.ReadAsync<TenableCloudClient, AttestationList>((c, ct) => c.PciAsv.Attestations.ListAsync(null, ct), $$"""{"pagination": {{PaginationJson}}, "attestations": [{{AttestationJson}}]}""");
		list.Pagination.Should().BeEquivalentTo(new PciAsvPagination { Total = 2, Offset = 0, Limit = 200, Sort = [new PciAsvSort { Name = "name", Order = "asc" }] });
		list.Attestations.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedAttestation());
	}

	[Fact]
	public async Task List_WithoutOptions_SendsNoQuery()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.PciAsv.Attestations.ListAsync(null, ct), """{"pagination": {}, "attestations": null}""");
		call.ShouldBe(HttpMethod.Get, "/pci-asv/attestations/list");
	}

	[Fact]
	public async Task Get_ReadsEveryField()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.PciAsv.Attestations.GetAsync(AttestationId, ct), AttestationJson);
		call.ShouldBe(HttpMethod.Get, AttestationPath);

		var attestation = await TestClient.ReadAsync<TenableCloudClient, Attestation>((c, ct) => c.PciAsv.Attestations.GetAsync(AttestationId, ct), AttestationJson);
		attestation.Should().BeEquivalentTo(ExpectedAttestation());
	}

	[Fact]
	public async Task ListDisputes_SendsPagingAndReadsDisputes()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>(
			(c, ct) => c.PciAsv.Attestations.ListDisputesAsync(AttestationId, new PciAsvListOptions { Sort = "created_at:desc", Limit = 2 }, ct),
			"""{"pagination": {}, "disputes": []}""");
		call.ShouldBe(HttpMethod.Get, AttestationPath + "/disputes", "?sort=created_at%3Adesc&limit=2");

		const string json = """
			{"pagination": {"total": 17}, "disputes": [{
				"severity": 2, "owner": "tester@example.com", "reason": "false-positive", "plugin_id": 106230, "latest_comment": "None",
				"customer_uuid": "196d99ba-7f93-4945-be6c-1a6089b36a7c", "created_at": "2026-09-15T12:20:45Z", "failure_count": 1, "explanation": "FP3",
				"plugin_name": "Apache Default Index Page", "created_by": "tester@example.com", "determination_comment": "Pass",
				"uuid": "a0aaf660-9308-422c-8545-daa764886cf9", "cloned": true, "updated_at": "2026-09-16T04:52:30Z",
				"attestation_uuid": "47d04762-387d-44c0-aadc-b845d7227089", "updated_by": "reviewer@example.com", "name": "target3.example.com 106230",
				"scan_date": "2026-09-15T05:04:21Z", "status": "passed"}]}
			""";
		var list = await TestClient.ReadAsync<TenableCloudClient, DisputeList>((c, ct) => c.PciAsv.Attestations.ListDisputesAsync(AttestationId, null, ct), json);
		list.Pagination!.Total.Should().Be(17);
		list.Disputes.Should().ContainSingle().Which.Should().BeEquivalentTo(new Dispute
		{
			Severity = 2,
			Owner = "tester@example.com",
			Reason = "false-positive",
			PluginId = 106230,
			LatestComment = "None",
			CustomerUuid = Guid.Parse("196d99ba-7f93-4945-be6c-1a6089b36a7c"),
			CreatedAt = Utc(2026, 9, 15, 12, 20, 45),
			FailureCount = 1,
			Explanation = "FP3",
			PluginName = "Apache Default Index Page",
			CreatedBy = "tester@example.com",
			DeterminationComment = "Pass",
			Uuid = Guid.Parse("a0aaf660-9308-422c-8545-daa764886cf9"),
			Cloned = true,
			UpdatedAt = Utc(2026, 9, 16, 4, 52, 30),
			AttestationUuid = Guid.Parse("47d04762-387d-44c0-aadc-b845d7227089"),
			UpdatedBy = "reviewer@example.com",
			Name = "target3.example.com 106230",
			ScanDate = Utc(2026, 9, 15, 5, 4, 21),
			Status = "passed"
		});
	}

	[Fact]
	public async Task ListUndisputedFailures_ReadsFailures()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.PciAsv.Attestations.ListUndisputedFailuresAsync(AttestationId, null, ct), """{"failures": []}""");
		call.ShouldBe(HttpMethod.Get, "/pci-asv/attestations/a13b1497-5fec-41be-a9d6-ffef794c304c/failures/undisputed/list");

		const string json = """
			{"pagination": {"total": 1}, "failures": [{
				"severity": 3, "plugin_id": 173384, "cvss_score": 9.8, "address": "192.0.2.10", "scan_uuid": "2693c579-0ab0-40c9-8eef-d8f1e18167ef",
				"duplicate": false, "rerank_type": "not-reranked", "plugin_name": "OpenSSH Multiple Vulnerabilities", "uuid": "a3382dad-b0a8-4919-846d-1ec504d1e05f",
				"protocol": "tcp", "asset_name": "Asset Name", "port": 22, "attestation_uuid": "dd39c320-ee0f-4a8d-9a7b-4cd334425fd7",
				"scan_name": "Scan Name", "scan_date": "2026-06-08T17:05:04Z"}]}
			""";
		var list = await TestClient.ReadAsync<TenableCloudClient, UndisputedFailureList>((c, ct) => c.PciAsv.Attestations.ListUndisputedFailuresAsync(AttestationId, null, ct), json);
		list.Failures.Should().ContainSingle().Which.Should().BeEquivalentTo(new UndisputedFailure
		{
			Severity = 3,
			PluginId = 173384,
			CvssScore = 9.8,
			Address = "192.0.2.10",
			ScanUuid = Guid.Parse("2693c579-0ab0-40c9-8eef-d8f1e18167ef"),
			Duplicate = false,
			RerankType = "not-reranked",
			PluginName = "OpenSSH Multiple Vulnerabilities",
			Uuid = Guid.Parse("a3382dad-b0a8-4919-846d-1ec504d1e05f"),
			Protocol = "tcp",
			AssetName = "Asset Name",
			Port = 22,
			AttestationUuid = Guid.Parse("dd39c320-ee0f-4a8d-9a7b-4cd334425fd7"),
			ScanName = "Scan Name",
			ScanDate = Utc(2026, 6, 8, 17, 5, 4)
		});
	}

	[Fact]
	public async Task ListAssets_SendsOffsetAndReadsAssets()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.PciAsv.Attestations.ListAssetsAsync(AttestationId, new PciAsvListOptions { Offset = 200 }, ct), """{"assets": []}""");
		call.ShouldBe(HttpMethod.Get, "/pci-asv/attestations/a13b1497-5fec-41be-a9d6-ffef794c304c/assets/list", "?offset=200");

		const string json = """
			{"assets": [{
				"excluded": true, "undisputed_failure_count": 14, "address": "192.0.2.11", "fqdn": "target.example.com",
				"attestation_uuid": "12ec4034-1fcb-11ee-be56-0242ac120002", "scan_uuid": "6e384626-5937-476d-9f15-224df98e3fd6", "name": "Asset Name",
				"operating_system": "Linux Kernel 3.13", "failure_count": 15, "scan_name": "Scan Name", "scan_date": "2026-07-06T15:57:26Z",
				"uuid": "2faa4bfe-1fcb-11ee-be56-0242ac120002"}]}
			""";
		var list = await TestClient.ReadAsync<TenableCloudClient, AttestationAssetList>((c, ct) => c.PciAsv.Attestations.ListAssetsAsync(AttestationId, null, ct), json);
		list.Pagination.Should().BeNull();
		list.Assets.Should().ContainSingle().Which.Should().BeEquivalentTo(new AttestationAsset
		{
			Excluded = true,
			UndisputedFailureCount = 14,
			Address = "192.0.2.11",
			Fqdn = "target.example.com",
			AttestationUuid = Guid.Parse("12ec4034-1fcb-11ee-be56-0242ac120002"),
			ScanUuid = Guid.Parse("6e384626-5937-476d-9f15-224df98e3fd6"),
			Name = "Asset Name",
			OperatingSystem = "Linux Kernel 3.13",
			FailureCount = 15,
			ScanName = "Scan Name",
			ScanDate = Utc(2026, 7, 6, 15, 57, 26),
			Uuid = Guid.Parse("2faa4bfe-1fcb-11ee-be56-0242ac120002")
		});
	}

	[Fact]
	public Task Forbidden_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.PciAsv.Attestations.GetAsync(AttestationId, ct),
			HttpStatusCode.Forbidden,
			"""{"error": "Access to PCI attestations has not been granted"}""",
			"Access to PCI attestations has not been granted");

	private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute, int second)
		=> new(year, month, day, hour, minute, second, TimeSpan.Zero);

	private static Attestation ExpectedAttestation() => new()
	{
		Owner = "owner@example.com",
		LatestComment = "None",
		SubmittedAt = new DateTimeOffset(2026, 2, 12, 10, 27, 21, 988, TimeSpan.Zero),
		Assessor = "assessor@example.com",
		DisputeCount = 3,
		CustomerUuid = "0010d632-4c24-4b71-9a4f-71416c375d47",
		InternalNotesCount = 4,
		ScanCompletionDate = Utc(2026, 1, 28, 12, 42, 21),
		CreatedAt = Utc(2026, 2, 12, 10, 25, 48),
		FailureCount = 15,
		CreatedBy = "creator@example.com",
		Uuid = AttestationId,
		AssetCount = 1,
		PassedDisputeCount = 1,
		UndisputedFailureCount = 12,
		ScanExpirationDate = Utc(2026, 4, 28, 12, 42, 21),
		UpdatedAt = Utc(2026, 9, 8, 5, 7, 18),
		UpdatedBy = "updater@example.com",
		Name = "PCI Attestation",
		FailedDisputeCount = 1,
		CdeUuid = Guid.Parse("4e533e20-bb69-d12d-9336-3ce52b679552"),
		Company = "Example",
		UndeterminedDisputeCount = 1,
		ExcludedAssetCount = 0,
		Status = "needs-work",
		Contact = new AttestationContact
		{
			ContactName = "Person",
			Email = "person@example.com",
			Title = "SW",
			PhoneNumber = "123456789",
			CompanyName = "Example, Inc.",
			CompanyUrl = "example.com",
			City = "San Jose",
			State = "CA",
			ZipCode = "95116",
			Country = "US",
			SubmittedAt = Utc(2026, 2, 12, 10, 27, 21),
			SubmittedByUsername = "submitter@example.com",
			SubmittedById = Guid.Parse("9b0aae86-71f8-40f0-bfd7-c5b7f16602a8"),
			DisputeFailureReason = "Insufficient evidence",
			DisputeFailureComments = "Resubmit",
			Address1 = "1234 Main St.",
			Address2 = "Suite 5"
		}
	};
}
