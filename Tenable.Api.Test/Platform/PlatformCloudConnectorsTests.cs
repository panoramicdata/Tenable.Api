using System.Net;
using System.Text.Json;
using Tenable.Api.Platform.Models.Connectors;
using Tenable.Api.Platform.Models.Queries;

namespace Tenable.Api.Test.Platform;

public class PlatformCloudConnectorsTests
{
	private const string ConnectorId = "d8280673-3f9f-4d32-8241-12b3d8cab3fa";

	private const string ConnectorJson = """
		{"type": "aws", "human_type": "AWS", "data_type": "assets", "name": "AWS Connector", "status": "Scheduled", "is_fa": false,
		 "status_message": "Import completed", "schedule": {"units": "days", "value": 1, "is_empty": false},
		 "schedule_full": {"units": "hours", "value": 24}, "date_created": "2025-11-30T17:21:19.495Z", "date_modified": "2025-12-31T17:21:28Z",
		 "id": "d8280673-3f9f-4d32-8241-12b3d8cab3fa", "container_uuid": "154a05bd-3f27-495a-a001-a659c24eb1a4", "expired": false,
		 "expired_on": "2026-01-01T00:00:00Z", "incremental_mode": true, "last_sync_time": "2025-12-31T17:21:28Z",
		 "last_run": "2025-12-31T17:00:00Z", "last_seen_updated": "2025-12-31T17:30:00Z",
		 "network_uuid": "00000000-0000-0000-0000-000000000000", "enabled": true,
		 "params": {"access_key": "AKIAIOSFODNN7EXAMPLE", "service": "aws", "import_config": true, "auto_discovery": false, "scan_all": false,
		   "trails": [{"arn": "arn:aws:cloudtrail:us-east-1:111122223333:trail/Example", "name": "Example", "region": {"name": "All", "friendly_name": "All regions"}, "availability": "success"}],
		   "sub_accounts": [{"account_id": "123456789012", "role_arn": "arn:aws:iam::123456789012:role/tenable", "external_id": "ext-1", "trails": [], "incremental_mode": false}],
		   "tags": [{"key": "env", "value": "prod"}], "tag": {"key": "TEST", "value": "EXAMPLE"},
		   "account": {"account_id": "444455556666", "role_arn": "arn:aws:iam::444455556666:role/fa"},
		   "targets": [{"resource_group": "rg-1", "tag_key": "k", "tag_value": "v"}], "application_id": "app-1", "tenant_id": "tenant-1",
		   "subscription_id": "sub-1", "status": {"us-east-1": "ok"}}}
		""";

	private static readonly string ConnectorResultJson = $$"""{"connector": {{ConnectorJson}}}""";

	[Fact]
	public async Task List_SendsOptionsAndReadsConnectors()
	{
		var response = $$"""{"connectors": [{{ConnectorJson}}], "pagination": {"total": 1, "limit": 10, "offset": 5, "sort": []} }""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.ListAsync(new ConnectorListOptions { Limit = 10, Offset = 5, Sort = "name:asc" }, ct), response);
		call.ShouldBe(HttpMethod.Get, "/settings/connectors", "?limit=10&offset=5&sort=name%3Aasc");

		var list = await ReadWhenReadOnlyAsync<TenableCloudClient, ConnectorList>((c, ct) => c.Platform.CloudConnectors.ListAsync(null, ct), response);
		list.Pagination.Should().BeEquivalentTo(new ListPagination { Total = 1, Limit = 10, Offset = 5 });
		ShouldBeAwsConnector(list.Connectors.Should().ContainSingle().Subject);
	}

	[Fact]
	public async Task Create_PostsConnector()
	{
		var request = new ConnectorRequest
		{
			Connector = new ConnectorDefinition
			{
				Name = "Azure",
				Type = "azure",
				NetworkUuid = "00000000-0000-0000-0000-000000000000",
				Params = new ConnectorParams { ApplicationId = "app-1", TenantId = "tenant-1", ClientSecret = "fake-secret", SubscriptionId = "sub-1" },
				Schedule = new ConnectorSchedule { Units = "hours", Value = 12 }
			}
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.CreateAsync(request, ct), ConnectorResultJson);
		call.ShouldBe(HttpMethod.Post, "/settings/connectors", body: """{"connector":{"name":"Azure","type":"azure","network_uuid":"00000000-0000-0000-0000-000000000000","params":{"application_id":"app-1","tenant_id":"tenant-1","client_secret":"fake-secret","subscription_id":"sub-1"},"schedule":{"units":"hours","value":12}}}""");

		var created = await TestClient.ReadAsync<TenableCloudClient, ConnectorResult>((c, ct) => c.Platform.CloudConnectors.CreateAsync(request, ct), ConnectorResultJson);
		ShouldBeAwsConnector(created.Connector!);
	}

	[Fact]
	public async Task Create_SendsEveryParamsField()
	{
		var request = new ConnectorRequest
		{
			Connector = new ConnectorDefinition
			{
				Name = "n",
				Type = "aws_keyless",
				Params = new ConnectorParams
				{
					AccessKey = "a",
					SecretKey = "s",
					AutoDiscovery = true,
					SubAccounts = [new ConnectorSubAccount { AccountId = "1", RoleArn = "r", ExternalId = "e", Trails = [new CloudTrail { Arn = "t" }], IncrementalMode = true }],
					Tags = [new ConnectorTag { Key = "k", Value = "v" }],
					Targets = [new AzureTarget { ResourceGroup = "rg" }],
					ScanAll = true,
					ServiceAccountKey = "sak",
					CredentialsConfig = "cc"
				}
			}
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.CreateAsync(request, ct), "{}");
		call.Body.Should().Be("""{"connector":{"name":"n","type":"aws_keyless","params":{"access_key":"a","secret_key":"s","sub_accounts":[{"account_id":"1","role_arn":"r","external_id":"e","trails":[{"arn":"t"}],"incremental_mode":true}],"auto_discovery":true,"tags":[{"key":"k","value":"v"}],"targets":[{"resource_group":"rg"}],"scan_all":true,"service_account_key":"sak","credentials_config":"cc"}}}""");
	}

	[Fact]
	public async Task GetUpdateDeleteAndImport_AddressConnector()
	{
		var get = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.GetAsync(ConnectorId, ct), ConnectorResultJson);
		get.ShouldBe(HttpMethod.Get, "/settings/connectors/" + ConnectorId);

		var request = new ConnectorRequest { Connector = new ConnectorDefinition { Name = "AWS", Type = "aws", Schedule = new ConnectorSchedule { IsEmpty = true } } };
		var update = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.UpdateAsync(ConnectorId, request, ct), $$"""{"id": "{{ConnectorId}}"}""");
		update.ShouldBe(HttpMethod.Put, "/settings/connectors/" + ConnectorId, body: """{"connector":{"name":"AWS","type":"aws","schedule":{"is_empty":true}}}""");
		var id = await TestClient.ReadAsync<TenableCloudClient, ConnectorId>((c, ct) => c.Platform.CloudConnectors.UpdateAsync(ConnectorId, request, ct), $$"""{"id": "{{ConnectorId}}"}""");
		id.Id.Should().Be(ConnectorId);

		var delete = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.DeleteAsync(ConnectorId, ct), "{}");
		delete.ShouldBe(HttpMethod.Delete, "/settings/connectors/" + ConnectorId);

		var import = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.ImportAsync(ConnectorId, ct), ConnectorResultJson);
		import.ShouldBe(HttpMethod.Post, "/settings/connectors/" + ConnectorId + "/import");
	}

	[Fact]
	public async Task ListCloudTrails_PostsAccountAndIsAllowedWhenReadOnly()
	{
		const string Response = """{"trails": [{"arn": "arn:aws:cloudtrail:us-east-1:111122223333:trail/Example", "name": "Example", "region": {"name": "All", "friendly_name": "All"}, "availability": "error"}]}""";
		var request = new CloudTrailListRequest { Region = [new AwsRegion { Name = "us-east-1", FriendlyName = "US East" }], Credentials = new AwsCredentials { AccessKey = "a", SecretKey = "fake-secret" }, AccountId = "111122223333" };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.ListCloudTrailsAsync(request, ct), Response);
		call.ShouldBe(HttpMethod.Post, "/settings/connectors/aws/cloudtrails", body: """{"region":[{"name":"us-east-1","friendly_name":"US East"}],"credentials":{"access_key":"a","secret_key":"fake-secret"},"account_id":"111122223333"}""");

		var trails = await ReadWhenReadOnlyAsync<TenableCloudClient, CloudTrailList>((c, ct) => c.Platform.CloudConnectors.ListCloudTrailsAsync(request, ct), Response);
		trails.Trails.Should().ContainSingle().Which.Should().BeEquivalentTo(new CloudTrail
		{
			Arn = "arn:aws:cloudtrail:us-east-1:111122223333:trail/Example",
			Name = "Example",
			Region = new AwsRegion { Name = "All", FriendlyName = "All" },
			Availability = "error"
		});
	}

	[Fact]
	public async Task GetArmTemplate_ReadsJson()
	{
		const string Response = """{"contentVersion": "1.0.0.0", "variables": {"storageKey": "redacted"}}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.GetArmTemplateAsync(ConnectorId, ct), Response);
		call.ShouldBe(HttpMethod.Get, "/settings/connectors/azure-fa/" + ConnectorId + "/arm-template");

		var template = await TestClient.ReadAsync<TenableCloudClient, JsonElement>((c, ct) => c.Platform.CloudConnectors.GetArmTemplateAsync(ConnectorId, ct), Response);
		template.GetProperty("contentVersion").GetString().Should().Be("1.0.0.0");
	}

	[Fact]
	public async Task GetCloudFormationTemplate_PostsRequestAndReadsTemplate()
	{
		const string Response = """{"template_content": "redacted", "tio_external_id": "bc738cae-114b-4cc1-9f15-17319a20e5a3", "tio_bucket_region": "us-east-1", "tio_site": "us-2b", "kms_arn": "arn:aws:kms:us-east-1:999988887777:key/1234"}""";
		var request = new CloudFormationTemplateRequest { ConnectorId = Guid.Parse(ConnectorId), AccountId = "444455556666" };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.GetCloudFormationTemplateAsync(request, ct), Response);
		call.ShouldBe(HttpMethod.Post, "/settings/connectors/cloudformation-template", body: $$"""{"connector_id":"{{ConnectorId}}","account_id":"444455556666"}""");

		var template = await TestClient.ReadAsync<TenableCloudClient, CloudFormationTemplate>((c, ct) => c.Platform.CloudConnectors.GetCloudFormationTemplateAsync(request, ct), Response);
		template.Should().BeEquivalentTo(new CloudFormationTemplate
		{
			TemplateContent = "redacted",
			TioExternalId = "bc738cae-114b-4cc1-9f15-17319a20e5a3",
			TioBucketRegion = "us-east-1",
			TioSite = "us-2b",
			KmsArn = "arn:aws:kms:us-east-1:999988887777:key/1234"
		});
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.UpdateAsync(ConnectorId, new ConnectorRequest { Connector = new ConnectorDefinition { Name = "n", Type = "aws" } }, ct), "PUT", "settings/connectors/" + ConnectorId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.GetCloudFormationTemplateAsync(new CloudFormationTemplateRequest { ConnectorId = Guid.Parse(ConnectorId), AccountId = "1" }, ct), "POST", "settings/connectors/cloudformation-template");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.ImportAsync(ConnectorId, ct), "POST", "settings/connectors/" + ConnectorId + "/import");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.CloudConnectors.DeleteAsync(ConnectorId, ct), "DELETE", "settings/connectors/" + ConnectorId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.Platform.CloudConnectors.CreateAsync(new ConnectorRequest { Connector = new ConnectorDefinition { Name = "n", Type = "gcp" } }, ct), "POST", "settings/connectors");
	}

	[Fact]
	public Task Forbidden_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.CloudConnectors.GetAsync(ConnectorId, ct),
			HttpStatusCode.Forbidden,
			"""{"error": "Administrator role required"}""",
			"Administrator role required");

	private static void ShouldBeAwsConnector(Connector connector)
	{
		connector.Params!.Status!["us-east-1"].GetString().Should().Be("ok");
		connector.Should().BeEquivalentTo(
			new Connector
			{
				Type = "aws",
				HumanType = "AWS",
				DataType = "assets",
				Name = "AWS Connector",
				Status = "Scheduled",
				IsFa = false,
				StatusMessage = "Import completed",
				Schedule = new ConnectorSchedule { Units = "days", Value = 1, IsEmpty = false },
				ScheduleFull = new ConnectorSchedule { Units = "hours", Value = 24 },
				DateCreated = new DateTimeOffset(2025, 11, 30, 17, 21, 19, 495, TimeSpan.Zero),
				DateModified = new DateTimeOffset(2025, 12, 31, 17, 21, 28, TimeSpan.Zero),
				Id = ConnectorId,
				ContainerUuid = "154a05bd-3f27-495a-a001-a659c24eb1a4",
				Expired = false,
				ExpiredOn = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
				IncrementalMode = true,
				LastSyncTime = new DateTimeOffset(2025, 12, 31, 17, 21, 28, TimeSpan.Zero),
				LastRun = new DateTimeOffset(2025, 12, 31, 17, 0, 0, TimeSpan.Zero),
				LastSeenUpdated = new DateTimeOffset(2025, 12, 31, 17, 30, 0, TimeSpan.Zero),
				NetworkUuid = "00000000-0000-0000-0000-000000000000",
				Enabled = true,
				Params = new ConnectorParams
				{
					AccessKey = "AKIAIOSFODNN7EXAMPLE",
					Service = "aws",
					ImportConfig = true,
					AutoDiscovery = false,
					ScanAll = false,
					Trails = [new CloudTrail { Arn = "arn:aws:cloudtrail:us-east-1:111122223333:trail/Example", Name = "Example", Region = new AwsRegion { Name = "All", FriendlyName = "All regions" }, Availability = "success" }],
					SubAccounts = [new ConnectorSubAccount { AccountId = "123456789012", RoleArn = "arn:aws:iam::123456789012:role/tenable", ExternalId = "ext-1", Trails = [], IncrementalMode = false }],
					Tags = [new ConnectorTag { Key = "env", Value = "prod" }],
					Tag = new ConnectorTag { Key = "TEST", Value = "EXAMPLE" },
					Account = new ConnectorAccount { AccountId = "444455556666", RoleArn = "arn:aws:iam::444455556666:role/fa" },
					Targets = [new AzureTarget { ResourceGroup = "rg-1", TagKey = "k", TagValue = "v" }],
					ApplicationId = "app-1",
					TenantId = "tenant-1",
					SubscriptionId = "sub-1"
				}
			},
			o => o.Excluding(c => c.Params!.Status));
	}
}
