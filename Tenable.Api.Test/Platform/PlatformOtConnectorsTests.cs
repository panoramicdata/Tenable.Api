using System.Net;
using Tenable.Api.Platform.Models.Connectors;

namespace Tenable.Api.Test.Platform;

public class PlatformOtConnectorsTests
{
	private const string ConnectorId = "3fa85f64-5717-4562-b3fc-2c963f66afa6";

	private const string ConnectorJson = """
		{"containerUuid": "c050dec4-78a7-4d9a-9905-ab9cb3757766", "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6", "name": "Plant 1",
		 "type": "ot", "subType": "em", "created": 1769886594000, "modified": 1769886595000, "lastAuth": 1769886596000, "enabled": true,
		 "token": "fake-ot-token"}
		""";

	[Fact]
	public async Task Create_SendsLinkingHeadersAndBody()
	{
		var request = new OtConnectorCreateRequest { Name = "Plant 1", SubType = OtConnectorSubType.Icp, Enabled = true };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.OtConnectors.CreateAsync("fake-linking-key", "us-2b", request, ct), ConnectorJson);
		call.ShouldBe(HttpMethod.Post, "/sensors", body: """{"name":"Plant 1","subType":"icp","enabled":true}""");
		call.Header("x-linking-key").Should().Be("fake-linking-key");
		call.Header("x-target-site").Should().Be("us-2b");

		var connector = await TestClient.ReadAsync<TenableCloudClient, OtConnector>((c, ct) => c.Platform.OtConnectors.CreateAsync("k", "s", request, ct), ConnectorJson);
		connector.Should().BeEquivalentTo(new OtConnector
		{
			ContainerUuid = "c050dec4-78a7-4d9a-9905-ab9cb3757766",
			Id = ConnectorId,
			Name = "Plant 1",
			Type = "ot",
			SubType = OtConnectorSubType.Em,
			Created = 1769886594000,
			Modified = 1769886595000,
			LastAuth = 1769886596000,
			Enabled = true,
			Token = "fake-ot-token"
		});
	}

	[Fact]
	public async Task List_SendsOptionsAndReadsPage()
	{
		var response = $$"""{"exclusiveStartKey": "k2", "exclusiveStartSortKey": "s2", "SensorList": [{{ConnectorJson}}]}""";
		var options = new OtConnectorListOptions { SortBy = "name", OrderBy = "desc", Limit = 10, ExclusiveStartKey = "k1", ExclusiveStartSortKey = "s1" };
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.OtConnectors.ListAsync(SensorType.Ot, options, ct), response);
		call.ShouldBe(HttpMethod.Get, "/sensors/ot", "?sortBy=name&orderBy=desc&limit=10&exclusiveStartKey=k1&exclusiveStartSortKey=s1");

		var page = await ReadWhenReadOnlyAsync<TenableCloudClient, OtConnectorList>((c, ct) => c.Platform.OtConnectors.ListAsync(SensorType.Ot, null, ct), response);
		page.ExclusiveStartKey.Should().Be("k2");
		page.ExclusiveStartSortKey.Should().Be("s2");
		page.SensorList.Should().ContainSingle().Which.Name.Should().Be("Plant 1");
	}

	[Fact]
	public async Task Get_ReadsConnector()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.OtConnectors.GetAsync(SensorType.Ot, Guid.Parse(ConnectorId), ct), ConnectorJson);
		call.ShouldBe(HttpMethod.Get, "/sensors/ot/" + ConnectorId);
	}

	[Fact]
	public async Task UpdateAndDelete_AddressConnector()
	{
		var update = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.OtConnectors.UpdateAsync(SensorType.Ot, Guid.Parse(ConnectorId), new OtConnectorUpdateRequest { Name = "Plant 2", SubType = OtConnectorSubType.Em, Enabled = false }, ct), "{}");
		update.ShouldBe(HttpMethod.Put, "/sensors/ot/" + ConnectorId, body: """{"name":"Plant 2","subType":"em","enabled":false}""");

		var delete = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.OtConnectors.DeleteAsync(SensorType.Ot, Guid.Parse(ConnectorId), ct), "{}");
		delete.ShouldBe(HttpMethod.Delete, "/sensors/ot/" + ConnectorId);
	}

	[Fact]
	public async Task CreateLinkingKey_ReadsKey()
	{
		const string Response = """{"x-linking-key": "fake-linking-key", "x-target-site": "us-2b"}""";
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.OtConnectors.CreateLinkingKeyAsync(SensorType.Ot, ct), Response);
		call.ShouldBe(HttpMethod.Post, "/sensors/ot/linking-key");

		var key = await TestClient.ReadAsync<TenableCloudClient, OtLinkingKey>((c, ct) => c.Platform.OtConnectors.CreateLinkingKeyAsync(SensorType.Ot, ct), Response);
		key.Should().BeEquivalentTo(new OtLinkingKey { LinkingKey = "fake-linking-key", TargetSite = "us-2b" });
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.OtConnectors.UpdateAsync(SensorType.Ot, Guid.Parse(ConnectorId), new OtConnectorUpdateRequest(), ct), "PUT", "sensors/ot/" + ConnectorId);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.OtConnectors.CreateLinkingKeyAsync(SensorType.Ot, ct), "POST", "sensors/ot/linking-key");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.OtConnectors.CreateAsync("k", "s", new OtConnectorCreateRequest { Name = "n", SubType = OtConnectorSubType.Icp, Enabled = false }, ct), "POST", "sensors");
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.Platform.OtConnectors.DeleteAsync(SensorType.Ot, Guid.Parse(ConnectorId), ct), "DELETE", "sensors/ot/" + ConnectorId);
	}

	[Fact]
	public Task Unauthorized_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.Platform.OtConnectors.CreateAsync("bad", "us-2b", new OtConnectorCreateRequest { Name = "n", SubType = OtConnectorSubType.Icp, Enabled = true }, ct),
			HttpStatusCode.Unauthorized,
			"""{"message": "Invalid linking key"}""",
			"Invalid linking key");
}
