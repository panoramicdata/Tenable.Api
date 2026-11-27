# Tenable.Api

[![NuGet](https://img.shields.io/nuget/v/Tenable.Api.svg)](https://www.nuget.org/packages/Tenable.Api)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET 11.0](https://img.shields.io/badge/.NET-11.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![CI](https://github.com/panoramicdata/Tenable.Api/actions/workflows/ci.yml/badge.svg)](https://github.com/panoramicdata/Tenable.Api/actions/workflows/ci.yml)
[![Codacy Badge](https://app.codacy.com/project/badge/Grade/dac52d414a71429f946c2b13288f2d12)](https://app.codacy.com/gh/panoramicdata/Tenable.Api/dashboard)
[![Codacy Coverage](https://app.codacy.com/project/badge/Coverage/dac52d414a71429f946c2b13288f2d12)](https://app.codacy.com/gh/panoramicdata/Tenable.Api/dashboard)

> **Need help with APIs or .NET?** Panoramic Data are experts in APIs and .NET, and we can help with your development. [Contact us](https://www.panoramicdata.com/contact-us) or see our [software services](https://www.panoramicdata.com/services/software).

A typed, modern .NET client for the [Tenable REST APIs](https://developer.tenable.com/reference/navigate), built on Refit
and System.Text.Json. It covers every non-deprecated operation in Tenable's published API definitions: Attack Surface
Management (ASM), Vulnerability Management, Platform and Settings, Web App Scanning, MSSP, Exposure Management, PCI ASV,
Identity Exposure, Enclave Security and Downloads.

Supports .NET 11.0.

Tenable.Api is an independent open-source project by Panoramic Data Limited. It is not made, endorsed or supported by
Tenable, Inc. Tenable, Tenable One, Nessus and Tenable Identity Exposure are trademarks of Tenable, Inc.

> **Not verified against a live Tenable tenant.** There is no public Tenable sandbox, and none of the maintainers has
> had access to a tenant while building this package, so no operation has been run against a real Tenable API yet. Every
> operation is pinned by unit tests written from Tenable's OpenAPI definitions. See
> [Verification status](#verification-status) before relying on it in production, and please
> [report](https://github.com/panoramicdata/Tenable.Api/issues) anything that differs from your tenant.

## Installation

```shell
dotnet add package Tenable.Api
```

## Clients

Tenable's APIs live on different hosts and take different keys, so there is one client per API. Every client shares the
same retries, read-only mode and error handling.

| Client | API | Host | Authentication |
|---|---|---|---|
| `TenableAsmClient` | Attack Surface Management | `asm.cloud.tenable.com/api/1.0` | ASM API key |
| `TenableCloudClient` | Vulnerability Management, Platform and Settings, Web App Scanning, MSSP, Exposure Management, PCI ASV | `cloud.tenable.com` | Access and secret key pair |
| `TenableIdentityExposureClient` | Identity Exposure | `<instance>.tenable.ad` | Identity Exposure API key |
| `TenableEnclaveClient` | Enclave Container Security and Enclave platform | your deployment | Enclave API key |
| `TenableDownloadsClient` | Downloads | `www.tenable.com/downloads/api/v2` | Downloads bearer token |

A client is thread-safe and meant to be long-lived: create one per tenant and key, and dispose it when done.

## Quick start

### Attack Surface Management

```csharp
using Tenable.Api;
using Tenable.Api.Asm.Models;

using var asm = new TenableAsmClient(new TenableAsmClientOptions { ApiKey = "<ASM API key>" });

// The asset properties you can filter and sort by.
var columns = await asm.Global.GetColumnsAsync(cancellationToken);

// The first 100 inventory assets whose hostname contains "example".
var page = await asm.Inventories.ListAssetsAsync(
	100,
	null,
	[new AsmFilter { Column = "bd.original_hostname", Type = "contains", Value = "example" }],
	cancellationToken);
foreach (var asset in page.Assets)
{
	Console.WriteLine($"{asset.OriginalHostname} {asset.IpAddress}");
}

// Tags and custom columns.
var tags = await asm.Tags.ListAsync(null, cancellationToken);
```

### Vulnerability Management and the rest of cloud.tenable.com

```csharp
using Tenable.Api;

using var cloud = new TenableCloudClient(new TenableCloudClientOptions
{
	AccessKey = "<access key>",
	SecretKey = "<secret key>"
});

var scans = await cloud.VulnerabilityManagement.Scans.ListAsync(null, cancellationToken);
foreach (var scan in scans.Scans)
{
	Console.WriteLine($"{scan.Id} {scan.Name} {scan.Status}");
}

var users = await cloud.Platform.Users.ListAsync(null, cancellationToken);
```

Each cloud product is a property of `TenableCloudClient`: `VulnerabilityManagement`, `Platform`, `WebAppScanning`,
`Mssp`, `ExposureManagement` and `PciAsv`. Set `BaseUrl` for FedRAMP (`https://fedcloud.tenable.com`).

### Identity Exposure

```csharp
using Tenable.Api;

using var ie = new TenableIdentityExposureClient(new TenableIdentityExposureClientOptions
{
	BaseUrl = "https://contoso.tenable.ad",
	ApiKey = "<API key>"
});

var about = await ie.About.GetAsync(cancellationToken);
var profiles = await ie.Profiles.ListAsync(cancellationToken);
```

### Enclave and Downloads

```csharp
using Tenable.Api;

using var enclave = new TenableEnclaveClient(new TenableEnclaveClientOptions
{
	BaseUrl = "https://enclave.example.com",
	ApiKey = "<API key>"
});
var imageTags = await enclave.Images.ListTagsAsync(cancellationToken);

using var downloads = new TenableDownloadsClient(new TenableDownloadsClientOptions { BearerToken = "<token>" });
var pages = await downloads.Pages.ListAsync(cancellationToken);
```

## Calling conventions

- Every method is asynchronous and takes a required `CancellationToken` last. Optional query parameters travel in one
  options object, and you pass `null` for the defaults.
- Paths, verbs and bodies follow Tenable's definitions exactly, including form-encoded bodies where ASM uses them and
  repeated parameters (`f=a&f=b`) for lists.
- Downloads (reports, CSV and XLSX exports, scanner packages) return `HttpContent`: read it as a stream and dispose it.
- Models read Tenable's loose types tolerantly: numbers and booleans sent as strings, empty strings, unknown enum values
  (read as `Unknown`), and `null` lists (read as empty). Timestamps Tenable sends in milliseconds, despite documenting
  seconds, are kept as `long` so nothing is misread.

## Read-only mode

Set `IsReadOnly = true` on any client's options and it refuses, before anything is sent, every request that could change
Tenable:

```csharp
using var asm = new TenableAsmClient(new TenableAsmClientOptions { ApiKey = "<key>", IsReadOnly = true });
```

- Every PUT, PATCH and DELETE, and every POST except those that only read (searches, list queries with a filter body,
  counts and export requests), raises `TenableReadOnlyException`.
- GETs that act are refused too: Identity Exposure's SAML certificate generation and its Syslog and email test messages,
  and, because Tenable does not document whether they issue or renew credentials, the Azure ARM template and the
  Enclave scanner download.

Use a read-only Tenable user as well for a truly read-only identity.

## Errors, retries and timeouts

- A non-success response raises `TenableApiException`, with the HTTP status, Tenable's error message (from any of the
  APIs' error shapes) and any `Retry-After`.
- Transient failures are retried with exponential back-off: 429 and 503 for any verb, honouring `Retry-After`; other 5xx
  only for idempotent verbs; and connections that could not be established. Set `MaxRetries`, `RetryBaseDelay` and
  `MaxRetryDelay` to tune it.
- `Timeout` applies per attempt and raises `TimeoutException`; your cancellation still raises
  `OperationCanceledException`.
- Clients whose keys travel outside the `Authorization` header (cloud, Identity Exposure, Enclave) never follow
  redirects, so a key is never sent to another host; a 3xx raises `TenableApiException`.
- For a self-signed on-premises certificate, set `TrustedServerCertificateThumbprint` (SHA-256). Validation is never
  turned off.

## Coverage

| API | Operations |
|---|---|
| Attack Surface Management | 79 |
| Vulnerability Management | 143 |
| Platform and Settings | 166 |
| Web App Scanning | 46 |
| MSSP | 33 |
| Exposure Management | 24 |
| PCI ASV | 6 |
| Identity Exposure | 131 |
| Enclave | 38 |
| Downloads | 3 |
| **Total** | **669** |

Every non-deprecated operation is implemented; the 28 deprecated operations are not. [docs/endpoints](docs/endpoints)
lists each operation with the method that implements it and the test that pins its request.

## Verification status

- **Unit-verified:** every operation has a test that pins its exact method, path, query and body, and a test that reads
  a realistic response, written from the examples in Tenable's OpenAPI definitions. Line and branch coverage is 100%.
- **Live verification pending:** read-only integration tests exist for every API (`Tenable.Api.IntegrationTest`), but
  have not yet been run against a real tenant. [docs/TESTING.md](docs/TESTING.md) explains how to run them with your own
  keys.

## Quality

- Zero compiler warnings, warnings as errors, and Codacy grade A.
- Every request is pinned by a unit test; [docs/IMPLEMENTING.md](docs/IMPLEMENTING.md) is the contract each endpoint
  follows.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). Security issues: see [SECURITY.md](SECURITY.md).

## Licence

MIT. See [LICENSE](LICENSE).
