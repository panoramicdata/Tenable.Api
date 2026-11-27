namespace Tenable.Api.IntegrationTest;

/// <summary>
/// Shares one <see cref="TenableFixture"/> across every integration test class. Collections run one at a time
/// (<c>xunit.runner.json</c>), which also keeps the tests inside Tenable's per-user rate limits.
/// </summary>
[CollectionDefinition(Name)]
public sealed class TenableTestGroup : ICollectionFixture<TenableFixture>
{
	internal const string Name = "Tenable";
}
