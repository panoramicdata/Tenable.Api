namespace Tenable.Api.Test.Asm;

public class AsmClientGroupsTests
{
	[Fact]
	public void AsmGroups_AreCreatedOnce()
	{
		using var client = TestClient.Create<TenableAsmClient>(new StubHandler());

		object[] first = [client.Assets, client.Inventories, client.Sources, client.Subscriptions, client.Suggestions, client.TxtRecords,
			client.Dashboard, client.Exports, client.Logs, client.AwsKeys, client.AzureKeys, client.CloudflareKeys, client.GcpKeys];
		object[] second = [client.Assets, client.Inventories, client.Sources, client.Subscriptions, client.Suggestions, client.TxtRecords,
			client.Dashboard, client.Exports, client.Logs, client.AwsKeys, client.AzureKeys, client.CloudflareKeys, client.GcpKeys];

		second.Should().Equal(first, ReferenceEquals);
	}

	[Fact]
	public void DownloadsPages_IsCreatedOnce()
	{
		using var client = TestClient.Create<TenableDownloadsClient>(new StubHandler());

		client.Pages.Should().BeSameAs(client.Pages);
	}
}
