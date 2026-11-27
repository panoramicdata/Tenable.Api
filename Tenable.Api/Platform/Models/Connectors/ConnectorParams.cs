using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Connectors;

/// <summary>
/// A cloud connector's account settings. Each connector type uses its own fields: <c>aws</c> the keys and trails,
/// <c>aws_keyless</c> the sub-accounts, <c>aws_fa</c> the account and tag, <c>azure</c> and <c>azure_fa</c> the application,
/// tenant and secret, <c>gcp</c> the service account key and <c>gcp_keyless</c> the credentials configuration.
/// </summary>
public sealed class ConnectorParams
{
	/// <summary>The AWS access key (<c>access_key</c>).</summary>
	[JsonPropertyName("access_key")]
	public string? AccessKey { get; init; }

	/// <summary>The AWS secret key (<c>secret_key</c>), sent only. It is a secret.</summary>
	[JsonPropertyName("secret_key")]
	public string? SecretKey { get; init; }

	/// <summary>The AWS CloudTrails to read events from (<c>trails</c>).</summary>
	[JsonPropertyName("trails")]
	public IReadOnlyList<CloudTrail>? Trails { get; init; }

	/// <summary>The AWS accounts a keyless connector assumes roles in (<c>sub_accounts</c>).</summary>
	[JsonPropertyName("sub_accounts")]
	public IReadOnlyList<ConnectorSubAccount>? SubAccounts { get; init; }

	/// <summary>Whether a keyless connector discovers accounts itself (<c>auto_discovery</c>).</summary>
	[JsonPropertyName("auto_discovery")]
	public bool? AutoDiscovery { get; init; }

	/// <summary>The tags that select the instances to import (<c>tags</c>).</summary>
	[JsonPropertyName("tags")]
	public IReadOnlyList<ConnectorTag>? Tags { get; init; }

	/// <summary>The tag that selects the instances to assess (<c>tag</c>), for AWS Frictionless Assessment.</summary>
	[JsonPropertyName("tag")]
	public ConnectorTag? Tag { get; init; }

	/// <summary>The AWS account (<c>account</c>), for AWS Frictionless Assessment.</summary>
	[JsonPropertyName("account")]
	public ConnectorAccount? Account { get; init; }

	/// <summary>The Azure application ID (<c>application_id</c>).</summary>
	[JsonPropertyName("application_id")]
	public string? ApplicationId { get; init; }

	/// <summary>The Azure tenant ID (<c>tenant_id</c>).</summary>
	[JsonPropertyName("tenant_id")]
	public string? TenantId { get; init; }

	/// <summary>The Azure client secret (<c>client_secret</c>), sent only. It is a secret.</summary>
	[JsonPropertyName("client_secret")]
	public string? ClientSecret { get; init; }

	/// <summary>The Azure subscription ID (<c>subscription_id</c>).</summary>
	[JsonPropertyName("subscription_id")]
	public string? SubscriptionId { get; init; }

	/// <summary>The Azure resource groups and tags to assess (<c>targets</c>), for Azure Frictionless Assessment.</summary>
	[JsonPropertyName("targets")]
	public IReadOnlyList<AzureTarget>? Targets { get; init; }

	/// <summary>Whether to assess every Azure resource (<c>scan_all</c>), for Azure Frictionless Assessment.</summary>
	[JsonPropertyName("scan_all")]
	public bool? ScanAll { get; init; }

	/// <summary>The GCP service account key, as JSON text (<c>service_account_key</c>), sent only. It is a secret.</summary>
	[JsonPropertyName("service_account_key")]
	public string? ServiceAccountKey { get; init; }

	/// <summary>The GCP workload identity credentials configuration (<c>credentials_config</c>), sent only.</summary>
	[JsonPropertyName("credentials_config")]
	public string? CredentialsConfig { get; init; }

	/// <summary>The cloud service (<c>service</c>), returned.</summary>
	[JsonPropertyName("service")]
	public string? Service { get; init; }

	/// <summary>Whether the connector imports configuration (<c>import_config</c>), returned.</summary>
	[JsonPropertyName("import_config")]
	public bool? ImportConfig { get; init; }

	/// <summary>The import status, by account or region (<c>status</c>), returned; Tenable does not document its shape.</summary>
	[JsonPropertyName("status")]
	public IReadOnlyDictionary<string, JsonElement>? Status { get; init; }
}
