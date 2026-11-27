using System.Net;
using Tenable.Api.Mssp.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;

namespace Tenable.Api.Test.Mssp;

public class MsspAccountsTests
{
	private static readonly Guid AccountId = Guid.Parse("c3f75679-3e5f-4e14-a5c9-5f3d45e2c831");

	internal const string AccountJson = """
		{"uuid": "c3f75679-3e5f-4e14-a5c9-5f3d45e2c831", "container_name": "container1", "lms_customer_id": "123456", "custom_name": "Child Account 1",
		"sso_username": "child1", "region": "us-west-2", "site_id": "site1", "licensed_assets": 10, "licensed_assets_limit": 50, "license_utilization": 0.2,
		"license_expiration_date": 1775817600000, "licensed_apps": ["vm", "was"], "notes": "Some notes", "logo_uuid": "d2f75679-3e5f-4e14-a5c9-5f3d45e2c831",
		"domains": ["child1.example.com"], "created": "2026-01-16T12:00:00Z", "modified": "2026-01-17T12:00:00Z", "country": "US", "is_eval": false,
		"licenseType": "vm"}
		""";

	internal static readonly MsspAccount ExpectedAccount = new()
	{
		Uuid = Guid.Parse("c3f75679-3e5f-4e14-a5c9-5f3d45e2c831"),
		ContainerName = "container1",
		LmsCustomerId = "123456",
		CustomName = "Child Account 1",
		SsoUsername = "child1",
		Region = "us-west-2",
		SiteId = "site1",
		LicensedAssets = 10,
		LicensedAssetsLimit = 50,
		LicenseUtilization = 0.2,
		LicenseExpirationDate = 1775817600000,
		LicensedApps = ["vm", "was"],
		Notes = "Some notes",
		LogoUuid = "d2f75679-3e5f-4e14-a5c9-5f3d45e2c831",
		Domains = ["child1.example.com"],
		Created = new DateTimeOffset(2026, 1, 16, 12, 0, 0, TimeSpan.Zero),
		Modified = new DateTimeOffset(2026, 1, 17, 12, 0, 0, TimeSpan.Zero),
		Country = "US",
		IsEval = false,
		LicenseType = "vm"
	};

	private const string CreationJson = """{"success": "true", "message": "Quote created successfully.", "name": "customer@example.com", "uuid": "5119f020-778f-46f9-8764-67d16b5dfc02"}""";

	[Fact]
	public async Task List_SendsFiltersAndReadsAccounts()
	{
		var options = new MsspAccountListOptions
		{
			Group = Guid.Parse("3d58776e-830d-4b1c-bfc4-ac9160364224"),
			Filters = ["container_name:match:tenable", "licensed_assets:gte:222"],
			FilterType = "or",
			Wildcard = "wild",
			WildcardFields = "notes,region"
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Accounts.ListAsync(options, ct), """{"accounts": []}""");
		call.ShouldBe(
			HttpMethod.Get,
			"/mssp/accounts",
			"?group=3d58776e-830d-4b1c-bfc4-ac9160364224&f=container_name%3Amatch%3Atenable&f=licensed_assets%3Agte%3A222&ft=or&w=wild&wf=notes%2Cregion");

		var list = await TestClient.ReadAsync<TenableCloudClient, MsspAccountList>((c, ct) => c.Mssp.Accounts.ListAsync(null, ct), $$"""{"accounts": [{{AccountJson}}]}""");
		list.Accounts.Should().ContainSingle().Which.Should().BeEquivalentTo(ExpectedAccount);
	}

	[Fact]
	public async Task List_WithoutOptions_SendsNoQuery()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Accounts.ListAsync(null, ct), """{"accounts": []}""");
		call.ShouldBe(HttpMethod.Get, "/mssp/accounts");
	}

	[Fact]
	public async Task Get_ReadsAccount()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Accounts.GetAsync(AccountId, ct), AccountJson);
		call.ShouldBe(HttpMethod.Get, "/mssp/accounts/c3f75679-3e5f-4e14-a5c9-5f3d45e2c831");

		var account = await TestClient.ReadAsync<TenableCloudClient, MsspAccount>((c, ct) => c.Mssp.Accounts.GetAsync(AccountId, ct), AccountJson);
		account.Should().BeEquivalentTo(ExpectedAccount);
	}

	[Fact]
	public async Task ListDomains_ReadsLabelsAndValues()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Accounts.ListDomainsAsync(AccountId, ct), """{"domains": []}""");
		call.ShouldBe(HttpMethod.Get, "/mssp/accounts/c3f75679-3e5f-4e14-a5c9-5f3d45e2c831/domains");

		var domains = await TestClient.ReadAsync<TenableCloudClient, AccountDomainOptionList>(
			(c, ct) => c.Mssp.Accounts.ListDomainsAsync(AccountId, ct),
			"""{"domains": [{"label": "child1.example.com", "value": "child1.example.net"}]}""");
		domains.Domains.Should().ContainSingle().Which.Should().BeEquivalentTo(new AccountDomainOption { Label = "child1.example.com", Value = "child1.example.net" });
	}

	[Fact]
	public async Task CreateQuote_PostsEveryField()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Accounts.CreateQuoteAsync(Quote(), ct), CreationJson);
		call.ShouldBe(HttpMethod.Post, "/mssp/accounts/quote", body: QuoteJson);

		var result = await TestClient.ReadAsync<TenableCloudClient, AccountCreationResult>((c, ct) => c.Mssp.Accounts.CreateQuoteAsync(Quote(), ct), CreationJson);
		result.Should().BeEquivalentTo(new AccountCreationResult
		{
			Success = true,
			Message = "Quote created successfully.",
			Name = "customer@example.com",
			Uuid = Guid.Parse("5119f020-778f-46f9-8764-67d16b5dfc02")
		});
	}

	[Fact]
	public async Task CreateEvaluation_PostsEveryField()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Mssp.Accounts.CreateEvaluationAsync(Evaluation(), ct), CreationJson);
		call.ShouldBe(
			HttpMethod.Post,
			"/mssp/accounts/v2/eval",
			body: """{"customer_name":"Example","licensed_apps":["vm","was"],"default_contact_email":"owner@example.com","email":"partner@example.com","admin_username":"admin@example.com","country":"US"}""");
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Mssp.Accounts.CreateQuoteAsync(Quote(), ct), "POST", "mssp/accounts/quote");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Mssp.Accounts.CreateEvaluationAsync(Evaluation(), ct), "POST", "mssp/accounts/v2/eval");
	}

	[Fact]
	public Task BadRequest_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Mssp.Accounts.CreateEvaluationAsync(Evaluation(), ct),
			HttpStatusCode.BadRequest,
			"""{"message": "Invalid region"}""",
			"Invalid region");

	private const string QuoteJson = """
		{"admin_username":"customer@example.com","customer_name":"Example","partner":{"id":"p1","name":"Partner","lms_customer_id":"629774"},"distributor":{"id":"d1","name":"Distributor","lms_customer_id":"68062"},"licensed_apps":[{"sku":"TIOVM","assets":1011,"expiration_date":"2027-01-31"}],"contact":{"email":"owner@example.com","street":"1 Main St","city":"Columbia","state":"MD","zip":"21046","country":"US","website":"https://example.com"},"region":"US","requester":{"firstname":"Ada","lastname":"Lovelace"},"licensee":{"firstname":"Alan","lastname":"Turing"}}
		""";

	private static QuoteRequest Quote() => new()
	{
		AdminUsername = "customer@example.com",
		CustomerName = "Example",
		Partner = new QuoteParty { Id = "p1", Name = "Partner", LmsCustomerId = "629774" },
		Distributor = new QuoteParty { Id = "d1", Name = "Distributor", LmsCustomerId = "68062" },
		LicensedApps = [new QuoteLicensedApp { Sku = "TIOVM", Assets = 1011, ExpirationDate = new DateOnly(2027, 1, 31) }],
		Contact = new QuoteContact { Email = "owner@example.com", Street = "1 Main St", City = "Columbia", State = "MD", Zip = "21046", Country = "US", Website = "https://example.com" },
		Region = "US",
		Requester = new QuotePerson { FirstName = "Ada", LastName = "Lovelace" },
		Licensee = new QuotePerson { FirstName = "Alan", LastName = "Turing" }
	};

	private static EvaluationRequest Evaluation() => new()
	{
		CustomerName = "Example",
		LicensedApps = ["vm", "was"],
		DefaultContactEmail = "owner@example.com",
		Email = "partner@example.com",
		AdminUsername = "admin@example.com",
		Country = "US"
	};
}
